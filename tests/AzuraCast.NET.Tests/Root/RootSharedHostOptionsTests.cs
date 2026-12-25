using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The host-wide options of the shared clients: the one registration by a delegate or a section, the binding of the section, and how a reload or a refused value reaches the clients that exist already.
/// </summary>
public sealed class RootSharedHostOptionsTests
{
    private const string Section = "Shared";

    public static TheoryData<bool, bool> TwoRegistrations { get; } = new()
    {
        { false, false },
        { false, true },
        { true, false },
        { true, true }
    };

    public static TheoryData<bool, bool> ClientsAndOptions { get; } = new()
    {
        { false, false },
        { false, true },
        { true, false },
        { true, true }
    };

    [Fact]
    public async Task TheSectionBindsEveryOptionOfTheSharedClientsAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration(body: "00:00:10", transfer: "00:20:00", logSensitiveData: "true");
        await using ServiceProvider provider = Start(configuration, stubServer);

        AzuraCastSharedClientOptions options = provider.GetRequiredService<IOptionsMonitor<AzuraCastSharedClientOptions>>().CurrentValue;

        Assert.Equal(TimeSpan.FromSeconds(10), options.BodyTimeout);
        Assert.Equal(TimeSpan.FromMinutes(20), options.TransferTimeout);
        Assert.Equal(131072, options.UploadChunkSize);
        Assert.True(options.LogSensitiveData);
    }

    [Theory]
    [MemberData(nameof(RootSharedOptionsTests.BadTimes), MemberType = typeof(RootSharedOptionsTests))]
    public async Task ABadTimeoutInTheSectionFailsAtStartAndNamesTheOptionAndThePathAsync(string option, string value)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration();
        configuration[$"{Section}:{option}"] = value;
        await using ServiceProvider provider = Start(configuration, stubServer);

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Contains($"The option {option} of the shared clients at '{Section}:{option}' is invalid", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("BodyTimeout", "not a time")]
    [InlineData("LogSensitiveData", "maybe")]
    public async Task AValueThatTheBinderCannotConvertFailsAtStartAndNamesTheOptionAndThePathAsync(string option, string value)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration();
        configuration[$"{Section}:{option}"] = value;
        await using ServiceProvider provider = Start(configuration, stubServer);

        OptionsValidationException exception = await Assert.ThrowsAsync<OptionsValidationException>(async () => await RootTestKit.ValidateOnStartAsync(provider));

        Assert.Equal($"The option {option} of the shared clients at '{Section}:{option}' is invalid: the value cannot be converted to the type of the option.", exception.Message);
    }

    [Fact]
    public void ANullSectionAndANullServiceCollectionAreRefusedAndAForeignFactoryIsRefused()
    {
        ServiceCollection foreign = [];
        foreign.AddSingleton<IAzuraCastClientFactory>(new FakeRootUnsupportedFactory());
        ServiceCollection own = [];
        IConfigurationRoot configuration = CreateConfiguration();
        IConfigurationSection section = configuration.GetSection(Section);

        Assert.Throws<ArgumentNullException>(() => own.AddAzuraCastClientFactory(NullArgument.Of<IConfigurationSection>()));
        Assert.Throws<ArgumentNullException>(() => NullArgument.Of<IServiceCollection>().AddAzuraCastClientFactory(section));
        Assert.Throws<InvalidOperationException>(() => foreign.AddAzuraCastClientFactory(section));
    }

    [Theory]
    [MemberData(nameof(TwoRegistrations))]
    public async Task ASecondRegistrationOfTheOptionsIsRefusedAndTheFirstStaysInForceAsync(bool firstBySection, bool secondBySection)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["First:BodyTimeout"] = "00:00:05",
            ["Second:BodyTimeout"] = "00:00:07"
        };
        IConfigurationRoot configuration = RootTestKit.CreateConfiguration(values);
        ServiceCollection services = RootTestKit.CreateServices();
        AddOptions(services, configuration, firstBySection, "First", 5, RootTestKit.Server(stubServer));
        int registered = services.Count;

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => AddOptions(services, configuration, secondBySection, "Second", 7, httpClients: null));

        Assert.Contains("are set already", exception.Message, StringComparison.Ordinal);
        Assert.Equal(registered, services.Count);
        await using ServiceProvider provider = services.BuildServiceProvider();
        Assert.Equal(TimeSpan.FromSeconds(5), provider.GetRequiredService<IOptionsMonitor<AzuraCastSharedClientOptions>>().CurrentValue.BodyTimeout);
    }

    [Fact]
    public async Task TheRegistrationsWithoutOptionsStayAllowedBesideTheRegistrationOfTheOptionsAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory();
        services.AddAzuraCastClientFactory(static options => options.BodyTimeout = TimeSpan.FromSeconds(5), RootTestKit.Server(stubServer));

        services.AddAzuraCastClientFactory();
        await using ServiceProvider provider = services.BuildServiceProvider();

        Assert.Equal(TimeSpan.FromSeconds(5), provider.GetRequiredService<IOptionsMonitor<AzuraCastSharedClientOptions>>().CurrentValue.BodyTimeout);
    }

    [Theory]
    [MemberData(nameof(ClientsAndOptions))]
    public async Task AReloadedChunkSizeReachesTheNextUploadOfAClientThatExistsAlreadyAsync(bool byResolver, bool withOptions)
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, mockServer);
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, OnlyTheBodyTimeout(withOptions));
        await using MemoryStream file = new(new byte[100 * 1024]);
        await client.Station(1).Media.UploadAsync(file, "a.mp3", cancellationToken: TestContext.Current.CancellationToken);
        Assert.Single(mockServer.Seen);

        Change(configuration, "UploadChunkSize", "65536");
        file.Position = 0;
        await client.Station(1).Media.UploadAsync(file, "a.mp3", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(3, mockServer.Seen.Count);
    }

    [Theory]
    [MemberData(nameof(ClientsAndOptions))]
    public async Task AReloadedBodyTimeoutReachesAClientThatExistsAlreadyAsync(bool byResolver, bool withOptions)
    {
        FakeHttpTimerClock mockClock = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        IConfigurationRoot configuration = CreateConfiguration(body: "00:10:00");
        await using ServiceProvider provider = StartClocked(configuration, stubServer, mockClock);
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, OnlyTheTransferTimeout(withOptions));

        Change(configuration, "BodyTimeout", "00:00:05");
        await RootTestKit.AssertStalledBodyRunsOutAsync(client, mockClock, TimeSpan.FromSeconds(5));
    }

    [Theory]
    [MemberData(nameof(ClientsAndOptions))]
    public async Task AReloadedTransferTimeoutReachesTheDownloadOfAClientThatExistsAlreadyAsync(bool byResolver, bool withOptions)
    {
        int mode = RootTestKit.Fast;
        using FakeHttpHandler stubServer = RootTestKit.CreateSwitchServer(() => Volatile.Read(ref mode));
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, stubServer);
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, OnlyTheBodyTimeout(withOptions));
        await using (AzuraCastDownload first = await RootTestKit.SendDownloadAsync(client, TestContext.Current.CancellationToken))
        {
            Assert.NotNull(first.Stream);
        }

        Volatile.Write(ref mode, RootTestKit.Hang);
        Change(configuration, "TransferTimeout", "00:00:01");
        using CancellationTokenSource guard = RootTestKit.CreateGuard();

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.SendDownloadAsync(client, guard.Token));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Theory]
    [MemberData(nameof(ClientsAndOptions))]
    public async Task AReloadedTransferTimeoutReachesTheUploadOfAClientThatExistsAlreadyAsync(bool byResolver, bool withOptions)
    {
        int mode = RootTestKit.Fast;
        using FakeHttpHandler stubServer = RootTestKit.CreateSwitchServer(() => Volatile.Read(ref mode));
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, stubServer);
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, OnlyTheBodyTimeout(withOptions));
        await using (AzuraCastDownload first = await RootTestKit.SendDownloadAsync(client, TestContext.Current.CancellationToken))
        {
            Assert.NotNull(first.Stream);
        }

        Volatile.Write(ref mode, RootTestKit.Hang);
        Change(configuration, "TransferTimeout", "00:00:01");
        using CancellationTokenSource guard = RootTestKit.CreateGuard();

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.UploadAsync(client, guard.Token));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Theory]
    [MemberData(nameof(ClientsAndOptions))]
    public async Task AReloadThatTurnsTheSwitchOnMakesTheNextTraceRecordCarryTheKeyAndWarnsOnceAsync(bool byResolver, bool withOptions)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, stubServer, level: LogLevel.Trace);
        FakeLogCollector logs = provider.GetFakeLogCollector();
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, OnlyTheTransferTimeout(withOptions));
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Assert.Empty(LoggingTestKit.WithId(logs, 1007));

        Change(configuration, "LogSensitiveData", "true");
        Assert.Empty(LoggingTestKit.WithId(logs, 1007));
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Assert.Single(LoggingTestKit.WithId(logs, 1007));

        Change(configuration, "LogSensitiveData", "false");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Change(configuration, "LogSensitiveData", "true");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        Assert.Single(LoggingTestKit.WithId(logs, 1007));
        IReadOnlyList<FakeLogRecord> sending = LoggingTestKit.WithId(logs, 3000);
        Assert.Equal(4, sending.Count);
        Assert.Contains($"{RecordedAzuraCastClient.KeyHeader}: ***", LoggingTestKit.State(sending[0], "Headers"), StringComparison.Ordinal);
        Assert.Contains($"{RecordedAzuraCastClient.KeyHeader}: {RootTestKit.Key}", LoggingTestKit.State(sending[1], "Headers"), StringComparison.Ordinal);
        Assert.Contains($"{RecordedAzuraCastClient.KeyHeader}: ***", LoggingTestKit.State(sending[2], "Headers"), StringComparison.Ordinal);
        Assert.Contains($"{RecordedAzuraCastClient.KeyHeader}: {RootTestKit.Key}", LoggingTestKit.State(sending[3], "Headers"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AReloadDoesNotReachTheSwitchThatTheOptionsOfOneCallSetAsync(bool byResolver)
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, stubServer, level: LogLevel.Trace);
        AzuraCastSharedClientOptions options = new() { LogSensitiveData = false };
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, options);

        Change(configuration, "LogSensitiveData", "true");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        FakeLogRecord sending = Assert.Single(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 3000));
        Assert.Contains($"{RecordedAzuraCastClient.KeyHeader}: ***", LoggingTestKit.State(sending, "Headers"), StringComparison.Ordinal);
        Assert.Empty(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1007));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AReloadToAnInvalidValueFailsTheNextCallAndAReloadToAValidValueMendsItAsync(bool byResolver)
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, mockServer);
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, options: null);
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        Change(configuration, "BodyTimeout", "00:00:00");
        AzuraCastConnectionException exception = await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));

        OptionsValidationException failure = Assert.IsType<OptionsValidationException>(exception.InnerException);
        Assert.Contains($"'{Section}:BodyTimeout'", failure.Message, StringComparison.Ordinal);
        Assert.Single(mockServer.Seen);
        Change(configuration, "BodyTimeout", "00:00:20");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);
        Assert.Equal(2, mockServer.Seen.Count);
    }

    [Fact]
    public async Task AnInvalidReloadStaysInsideTheReloadAndTheNextValidReloadStillReachesTheListenersAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, stubServer);
        IOptionsMonitor<AzuraCastSharedClientOptions> monitor = provider.GetRequiredService<IOptionsMonitor<AzuraCastSharedClientOptions>>();
        List<TimeSpan> changes = [];
        using IDisposable? listener = monitor.OnChange(options => changes.Add(options.BodyTimeout));

        configuration[$"{Section}:BodyTimeout"] = "00:00:00";
        Exception? failure = Record.Exception(configuration.Reload);
        Change(configuration, "BodyTimeout", "00:00:20");

        Assert.Null(failure);
        Assert.Equal([TimeSpan.FromSeconds(20)], changes);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AClientWhoseOptionsSetEveryPropertyKeepsWorkingWhileTheOptionsOfTheHostAreInvalidAsync(bool byResolver)
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        IConfigurationRoot configuration = CreateConfiguration();
        await using ServiceProvider provider = Start(configuration, mockServer);
        AzuraCastSharedClientOptions options = CreateCompleteOptions();
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, options);

        Change(configuration, "BodyTimeout", "00:00:00");
        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        Assert.Single(mockServer.Seen);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ADelegateWhoseSetterRefusesAValueLetsTheFactoryMakeAClientAndFailsItsCallAsync(bool byResolver)
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory(static options => options.BodyTimeout = TimeSpan.Zero, RootTestKit.Server(mockServer));
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();

        IAzuraCastClient client = RootTestKit.MakeShared(factory, byResolver, options: null);

        AzuraCastConnectionException exception = await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken));
        ArgumentOutOfRangeException inner = Assert.IsType<ArgumentOutOfRangeException>(exception.InnerException);
        Assert.Equal(nameof(AzuraCastSharedClientOptions.BodyTimeout), inner.ParamName);
        Assert.Empty(mockServer.Seen);
        AzuraCastSharedClientOptions options = CreateCompleteOptions();
        IAzuraCastClient complete = RootTestKit.MakeShared(factory, byResolver, options);
        await RootTestKit.SendDirectoriesAsync(complete, 1, TestContext.Current.CancellationToken);
        Assert.Single(mockServer.Seen);
    }

    private static void AddOptions(ServiceCollection services, IConfigurationRoot configuration, bool bySection, string section, int seconds, Action<IHttpClientBuilder>? httpClients)
    {
        if (bySection)
        {
            services.AddAzuraCastClientFactory(configuration.GetSection(section), httpClients);
        }
        else
        {
            services.AddAzuraCastClientFactory(options => options.BodyTimeout = TimeSpan.FromSeconds(seconds), httpClients);
        }
    }

    private static AzuraCastSharedClientOptions CreateCompleteOptions()
    {
        return new AzuraCastSharedClientOptions()
        {
            BodyTimeout = TimeSpan.FromSeconds(30),
            TransferTimeout = TimeSpan.FromMinutes(30),
            UploadChunkSize = 10 * 1024 * 1024,
            LogSensitiveData = false
        };
    }

    private static AzuraCastSharedClientOptions? OnlyTheTransferTimeout(bool withOptions)
        => (withOptions) ? new AzuraCastSharedClientOptions() { TransferTimeout = TimeSpan.FromMinutes(10) } : null;

    private static AzuraCastSharedClientOptions? OnlyTheBodyTimeout(bool withOptions)
        => (withOptions) ? new AzuraCastSharedClientOptions() { BodyTimeout = TimeSpan.FromMinutes(10) } : null;

    private static IConfigurationRoot CreateConfiguration(string body = "00:00:30", string transfer = "00:30:00", string logSensitiveData = "false", string chunk = "131072")
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            [$"{Section}:BodyTimeout"] = body,
            [$"{Section}:TransferTimeout"] = transfer,
            [$"{Section}:UploadChunkSize"] = chunk,
            [$"{Section}:LogSensitiveData"] = logSensitiveData
        };

        return RootTestKit.CreateConfiguration(values);
    }

    private static ServiceProvider Start(IConfigurationRoot configuration, FakeHttpHandler server, LogLevel level = LogLevel.Information)
        => Build(configuration, server, clock: null, level);

    private static ServiceProvider StartClocked(IConfigurationRoot configuration, FakeHttpHandler server, TimeProvider clock)
        => Build(configuration, server, clock, LogLevel.Information);

    private static ServiceProvider Build(IConfigurationRoot configuration, FakeHttpHandler server, TimeProvider? clock, LogLevel level)
    {
        ServiceCollection services = RootTestKit.CreateServices(level);
        services.AddAzuraCastClientFactory(configuration.GetSection(Section), RootTestKit.Server(server));
        if (clock is not null)
            services.AddSingleton(clock);

        return services.BuildServiceProvider();
    }

    private static void Change(IConfigurationRoot configuration, string option, string value)
    {
        configuration[$"{Section}:{option}"] = value;
        configuration.Reload();
    }
}
