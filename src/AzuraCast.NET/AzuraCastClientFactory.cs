using System;
using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Net.Http;
using System.Threading;

using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Telemetry;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AzuraCast.Api;

/// <inheritdoc cref="IAzuraCastClientFactory"/>
/// <remarks>
/// The clients send through the named clients that the registration added.
/// </remarks>
internal sealed class AzuraCastClientFactory : IAzuraCastClientFactory
{
    private static readonly AzuraCastSharedClientOptions SharedDefaults = new();
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<AzuraCastClientFactory> _logger;
    private readonly TimeProvider _timeProvider;
    private readonly IOptionsMonitor<AzuraCastClientOptions> _options;
    private readonly IOptionsMonitor<AzuraCastSharedClientOptions> _sharedOptions;
    private readonly IServiceProviderIsKeyedService _services;
    private readonly AzuraCastTelemetry _telemetry;
    private readonly ConcurrentDictionary<string, bool> _warnedInstances = [with(StringComparer.Ordinal)];
    private int _warnedShared;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastClientFactory"/> class.
    /// </summary>
    /// <param name="httpClientFactory">The factory of the named clients.</param>
    /// <param name="loggerFactory">The factory of the loggers of the classes of the clients.</param>
    /// <param name="options">The monitor of the named options of the instances.</param>
    /// <param name="sharedOptions">The monitor of the options of the clients of connections and resolvers that the host sets.</param>
    /// <param name="services">Tells which instances were registered by name.</param>
    /// <param name="meterFactory">The factory of the meter that measures the calls, which <see cref="Microsoft.Extensions.DependencyInjection.HttpClientFactoryServiceCollectionExtensions.AddHttpClient(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/> registers.</param>
    /// <param name="timeProvider">The clock of the clients, for waits, timeouts and durations, or <see langword="null"/> for the system clock when the host registers none.</param>
    public AzuraCastClientFactory(IHttpClientFactory httpClientFactory, ILoggerFactory loggerFactory, IOptionsMonitor<AzuraCastClientOptions> options, IOptionsMonitor<AzuraCastSharedClientOptions> sharedOptions, IServiceProviderIsKeyedService services, IMeterFactory meterFactory, TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(httpClientFactory);
        ArgumentNullException.ThrowIfNull(loggerFactory);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(sharedOptions);
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(meterFactory);

        _httpClientFactory = httpClientFactory;
        _loggerFactory = loggerFactory;
        _logger = loggerFactory.CreateLogger<AzuraCastClientFactory>();
        _timeProvider = timeProvider ?? TimeProvider.System;
        _options = options;
        _sharedOptions = sharedOptions;
        _services = services;
        _telemetry = new AzuraCastTelemetry(meterFactory, _timeProvider);
    }

    /// <inheritdoc/>
    public IAzuraCastClient Create(AzuraCastConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        return Create(new AzuraCastFixedConnectionResolver(connection));
    }

    /// <inheritdoc/>
    public IAzuraCastClient Create(IAzuraCastConnectionResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);

        return CreateShared(resolver, own: null);
    }

    /// <inheritdoc/>
    public IAzuraCastClient Create(AzuraCastConnection connection, AzuraCastSharedClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(options);

        return CreateShared(new AzuraCastFixedConnectionResolver(connection), options.Copy());
    }

    /// <inheritdoc/>
    public IAzuraCastClient Create(IAzuraCastConnectionResolver resolver, AzuraCastSharedClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        ArgumentNullException.ThrowIfNull(options);

        return CreateShared(resolver, options.Copy());
    }

    /// <inheritdoc/>
    public IAzuraCastClient Create(string name)
    {
        AzuraCastInstanceName.ThrowIfInvalid(name);

        string clientName = AzuraCastHttpClientNames.ForInstance(name);
        if (!_services.IsKeyedService(typeof(AzuraCastHttpClientBuilders), clientName))
            throw new InvalidOperationException($"No AzuraCast instance named '{name}' is registered.");

        AzuraCastInstanceConnectionResolver resolver = new(_options, name, _loggerFactory);
        _ = GetLogSensitiveData(name);
        return CreateClient(clientName, resolver, () => GetBodyTimeout(name), () => GetTransferTimeout(name), () => GetUploadChunkSize(name), () => GetLogSensitiveData(name));
    }

    private AzuraCastApiClient CreateShared(IAzuraCastConnectionResolver resolver, AzuraCastSharedClientOptions? own)
    {
        IAzuraCastConnectionResolver checkedResolver = (own is { IsComplete: true })
            ? resolver
            : new AzuraCastSharedOptionsResolver(resolver, _sharedOptions);

        _ = GetSharedLogSensitiveData(own);
        return CreateClient
        (
            AzuraCastHttpClientNames.Shared,
            checkedResolver,
            () => (own is { IsBodyTimeoutSet: true }) ? own.BodyTimeout : GetHostOptions().BodyTimeout,
            () => (own is { IsTransferTimeoutSet: true }) ? own.TransferTimeout : GetHostOptions().TransferTimeout,
            () => (own is { IsUploadChunkSizeSet: true }) ? own.UploadChunkSize : GetHostOptions().UploadChunkSize,
            () => GetSharedLogSensitiveData(own)
        );
    }

    private AzuraCastSharedClientOptions GetHostOptions()
    {
        try
        {
            return _sharedOptions.CurrentValue;
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            // The resolver of the client fails the call, so the sender only needs a value until then.
            return SharedDefaults;
        }
    }

    private bool GetSharedLogSensitiveData(AzuraCastSharedClientOptions? own)
    {
        bool logSensitiveData = (own is { IsLogSensitiveDataSet: true })
            ? own.LogSensitiveData
            : GetHostOptions().LogSensitiveData;

        if (logSensitiveData && _logger.IsEnabled(LogLevel.Warning) && Interlocked.Exchange(ref _warnedShared, 1) is 0)
            _logger.SharedSensitiveDataLoggingEnabled();

        return logSensitiveData;
    }

    private AzuraCastApiClient CreateClient(string clientName, IAzuraCastConnectionResolver resolver, Func<TimeSpan> bodyTimeout, Func<TimeSpan> transferTimeout, Func<int> uploadChunkSize, Func<bool> logSensitiveData)
    {
        AzuraCastHttpSender sender = new(_httpClientFactory, clientName, _loggerFactory, _timeProvider, bodyTimeout, transferTimeout, uploadChunkSize, logSensitiveData);
        return new AzuraCastApiClient(new AzuraCastClientContext(sender, resolver, _telemetry));
    }

    private TimeSpan GetBodyTimeout(string name)
    {
        try
        {
            return _options.Get(name).BodyTimeout;
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            return AzuraCastHttpSender.DefaultBodyTimeout;
        }
    }

    private TimeSpan GetTransferTimeout(string name)
    {
        try
        {
            return _options.Get(name).TransferTimeout;
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            return AzuraCastHttpClientRegistration.DefaultTransferTimeout;
        }
    }

    private int GetUploadChunkSize(string name)
    {
        try
        {
            return _options.Get(name).UploadChunkSize;
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            return AzuraCastHttpSender.DefaultUploadChunkSize;
        }
    }

    private bool GetLogSensitiveData(string name)
    {
        bool logSensitiveData;
        try
        {
            logSensitiveData = _options.Get(name).LogSensitiveData;
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            return false;
        }

        if (logSensitiveData && _logger.IsEnabled(LogLevel.Warning) && _warnedInstances.TryAdd(name, value: true))
            _logger.SensitiveDataLoggingEnabled(name);

        return logSensitiveData;
    }
}
