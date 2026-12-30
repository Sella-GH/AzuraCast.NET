using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using AzuraCast.Api;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The option LogSensitiveData and its start warnings: 1006 once for each instance name and 1007 once for each factory that makes a client of a connection or a resolver, never while the switch is off, and never for a client without options.
/// </summary>
public sealed class LoggingSensitiveDataWarningTests
{
    private const string SharedWarningText = "Sensitive data logging is on for a client of a connection or a resolver: Trace records carry the API key, the host, the headers and the bodies, so use it in development only";
    private const string WarningText = "Sensitive data logging is on for the instance main: Trace records carry the API key, the host, the headers and the bodies, so use it in development only";

    [Fact]
    public void TheSwitchIsOffByDefault()
        => Assert.False(new AzuraCastClientOptions().LogSensitiveData);

    [Fact]
    public async Task NoWarningIsLoggedWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(logSensitiveData: false);
        await using ServiceProvider provider = Start(configuration, stubServer, "main");
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();

        IAzuraCastClient first = factory.Create("main");
        IAzuraCastClient second = factory.Create("main");
        await RootTestKit.SendDirectoriesAsync(first, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(second, 1, TestContext.Current.CancellationToken);

        Assert.Empty(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1006));
    }

    [Fact]
    public async Task AnInstanceThatStartsWithTheSwitchOnWarnsOnceAtCreateAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(logSensitiveData: true);
        await using ServiceProvider provider = Start(configuration, stubServer, "main");
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();

        IAzuraCastClient first = factory.Create("main");
        Assert.Single(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1006));
        IAzuraCastClient second = factory.Create("main");
        await RootTestKit.SendDirectoriesAsync(first, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(second, 1, TestContext.Current.CancellationToken);

        FakeLogRecord warning = Assert.Single(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1006));
        Assert.Equal("SensitiveDataLoggingEnabled", warning.Id.Name);
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Equal("AzuraCast.Api.AzuraCastClientFactory", warning.Category);
        Assert.Equal(WarningText, warning.Message);
        Assert.Equal("main", LoggingTestKit.State(warning, "InstanceName"));
    }

    [Fact]
    public async Task AReloadThatTurnsTheSwitchOnWarnsOnTheNextCallAndOnlyOnceAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(logSensitiveData: false);
        await using ServiceProvider provider = Start(configuration, stubServer, "main");
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");
        FakeLogCollector logs = provider.GetFakeLogCollector();
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Assert.Empty(LoggingTestKit.WithId(logs, 1006));

        Change(configuration, "true");
        Assert.Empty(LoggingTestKit.WithId(logs, 1006));
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Assert.Single(LoggingTestKit.WithId(logs, 1006));

        Change(configuration, "false");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Change(configuration, "true");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        _ = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");

        Assert.Single(LoggingTestKit.WithId(logs, 1006));
    }

    [Fact]
    public async Task TheSwitchOfAReloadedInstanceDecidesWhatTheTraceRecordsCarryAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(logSensitiveData: false);
        await using ServiceProvider provider = Start(configuration, stubServer, "main");
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");
        FakeLogCollector logs = provider.GetFakeLogCollector();

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Change(configuration, "true");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        IReadOnlyList<FakeLogRecord> sending = LoggingTestKit.WithId(logs, 3000);
        Assert.Equal(2, sending.Count);
        Assert.Contains("X-API-Key: ***", LoggingTestKit.State(sending[0], "Headers"), StringComparison.Ordinal);
        Assert.Contains($"X-API-Key: {RootTestKit.Key}", LoggingTestKit.State(sending[1], "Headers"), StringComparison.Ordinal);
        Assert.StartsWith(RootTestKit.Address, LoggingTestKit.State(sending[1], "Url"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task EveryInstanceWarnsOnceUnderItsOwnNameAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["Main:BaseAddress"] = RootTestKit.Address,
            ["Main:LogSensitiveData"] = "true",
            ["Other:BaseAddress"] = "https://other.example/",
            ["Other:LogSensitiveData"] = "true",
            ["Quiet:BaseAddress"] = "https://quiet.example/"
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCast("main", configuration.GetSection("Main"), RootTestKit.Server(stubServer));
        services.AddAzuraCast("other", configuration.GetSection("Other"), RootTestKit.Server(stubServer));
        services.AddAzuraCast("quiet", configuration.GetSection("Quiet"), RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();

        _ = factory.Create("main");
        _ = factory.Create("other");
        _ = factory.Create("quiet");
        _ = factory.Create("other");

        IReadOnlyList<FakeLogRecord> warnings = LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1006);
        Assert.Equal(2, warnings.Count);
        Assert.Equal("main", LoggingTestKit.State(warnings[0], "InstanceName"));
        Assert.Equal("other", LoggingTestKit.State(warnings[1], "InstanceName"));
    }

    [Fact]
    public async Task AClientWithoutOptionsNeverWarnsAndNeverLogsRawDataAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCastClientFactory(RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();
        AzuraCastConnection connection = HttpTestHost.CreateConnection(apiKey: RootTestKit.Key);

        IAzuraCastClient byConnection = factory.Create(connection);
        IAzuraCastClient byResolver = factory.Create(new AzuraCastFixedConnectionResolver(connection));
        await RootTestKit.SendDirectoriesAsync(byConnection, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(byResolver, 1, TestContext.Current.CancellationToken);

        FakeLogCollector logs = provider.GetFakeLogCollector();
        Assert.Empty(LoggingTestKit.WithId(logs, 1006));
        Assert.Empty(LoggingTestKit.WithId(logs, 1007));
        IReadOnlyList<FakeLogRecord> sending = LoggingTestKit.WithId(logs, 3000);
        Assert.Equal(2, sending.Count);
        Assert.All(sending, static record =>
        {
            Assert.Contains("X-API-Key: ***", LoggingTestKit.State(record, "Headers"), StringComparison.Ordinal);
            Assert.DoesNotContain(RootTestKit.Key, record.Message, StringComparison.Ordinal);
            Assert.DoesNotContain(LoggingTestKit.Host, record.Message, StringComparison.Ordinal);
        });
    }

    [Fact]
    public async Task AClientWithoutOptionsNeverWarnsEvenWhenAnInstanceDoesAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(logSensitiveData: true);
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast"), RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();

        _ = factory.Create("main");
        _ = factory.Create(HttpTestHost.CreateConnection(apiKey: RootTestKit.Key));

        Assert.Single(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1006));
        Assert.Empty(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1007));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheHostWideSwitchWarnsOnceForTheFactoryAtTheFirstCreateAsync(bool byResolver)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCastClientFactory(static options => options.LogSensitiveData = true, RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();
        FakeLogCollector logs = provider.GetFakeLogCollector();

        _ = RootTestKit.MakeShared(factory, byResolver, options: null);
        Assert.Single(LoggingTestKit.WithId(logs, 1007));
        _ = RootTestKit.MakeShared(factory, byResolver, options: null);
        _ = RootTestKit.MakeShared(factory, !byResolver, options: null);

        FakeLogRecord warning = Assert.Single(LoggingTestKit.WithId(logs, 1007));
        Assert.Equal("SharedSensitiveDataLoggingEnabled", warning.Id.Name);
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Equal("AzuraCast.Api.AzuraCastClientFactory", warning.Category);
        Assert.Equal(SharedWarningText, warning.Message);
        Assert.Empty(LoggingTestKit.WithId(logs, 1006));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheSwitchOfOneCallWarnsOnceForTheFactoryAsync(bool byResolver)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCastClientFactory(RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();
        FakeLogCollector logs = provider.GetFakeLogCollector();
        AzuraCastSharedClientOptions off = new();
        AzuraCastSharedClientOptions on = new() { LogSensitiveData = true };

        _ = RootTestKit.MakeShared(factory, byResolver, off);
        Assert.Empty(LoggingTestKit.WithId(logs, 1007));
        _ = RootTestKit.MakeShared(factory, byResolver, on);
        Assert.Single(LoggingTestKit.WithId(logs, 1007));
        _ = RootTestKit.MakeShared(factory, !byResolver, on);

        FakeLogRecord warning = Assert.Single(LoggingTestKit.WithId(logs, 1007));
        Assert.Equal(SharedWarningText, warning.Message);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NoSharedWarningIsLoggedWhileTheSwitchIsOffAsync(bool byResolver)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCastClientFactory(static options => options.LogSensitiveData = false, RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();
        AzuraCastSharedClientOptions off = new();

        IAzuraCastClient byHost = RootTestKit.MakeShared(factory, byResolver, options: null);
        IAzuraCastClient byCall = RootTestKit.MakeShared(factory, byResolver, off);
        await RootTestKit.SendDirectoriesAsync(byHost, 1, TestContext.Current.CancellationToken);
        await RootTestKit.SendDirectoriesAsync(byCall, 1, TestContext.Current.CancellationToken);

        Assert.Empty(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1007));
    }

    private static IConfigurationRoot CreateConfiguration(bool logSensitiveData)
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:BaseAddress"] = RootTestKit.Address,
            ["AzuraCast:ApiKey"] = RootTestKit.Key,
            ["AzuraCast:LogSensitiveData"] = (logSensitiveData) ? "true" : "false"
        };

        return RootTestKit.CreateConfiguration(values);
    }

    private static ServiceProvider Start(IConfigurationRoot configuration, FakeHttpHandler server, string name)
    {
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCast(name, configuration.GetSection("AzuraCast"), RootTestKit.Server(server));
        return services.BuildServiceProvider();
    }

    private static void Change(IConfigurationRoot configuration, string value)
    {
        configuration["AzuraCast:LogSensitiveData"] = value;
        configuration.Reload();
    }
}
