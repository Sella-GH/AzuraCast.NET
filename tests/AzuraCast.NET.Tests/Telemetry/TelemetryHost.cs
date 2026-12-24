using System;
using System.Net.Http;

using AzuraCast.Api;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// The public client factory on a server of the test, with a client of a host whose name and key no telemetry may carry.
/// </summary>
internal sealed class TelemetryHost : IDisposable
{
    public const string Host = "secret-host.example";
    public const string Key = "FAKE-KEY-TELEMETRY-0001";

    private readonly ServiceProvider _provider;

    /// <summary>
    /// Initialises a new instance of the <see cref="TelemetryHost"/> class.
    /// </summary>
    /// <param name="server">The server, or <see langword="null"/> to send over the network.</param>
    /// <param name="timeProvider">The clock of the library, or <see langword="null"/> for the system clock.</param>
    /// <param name="configure">Sets the options of the clients.</param>
    public TelemetryHost(HttpMessageHandler? server = null, TimeProvider? timeProvider = null, Action<AzuraCastSharedClientOptions>? configure = null)
    {
        ServiceCollection services = [];
        if (timeProvider is not null)
            services.AddSingleton(timeProvider);

        Action<IHttpClientBuilder> configureClients = (server is null)
            ? static builder => builder.Services.Configure<HttpStandardResilienceOptions>(RootTestKit.PipelineName(builder.Name), HttpTestHost.FastRetries)
            : RootTestKit.Server(server);

        services.AddAzuraCastClientFactory(configure ?? (static _ => { }), configureClients);
        _provider = services.BuildServiceProvider();
        Factory = _provider.GetRequiredService<IAzuraCastClientFactory>();
        Client = Factory.Create(HttpTestHost.CreateConnection(Host, Key));
    }

    public IAzuraCastClientFactory Factory { get; }
    public IAzuraCastClient Client { get; }

    public void Dispose()
        => _provider.Dispose();
}
