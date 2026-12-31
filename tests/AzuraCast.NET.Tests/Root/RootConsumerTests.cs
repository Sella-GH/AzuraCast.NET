using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Stations;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// A consumer of the library: the client without a service collection and the root of a real client.
/// </summary>
public sealed class RootConsumerTests
{
    [Fact]
    public async Task TheClientOfTheStaticFactoryCallsItsConnectionAsync()
    {
        using HttpLocalServer server = new(static _ => HttpLocalResponse.Json(RootTestKit.Directories));
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), RootTestKit.Key, allowInsecureHttp: true);

        IAzuraCastClient client = AzuraCastClient.Create(connection);
        IAzuraCastClient viaResolver = AzuraCastClient.Create(new AzuraCastFixedConnectionResolver(connection));
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(viaResolver, 2, TestContext.Current.CancellationToken);

        Assert.Equal(2, server.Seen.Count);
        Assert.All(server.Seen, static request => Assert.Equal(RootTestKit.Key, request.Header(RecordedAzuraCastClient.KeyHeader)));
        Assert.Equal("/api/station/1/files/directories", server.Seen[0].Uri.AbsolutePath);
        Assert.Equal("/api/station/2/files/directories", server.Seen[1].Uri.AbsolutePath);
        Assert.Throws<ArgumentNullException>(static () => AzuraCastClient.Create(NullArgument.Of<AzuraCastConnection>()));
        Assert.Throws<ArgumentNullException>(static () => AzuraCastClient.Create(NullArgument.Of<IAzuraCastConnectionResolver>()));
    }

    [Fact]
    public async Task TheTransferTimeoutOfTheOptionsEndsADownloadWhoseHeadersNeverComeOnTheStaticClientAsync()
    {
        using ManualResetEventSlim release = new();
        using HttpLocalServer server = new(_ =>
        {
            release.Wait(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);
            return HttpLocalResponse.Json(RootTestKit.Directories);
        });
        try
        {
            AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), RootTestKit.Key, allowInsecureHttp: true);
            AzuraCastSharedClientOptions options = new() { TransferTimeout = TimeSpan.FromSeconds(1) };
            IAzuraCastClient byConnection = AzuraCastClient.Create(connection, options);
            IAzuraCastClient byResolver = AzuraCastClient.Create(new AzuraCastFixedConnectionResolver(connection), options);

            AzuraCastTransportException first = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDownloadAsync(byConnection, TestContext.Current.CancellationToken));
            AzuraCastTransportException second = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDownloadAsync(byResolver, TestContext.Current.CancellationToken));

            Assert.IsType<TimeoutRejectedException>(first.InnerException);
            Assert.IsType<TimeoutRejectedException>(second.InnerException);
        }
        finally
        {
            release.Set();
        }
    }

    [Fact]
    public void NullOptionsAreRefusedByBothStaticOverloads()
    {
        AzuraCastConnection connection = new(new Uri(RootTestKit.Address));
        AzuraCastFixedConnectionResolver resolver = new(connection);

        Assert.Throws<ArgumentNullException>(() => AzuraCastClient.Create(connection, NullArgument.Of<AzuraCastSharedClientOptions>()));
        Assert.Throws<ArgumentNullException>(() => AzuraCastClient.Create(resolver, NullArgument.Of<AzuraCastSharedClientOptions>()));
    }

    [Fact]
    public async Task TheRootOfARealClientHasItsAreasAndANewCheapScopeForEachStationAsync()
    {
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory();
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(new AzuraCastConnection(new Uri(RootTestKit.Address)));

        IAzuraCastStation first = client.Station(7);
        IAzuraCastStation second = client.Station("my_radio");

        Assert.Same(client.PublicApi, client.PublicApi);
        Assert.Same(client.Account, client.Account);
        Assert.Same(client.Admin, client.Admin);
        Assert.NotSame(first, client.Station(7));
        Assert.Equal(7L, first.Station.Id);
        Assert.Equal("my_radio", second.Station.ShortName);
        Assert.Throws<ArgumentNullException>(() => client.Station(NullArgument.Of<AzuraCastStationRef>()));
    }
}
