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
    public async Task ASwitchThatChangesBetweenCallsAppliesToTheNextCallAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["Main:BaseAddress"] = RootTestKit.Address,
            ["Main:ApiKey"] = RootTestKit.Key,
            ["Main:LogSensitiveData"] = "false"
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCast("main", configuration.GetSection("Main"), RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create("main");

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        configuration["Main:LogSensitiveData"] = "true";
        configuration.Reload();
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        IReadOnlyList<FakeLogRecord> sending = LoggingTestKit.WithId(provider.GetFakeLogCollector(), 3000);
        Assert.Equal(2, sending.Count);
        Assert.Contains("X-API-Key: ***", LoggingTestKit.State(sending[0], "Headers"), StringComparison.Ordinal);
        Assert.Contains($"X-API-Key: {RootTestKit.Key}", LoggingTestKit.State(sending[1], "Headers"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheSwitchOfOneCallWarnsOnceForTheFactoryAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices(LogLevel.Trace);
        services.AddAzuraCastClientFactory(RootTestKit.Server(stubServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();
        FakeLogCollector logs = provider.GetFakeLogCollector();
        AzuraCastSharedClientOptions off = new();
        AzuraCastSharedClientOptions on = new() { LogSensitiveData = true };

        _ = RootTestKit.MakeShared(factory, byResolver: false, off);
        Assert.Empty(LoggingTestKit.WithId(logs, 1007));
        _ = RootTestKit.MakeShared(factory, byResolver: false, on);
        Assert.Single(LoggingTestKit.WithId(logs, 1007));
        _ = RootTestKit.MakeShared(factory, byResolver: true, on);

        FakeLogRecord warning = Assert.Single(LoggingTestKit.WithId(logs, 1007));
        Assert.Equal(SharedWarningText, warning.Message);
    }
}
