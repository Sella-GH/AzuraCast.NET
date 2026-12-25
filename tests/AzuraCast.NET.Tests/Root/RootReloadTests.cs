using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// A reload of the options reaches the pipelines and the body timeout of clients that exist already, and invalid options never leak an unwrapped exception.
/// </summary>
public sealed class RootReloadTests
{
    [Fact]
    public async Task AReloadOfTheAttemptTimeoutEndsTheNextCallAtTheNewValueAsync()
    {
        int mode = RootTestKit.Fast;
        using FakeHttpHandler mockServer = RootTestKit.CreateSwitchServer(() => Volatile.Read(ref mode));
        IConfigurationRoot configuration = CreateConfiguration(attempt: "00:00:30", total: "00:01:00");
        await using ServiceProvider provider = Start(configuration, mockServer, static options =>
        {
            HttpTestHost.FastRetries(options);
            options.Retry.MaxRetryAttempts = 1;
        });
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Volatile.Write(ref mode, RootTestKit.Hang);
        Change(configuration, "AttemptTimeout", "00:00:01");
        using CancellationTokenSource guard = RootTestKit.CreateGuard();

        Stopwatch watch = Stopwatch.StartNew();
        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, guard.Token));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.Equal(3, mockServer.Seen.Count);
        Assert.InRange(watch.Elapsed, TimeSpan.Zero, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task AReloadOfTheTotalRequestTimeoutEndsTheNextCallAtTheNewValueAsync()
    {
        int mode = RootTestKit.Fast;
        using FakeHttpHandler mockServer = RootTestKit.CreateSwitchServer(() => Volatile.Read(ref mode));
        IConfigurationRoot configuration = CreateConfiguration(attempt: "00:00:01", total: "00:01:00");
        await using ServiceProvider provider = Start(configuration, mockServer, HttpTestHost.FastRetries);
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Volatile.Write(ref mode, RootTestKit.Hang);
        Change(configuration, "TotalRequestTimeout", "00:00:02");
        using CancellationTokenSource guard = RootTestKit.CreateGuard();

        Stopwatch watch = Stopwatch.StartNew();
        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, guard.Token));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.InRange(mockServer.Seen.Count, 3, 4);
        Assert.InRange(watch.Elapsed, TimeSpan.Zero, TimeSpan.FromSeconds(3.5));
    }

    [Fact]
    public async Task AReloadOfTheTransferTimeoutReachesADownloadToAnAuthorityThatWasUsedAlreadyAsync()
    {
        int mode = RootTestKit.Fast;
        using FakeHttpHandler stubServer = RootTestKit.CreateSwitchServer(() => Volatile.Read(ref mode));
        IConfigurationRoot configuration = CreateConfiguration(attempt: "00:00:30", total: "00:01:00");
        await using ServiceProvider provider = Start(configuration, stubServer, HttpTestHost.FastRetries);
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        await using (AzuraCastDownload first = await RootTestKit.SendDownloadAsync(client, TestContext.Current.CancellationToken))
        {
            Assert.NotNull(first.Stream);
        }

        Volatile.Write(ref mode, RootTestKit.Hang);
        Change(configuration, "TransferTimeout", "00:00:01");
        using CancellationTokenSource guard = RootTestKit.CreateGuard();

        Stopwatch watch = Stopwatch.StartNew();
        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDownloadAsync(client, guard.Token));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.InRange(watch.Elapsed, TimeSpan.Zero, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task AReloadOfTheChunkSizeAppliesToTheNextUploadOfAKeyedClientAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        IConfigurationRoot configuration = CreateConfiguration(attempt: "00:00:30", total: "00:01:00");
        await using ServiceProvider provider = Start(configuration, mockServer, HttpTestHost.FastRetries);
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        await using MemoryStream file = new(new byte[100 * 1024]);
        await client.Station(1).Media.UploadAsync(file, "a.mp3", cancellationToken: TestContext.Current.CancellationToken);
        Assert.Single(mockServer.Seen);

        Change(configuration, "UploadChunkSize", "65536");
        file.Position = 0;
        await client.Station(1).Media.UploadAsync(file, "a.mp3", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(3, mockServer.Seen.Count);
    }

    [Fact]
    public async Task AReloadOfTheBodyTimeoutAppliesToAKeyedClientThatExistsAlreadyAsync()
    {
        int mode = RootTestKit.Fast;
        using FakeHttpHandler stubServer = RootTestKit.CreateSwitchServer(() => Volatile.Read(ref mode));
        IConfigurationRoot configuration = CreateConfiguration(attempt: "00:00:30", total: "00:01:00");
        await using ServiceProvider provider = Start(configuration, stubServer, HttpTestHost.FastRetries);
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Volatile.Write(ref mode, RootTestKit.Stall);
        Change(configuration, "BodyTimeout", "00:00:01");
        using CancellationTokenSource guard = RootTestKit.CreateGuard();

        Stopwatch watch = Stopwatch.StartNew();
        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, guard.Token));

        Assert.IsType<OperationCanceledException>(exception.InnerException, exactMatch: false);
        Assert.InRange(watch.Elapsed, TimeSpan.Zero, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task AKeyedClientResolvedAfterAnInvalidReloadSucceedsAndItsCallFailsAsAConnectionExceptionAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(attempt: "00:00:30", total: "00:01:00");
        await using ServiceProvider provider = Start(configuration, mockServer, HttpTestHost.FastRetries);
        Change(configuration, "ApiKey", RootTestKit.BadKey);

        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        IHttpClientFactory factory = provider.GetRequiredService<IHttpClientFactory>();
        string name = AzuraCastHttpClientNames.ForInstance("main");
        using HttpClient ordinary = factory.CreateClient(name);
        using HttpClient transfer = factory.CreateClient(AzuraCastHttpClientNames.ForTransfer(name));

        Assert.Null(ordinary.BaseAddress);
        Assert.Null(transfer.BaseAddress);
        await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));
        Assert.Empty(mockServer.Seen);
    }

    [Fact]
    public async Task AnInvalidReloadStaysInsideTheReloadAndTheNextValidReloadStillReachesTheListenersAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(attempt: "00:00:30", total: "00:01:00");
        await using ServiceProvider provider = Start(configuration, stubServer, HttpTestHost.FastRetries);
        IOptionsMonitor<AzuraCastClientOptions> monitor = provider.GetRequiredService<IOptionsMonitor<AzuraCastClientOptions>>();
        _ = monitor.Get("main");
        List<string?> changes = [];
        using IDisposable? listener = monitor.OnChange((_, name) => changes.Add(name));

        configuration["AzuraCast:ApiKey"] = RootTestKit.BadKey;
        Exception? failure = Record.Exception(configuration.Reload);
        Change(configuration, "ApiKey", RootTestKit.Key);

        Assert.Null(failure);
        Assert.Equal(["main"], changes);
    }

    [Fact]
    public async Task TheFactoryMakesAClientOfInvalidOptionsWithoutAStartCheckAndItsCallFailsAsAConnectionExceptionAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", static options => options.ApiKey = RootTestKit.Key, RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();

        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");

        await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));
        Assert.Empty(mockServer.Seen);
    }

    private static IConfigurationRoot CreateConfiguration(string attempt, string total)
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:ApiKey"] = RootTestKit.Key,
            ["AzuraCast:AttemptTimeout"] = attempt,
            ["AzuraCast:TotalRequestTimeout"] = total,
            ["AzuraCast:BodyTimeout"] = "00:00:30",
            ["AzuraCast:TransferTimeout"] = "00:30:00"
        };

        return RootTestKit.CreateConfiguration(values);
    }

    private static ServiceProvider Start(IConfigurationRoot configuration, HttpMessageHandler server, Action<HttpStandardResilienceOptions> configureResilience)
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast"), RootTestKit.Server(server, configureResilience));
        return services.BuildServiceProvider();
    }

    private static void Change(IConfigurationRoot configuration, string option, string value)
    {
        configuration[$"AzuraCast:{option}"] = value;
        configuration.Reload();
    }
}
