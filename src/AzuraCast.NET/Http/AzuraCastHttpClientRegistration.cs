using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Logging;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Polly;
using Polly.Retry;
using Polly.Timeout;

namespace AzuraCast.Api.Http;

/// <summary>
/// Configures the named clients of the library, and only them: a host's other clients stay as they are.
/// </summary>
/// <remarks>
/// Each name gets two clients, one for ordinary calls with the standard resilience pipeline, and one for uploads and downloads whose pipeline has no short timeouts and leaves an event stream without a total timeout.
/// Both select their pipeline by the origin of the request through <see cref="AzuraCastPipelineKeys"/>, so one server's circuit breaker never affects another server, and the logs of the pipeline never carry the host.
/// Both drop the logging handlers of the factory, whose log records at the trace level carry every request header, the key included, and whose categories name the client.
/// The key handler is not added here but by <see cref="AzuraCastKeyHandlerFilter"/>, which puts it behind every handler of a consumer.
/// </remarks>
internal static class AzuraCastHttpClientRegistration
{
    /// <summary>
    /// The total time of an upload or a download, including its retries, unless the caller of the registration says otherwise.
    /// </summary>
    internal static readonly TimeSpan DefaultTransferTimeout = TimeSpan.FromMinutes(30);

    /// <summary>
    /// The longest wait before a retry of a transfer, which caps a <c language="text">Retry-After</c> of the server.
    /// </summary>
    internal static readonly TimeSpan TransferMaxRetryDelay = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan PooledConnectionLifetime = TimeSpan.FromMinutes(5);

    /// <param name="services">The service collection of the host.</param>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the client of a name and its transfer client.
        /// </summary>
        /// <param name="clientName">The name from <see cref="AzuraCastHttpClientNames"/>.</param>
        /// <param name="baseAddress">The normalised base address of the installation of a configured instance, or <see langword="null"/> for the shared client.</param>
        /// <param name="configureResilience">A change to the options of the standard pipeline of the client for ordinary calls, or <see langword="null"/> for none.</param>
        /// <param name="transferTimeout">The total time of one upload or download, retries included, or <see langword="null"/> for <see cref="DefaultTransferTimeout"/>.</param>
        /// <returns>The builders of both clients, so a consumer's configuration can reach both.</returns>
        /// <exception cref="System.ArgumentException">The base address does not end with a slash.</exception>
        /// <exception cref="System.ArgumentOutOfRangeException">The transfer timeout is not positive.</exception>
        /// <exception cref="System.InvalidOperationException">The name is registered already.</exception>
        /// <remarks>
        /// Call it once for each name.
        /// </remarks>
        public AzuraCastHttpClientBuilders AddAzuraCastHttpClient(string clientName, Uri? baseAddress = null, Action<HttpStandardResilienceOptions>? configureResilience = null, TimeSpan? transferTimeout = null)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentException.ThrowIfNullOrWhiteSpace(clientName);
            if (baseAddress is { AbsolutePath: not [.., '/'] })
                throw new ArgumentException("The base address must end with a slash.", nameof(baseAddress));

            if (transferTimeout is { } timeout)
            {
#pragma warning disable S3236 // The name is the parameter, not the local that holds its value (2026-12-13).
                ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero, nameof(transferTimeout));
#pragma warning restore S3236
            }

            TimeSpan totalTransferTimeout = transferTimeout ?? DefaultTransferTimeout;
            Uri? apiAddress = (baseAddress is null) ? null : new Uri(baseAddress, $"{AzuraCastConnection.ApiSegment}/");

            Action<HttpStandardResilienceOptions, IServiceProvider>? resilience = (configureResilience is null)
                ? null
                : (options, _) => configureResilience(options);

            return Register(services, clientName, _ => apiAddress, resilience, _ => totalTransferTimeout);
        }

        /// <summary>
        /// Registers the client of a configured instance and its transfer client, which read the named options of the instance.
        /// </summary>
        /// <param name="instanceName">The name of the instance, without a colon.</param>
        /// <returns>The builders of both clients, so a consumer's configuration can reach both.</returns>
        /// <exception cref="System.ArgumentNullException"><paramref name="instanceName"/> is <see langword="null"/>.</exception>
        /// <exception cref="System.ArgumentException"><paramref name="instanceName"/> is empty, white space or contains a colon.</exception>
        /// <exception cref="System.InvalidOperationException">The instance is registered already.</exception>
        /// <remarks>
        /// The base address is read each time the factory makes an HTTP client.
        /// The timeouts of both pipelines are read again when the options change, and the pipeline of each server is built again at its next call.
        /// Call it once for each instance.
        /// </remarks>
        public AzuraCastHttpClientBuilders AddAzuraCastInstanceHttpClient(string instanceName)
        {
            ArgumentNullException.ThrowIfNull(services);

            string clientName = AzuraCastHttpClientNames.ForInstance(instanceName);
            AzuraCastHttpClientBuilders builders = Register
            (
                services,
                clientName,
                serviceProvider => GetApiAddress(serviceProvider, instanceName),
                (options, serviceProvider) => ConfigureInstanceResilience(options, serviceProvider, instanceName),
                context => GetTransferTimeout(context, instanceName)
            );
            services.AddSingleton<IOptionsChangeTokenSource<HttpStandardResilienceOptions>>(serviceProvider => new AzuraCastStandardPipelineChangeTokenSource(builders.StandardPipelineName, instanceName, serviceProvider.GetRequiredService<IOptionsMonitor<AzuraCastClientOptions>>()));
            return builders;
        }
    }

    private static AzuraCastHttpClientBuilders Register(IServiceCollection services, string clientName, Func<IServiceProvider, Uri?> apiAddress, Action<HttpStandardResilienceOptions, IServiceProvider>? configureResilience, Func<ResilienceHandlerContext, TimeSpan> transferTimeout)
    {
        if (IsRegistered(services, clientName))
            throw new InvalidOperationException($"The client {clientName} is registered already.");

        IHttpClientBuilder client = services.AddHttpClient(clientName);
        Configure(client, apiAddress);
        IHttpStandardResiliencePipelineBuilder standard = client.AddStandardResilienceHandler();
        standard.Configure((options, serviceProvider) =>
        {
            configureResilience?.Invoke(options, serviceProvider);
            options.Retry.DisableForUnsafeHttpMethods();
        });
        services.AddOptions<HttpStandardResilienceOptions>(standard.PipelineName).PostConfigure<IServiceProvider>(static (options, serviceProvider) =>
        {
            ILogger logger = CreateLogger(serviceProvider);
            AzuraCastResilienceLogging.LogRetries(options.Retry, logger);
            AzuraCastResilienceLogging.LogCircuit(options.CircuitBreaker, logger);
            AzuraCastResilienceLogging.LogTimeouts(options.AttemptTimeout, AzuraCastTimeoutNames.Attempt, logger);
            AzuraCastResilienceLogging.LogTimeouts(options.TotalRequestTimeout, AzuraCastTimeoutNames.TotalRequest, logger);
        });
        standard.SelectPipelineBy(static _ => AzuraCastPipelineKeys.Select);

        IHttpClientBuilder transfer = services.AddHttpClient(AzuraCastHttpClientNames.ForTransfer(clientName));
        Configure(transfer, apiAddress);
        IHttpResiliencePipelineBuilder transferPipeline = transfer.AddResilienceHandler("transfer", (builder, context) =>
        {
            TimeSpan totalTimeout = transferTimeout(context);
            ConfigureTransferPipeline(builder, in totalTimeout, CreateLogger(context.ServiceProvider));
        });
        transferPipeline.SelectPipelineBy(static _ => AzuraCastPipelineKeys.Select);

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IHttpMessageHandlerBuilderFilter, AzuraCastKeyHandlerFilter>());
        AzuraCastHttpClientBuilders builders = new() { Client = client, Transfer = transfer, StandardPipelineName = standard.PipelineName };
        services.AddKeyedSingleton(clientName, builders);
        return builders;
    }

    private static ILogger CreateLogger(IServiceProvider serviceProvider)
        => serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(AzuraCastLog.CategoryName);

    private static AzuraCastClientOptions GetOptions(IServiceProvider serviceProvider, string instanceName)
        => serviceProvider.GetRequiredService<IOptionsMonitor<AzuraCastClientOptions>>().Get(instanceName);

    private static Uri? GetApiAddress(IServiceProvider serviceProvider, string instanceName)
    {
        try
        {
            return new Uri(GetOptions(serviceProvider, instanceName).ToConnection().BaseAddress, $"{AzuraCastConnection.ApiSegment}/");
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            // Every request URI is absolute, and the call fails when the connection is resolved.
            return null;
        }
    }

    private static TimeSpan GetTransferTimeout(ResilienceHandlerContext context, string instanceName)
    {
        context.EnableReloads<AzuraCastClientOptions>(instanceName);
        try
        {
            return GetOptions(context.ServiceProvider, instanceName).TransferTimeout;
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            return DefaultTransferTimeout;
        }
    }

    private static void ConfigureInstanceResilience(HttpStandardResilienceOptions options, IServiceProvider serviceProvider, string instanceName)
    {
        AzuraCastClientOptions instance;
        try
        {
            instance = GetOptions(serviceProvider, instanceName);
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            // The start-up check of the instance reports the failure, so its pipeline keeps the defaults and the host sees it once.
            return;
        }

        options.AttemptTimeout.Timeout = instance.AttemptTimeout;
        options.TotalRequestTimeout.Timeout = instance.TotalRequestTimeout;
        TimeSpan minimumSampling = instance.AttemptTimeout * 2;
        options.CircuitBreaker.SamplingDuration = (options.CircuitBreaker.SamplingDuration > minimumSampling)
            ? options.CircuitBreaker.SamplingDuration
            : minimumSampling;
    }

    private static bool IsRegistered(IServiceCollection services, string clientName)
    {
        foreach (ServiceDescriptor descriptor in services)
        {
            if (descriptor.IsKeyedService && descriptor.ServiceType == typeof(AzuraCastHttpClientBuilders) && string.Equals(descriptor.ServiceKey as string, clientName, StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    private static void Configure(IHttpClientBuilder builder, Func<IServiceProvider, Uri?> apiAddress)
    {
        builder.ConfigureHttpClient((serviceProvider, client) =>
        {
            client.BaseAddress = apiAddress(serviceProvider);
            client.Timeout = Timeout.InfiniteTimeSpan;
            client.DefaultRequestHeaders.UserAgent.Add(AzuraCastUserAgent.Value);
        });
        builder.ConfigurePrimaryHttpMessageHandler(CreatePrimaryHandler);
        builder.RemoveAllLoggers();
    }

    private static SocketsHttpHandler CreatePrimaryHandler()
        => new()
        {
            AutomaticDecompression = DecompressionMethods.All,
            PooledConnectionLifetime = PooledConnectionLifetime,
            AllowAutoRedirect = false,
            // The shared client serves every connection to a host, so a cookie that one connection receives must never travel with another.
            UseCookies = false
        };

    private static void ConfigureTransferPipeline(ResiliencePipelineBuilder<HttpResponseMessage> builder, in TimeSpan totalTimeout, ILogger logger)
    {
        HttpRetryStrategyOptions retry = new();
        Func<RetryPredicateArguments<HttpResponseMessage>, ValueTask<bool>> anyMethod = retry.ShouldHandle;
        retry.DisableForUnsafeHttpMethods();
        Func<RetryPredicateArguments<HttpResponseMessage>, ValueTask<bool>> safeMethods = retry.ShouldHandle;
        retry.ShouldHandle = async arguments =>
        {
            if (IsEventStream(arguments.Context))
                return false;

            Func<RetryPredicateArguments<HttpResponseMessage>, ValueTask<bool>> handles = (IsRepeatable(arguments.Context))
                ? anyMethod
                : safeMethods;

            return await handles(arguments).ConfigureAwait(false);
        };
        retry.MaxDelay = TransferMaxRetryDelay;
        Func<RetryDelayGeneratorArguments<HttpResponseMessage>, ValueTask<TimeSpan?>>? generator = retry.DelayGenerator;
        if (generator is not null)
            retry.DelayGenerator = async arguments => CapDelay(await generator(arguments).ConfigureAwait(false));

        TimeSpan total = totalTimeout;
        TimeoutStrategyOptions timeout = new()
        {
            Timeout = total,
            TimeoutGenerator = arguments =>
            {
                TimeSpan limit = (IsEventStream(arguments.Context))
                    ? Timeout.InfiniteTimeSpan
                    : GetClientTimeout(arguments.Context, in total);

                return ValueTask.FromResult(limit);
            }
        };
        AzuraCastResilienceLogging.LogTimeouts(timeout, AzuraCastTimeoutNames.Transfer, logger);
        AzuraCastResilienceLogging.LogRetries(retry, logger);
        builder.AddTimeout(timeout);
        builder.AddRetry(retry);
    }

    private static bool IsEventStream(ResilienceContext context)
        => context.GetRequestMessage() is { } message && message.Options.TryGetValue(AzuraCastRequestOptions.IsEventStream, out bool isEventStream) && isEventStream;

    private static bool IsRepeatable(ResilienceContext context)
        => context.GetRequestMessage() is { } message && message.Options.TryGetValue(AzuraCastRequestOptions.IsRepeatable, out bool isRepeatable) && isRepeatable;

    private static TimeSpan GetClientTimeout(ResilienceContext context, in TimeSpan pipelineTimeout)
        => (context.GetRequestMessage() is { } message && message.Options.TryGetValue(AzuraCastRequestOptions.TransferTimeout, out TimeSpan clientTimeout))
            ? clientTimeout
            : pipelineTimeout;

    private static TimeSpan? CapDelay(TimeSpan? delay)
        => (delay > TransferMaxRetryDelay) ? TransferMaxRetryDelay : delay;
}
