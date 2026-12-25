using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// What the tests share around the public client: a service collection with fake logging, fake servers, the address and the key of a client, its options, and sends through the context that an area class uses.
/// </summary>
internal static class RootTestKit
{
    public const string Host = "radio.example";
    public const string Address = "https://" + Host + "/";
    public const string Key = "FAKE-KEY-ROOT-0001";
    public const string BadKey = "FAKE KEY";
    public const string Directories = """{"rows":[]}""";

    /// <summary>
    /// The mode of <see cref="CreateSwitchServer"/> that answers with a list of directories.
    /// </summary>
    public const int Fast = 0;

    /// <summary>
    /// The mode of <see cref="CreateSwitchServer"/> that never answers.
    /// </summary>
    public const int Hang = 1;

    /// <summary>
    /// The mode of <see cref="CreateSwitchServer"/> whose answer has a body that never arrives.
    /// </summary>
    public const int Stall = 2;

    public static ServiceCollection CreateServices(LogLevel minimumLevel = LogLevel.Information)
    {
        ServiceCollection services = [];
        services.AddLogging(builder => builder.SetMinimumLevel(minimumLevel).AddFakeLogging());
        return services;
    }

    /// <summary>
    /// Gives the name of the standard resilience pipeline of a client.
    /// </summary>
    /// <param name="clientName">The name of the HTTP client.</param>
    public static string PipelineName(string clientName)
        => $"{clientName}-standard";

    /// <summary>
    /// Puts a fake server behind every client that a registration creates, and configures the standard pipeline with <paramref name="configureResilience"/>, or with fast retries without one.
    /// </summary>
    public static Action<IHttpClientBuilder> Server(HttpMessageHandler server, Action<HttpStandardResilienceOptions>? configureResilience = null)
    {
        ArgumentNullException.ThrowIfNull(server);

        return builder =>
        {
            builder.ConfigurePrimaryHttpMessageHandler(() => server);
            builder.Services.Configure<HttpStandardResilienceOptions>(PipelineName(builder.Name), configureResilience ?? HttpTestHost.FastRetries);
        };
    }

    /// <summary>
    /// Creates a fake server that answers every request with a list of directories without a row.
    /// </summary>
    public static FakeHttpHandler CreateDirectoriesServer()
        => FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(Directories));

    /// <summary>
    /// Creates a fake server whose answer to each request the mode of that moment decides.
    /// </summary>
    /// <param name="mode">Reads the mode: <see cref="Fast"/>, <see cref="Hang"/> or <see cref="Stall"/>.</param>
    public static FakeHttpHandler CreateSwitchServer(Func<int> mode)
        => new(async (_, cancellationToken) =>
        {
            switch (mode())
            {
                case Hang:
                    await Task.Delay(Timeout.InfiniteTimeSpan, TimeProvider.System, cancellationToken);
                    return new HttpResponseMessage(HttpStatusCode.OK);

                case Stall:
                    return HttpTestHost.CreateStalledAnswer();

                default:
                    return FakeHttpHandler.Json(Directories);
            }
        });

    /// <summary>
    /// Creates the token source of a call that must not hang: the end of the test cancels it, and so do 15 seconds.
    /// </summary>
    public static CancellationTokenSource CreateGuard()
    {
        CancellationTokenSource guard = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        guard.CancelAfter(TimeSpan.FromSeconds(15));
        return guard;
    }

    /// <summary>
    /// Runs the check that a host runs at start for every option with <see cref="OptionsBuilderExtensions.ValidateOnStart{TOptions}"/>.
    /// </summary>
    public static async Task ValidateOnStartAsync(IServiceProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);

#if NET11_0_OR_GREATER
        await provider.GetRequiredService<IAsyncStartupValidator>().ValidateAsync(TestContext.Current.CancellationToken);
#else
        await Task.CompletedTask;
        provider.GetRequiredService<IStartupValidator>().Validate();
#endif
    }

    public static IConfigurationRoot CreateConfiguration(IReadOnlyDictionary<string, string?> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        return new ConfigurationBuilder().AddInMemoryCollection(values).Build();
    }

    public static void SetValid(AzuraCastClientOptions options, string host = Host, string? key = Key)
    {
        ArgumentNullException.ThrowIfNull(options);

        options.BaseAddress = new Uri($"https://{host}/");
        options.ApiKey = key;
    }

    public static async Task<AzuraCastStationFileDirectories> SendDirectoriesAsync(IAzuraCastClient client, AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(station);

        AzuraCastClientContext context = Assert.IsType<AzuraCastApiClient>(client).Context;
        AzuraCastConnection connection = await context.ResolveAsync(AzuraCastOperationScope.Station, station, cancellationToken);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> request = new(StationsMediaOperations.GetStationFileDirectories);
        request.With("station_id", station.PathValue);
        return await context.Sender.SendAsync(connection, request, cancellationToken);
    }

    public static async Task<AzuraCastDownload> SendDownloadAsync(IAzuraCastClient client, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(client);

        AzuraCastClientContext context = Assert.IsType<AzuraCastApiClient>(client).Context;
        AzuraCastConnection connection = await context.ResolveAsync(AzuraCastOperationScope.Station, 1, cancellationToken);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> request = new(StationsMediaOperations.GetStationFileDownload);
        request.With("station_id", 1).With("file", "a.mp3");
        return await context.Sender.SendDownloadAsync(connection, request, cancellationToken);
    }

    public static IAzuraCastClient MakeShared(IAzuraCastClientFactory factory, bool byResolver, AzuraCastSharedClientOptions? options)
    {
        ArgumentNullException.ThrowIfNull(factory);

        AzuraCastConnection connection = HttpTestHost.CreateConnection(apiKey: Key);
        IAzuraCastConnectionResolver resolver = new AzuraCastFixedConnectionResolver(connection);
        return (byResolver)
            ? MakeByResolver(factory, resolver, options)
            : MakeByConnection(factory, connection, options);
    }

    /// <summary>
    /// Calls a server whose body never arrives and requires that the call fails when the body timeout has passed, and not before.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="clock">The clock of the client.</param>
    /// <param name="bodyTimeout">The expected body timeout.</param>
    public static async Task AssertStalledBodyRunsOutAsync(IAzuraCastClient client, FakeHttpTimerClock clock, TimeSpan bodyTimeout)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(clock);

        Task<Exception?> failure = Record.ExceptionAsync(async () => await SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken)).AsTask();
        await clock.WaitForTimerAsync(bodyTimeout);
        await HttpTestHost.AssertRunsOutAsync(failure, clock, bodyTimeout);

        Assert.IsType<AzuraCastTransportException>(await failure);
    }

    public static async Task UploadAsync(IAzuraCastClient client, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(client);

        await using MemoryStream file = new([1, 2, 3]);
        await client.Station(1).Media.UploadAsync(file, "a.mp3", cancellationToken: cancellationToken);
    }

    public static AzuraCastClientOptions GetOptions(IServiceProvider provider, string name)
    {
        ArgumentNullException.ThrowIfNull(provider);

        return provider.GetRequiredService<IOptionsMonitor<AzuraCastClientOptions>>().Get(name);
    }

    private static IAzuraCastClient MakeByResolver(IAzuraCastClientFactory factory, IAzuraCastConnectionResolver resolver, AzuraCastSharedClientOptions? options)
        => (options is null) ? factory.Create(resolver) : factory.Create(resolver, options);

    private static IAzuraCastClient MakeByConnection(IAzuraCastClientFactory factory, AzuraCastConnection connection, AzuraCastSharedClientOptions? options)
        => (options is null) ? factory.Create(connection) : factory.Create(connection, options);
}
