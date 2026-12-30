using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Operations;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The Debug events of the connection of a call: 2100 when the resolver gave one, 2101 when the options of an instance reload.
/// </summary>
public sealed class LoggingConnectionEventTests
{
    [Fact]
    public async Task AResolvedConnectionIsLoggedWithTheScopeAndTheStationIdAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        await using ServiceProvider provider = StartShared(stubServer);
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(HttpTestHost.CreateConnection(apiKey: RootTestKit.Key));

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        FakeLogRecord record = Assert.Single(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 2100));
        Assert.Equal("ConnectionResolved", record.Id.Name);
        Assert.Equal(LogLevel.Debug, record.Level);
        Assert.Equal("AzuraCast.Api.AzuraCastClientContext", record.Category);
        Assert.Equal("The resolver gave the connection for the scope Station and station 1", record.Message);
    }

    [Fact]
    public async Task AStationNamedByItsShortNameIsLoggedByItAndNoStationAsNoneAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        await using ServiceProvider provider = StartShared(stubServer);
        AzuraCastApiClient client = Assert.IsType<AzuraCastApiClient>(provider.GetRequiredService<IAzuraCastClientFactory>().Create(HttpTestHost.CreateConnection(apiKey: RootTestKit.Key)));

        _ = await client.Context.ResolveAsync(AzuraCastOperationScope.Station, "my_radio", TestContext.Current.CancellationToken);
        _ = await client.Context.ResolveAsync(AzuraCastOperationScope.Public, station: null, TestContext.Current.CancellationToken);

        IReadOnlyList<FakeLogRecord> records = LoggingTestKit.WithId(provider.GetFakeLogCollector(), 2100);
        Assert.Equal("The resolver gave the connection for the scope Station and station my_radio", records[0].Message);
        Assert.Equal("The resolver gave the connection for the scope Public and station none", records[1].Message);
        Assert.All(records, static record => Assert.DoesNotContain(LoggingTestKit.Host, record.Message, StringComparison.Ordinal));
    }

    [Fact]
    public async Task AFailedResolveIsNotLoggedAsResolvedAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Debug);
        services.AddAzuraCast("main", static options => options.ApiKey = RootTestKit.Key, RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");

        await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));

        Assert.Empty(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 2100));
    }

    [Fact]
    public async Task ReloadedOptionsAreLoggedOnTheNextCallAndNotOnTheFirstBuildAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:ApiKey"] = RootTestKit.Key
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Debug);
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast"), RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");
        FakeLogCollector logs = provider.GetFakeLogCollector();

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Assert.Empty(LoggingTestKit.WithId(logs, 2101));
        configuration["AzuraCast:BodyTimeout"] = "00:00:20";
        configuration.Reload();
        Assert.Empty(LoggingTestKit.WithId(logs, 2101));
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        FakeLogRecord record = Assert.Single(LoggingTestKit.WithId(logs, 2101));
        Assert.Equal("InstanceOptionsReloaded", record.Id.Name);
        Assert.Equal("AzuraCast.Api.AzuraCastInstanceConnectionResolver", record.Category);
        Assert.Equal(LogLevel.Debug, record.Level);
        Assert.Equal("The options of the instance main changed, so the next call uses them", record.Message);
    }

    private static ServiceProvider StartShared(FakeHttpHandler server)
    {
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Debug);
        services.AddAzuraCastClientFactory(RootTestKit.Server(server));
        return services.BuildServiceProvider();
    }
}
