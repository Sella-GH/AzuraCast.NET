using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The options of the clients of a connection or a resolver: the ranges of <see cref="AzuraCastSharedClientOptions"/>, the host-wide registration, the options of one <c language="text">Create</c> call, and how they reach the body timeout, the transfer timeout and the raw Trace data.
/// </summary>
public sealed class RootSharedOptionsTests
{
    [Fact]
    public void TheDefaultsAreTheTimesOfTheClientsWithoutOptions()
    {
        AzuraCastSharedClientOptions options = new();

        Assert.Equal(TimeSpan.FromSeconds(30), options.BodyTimeout);
        Assert.Equal(TimeSpan.FromMinutes(30), options.TransferTimeout);
        Assert.Equal(10 * 1024 * 1024, options.UploadChunkSize);
        Assert.False(options.LogSensitiveData);
    }

    [Theory]
    [InlineData((64 * 1024) - 1)]
    [InlineData((100 * 1024 * 1024) + 1)]
    public void AChunkSizeOutsideItsRangeIsRefusedWhenItIsAssigned(int size)
    {
        AzuraCastSharedClientOptions options = new();

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => options.UploadChunkSize = size);

        Assert.Equal(nameof(AzuraCastSharedClientOptions.UploadChunkSize), exception.ParamName);
        Assert.Equal(10 * 1024 * 1024, options.UploadChunkSize);
    }

    [Fact]
    public async Task TheChunkSizeOfTheHostAppliesWhereOneCallSetsNoneAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        await using ServiceProvider provider = CreateProvider(static options => options.UploadChunkSize = 64 * 1024, mockServer);
        AzuraCastSharedClientOptions options = new() { BodyTimeout = TimeSpan.FromSeconds(20) };
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver: false, options);

        options.UploadChunkSize = 100 * 1024 * 1024;
        await using MemoryStream file = new(new byte[150 * 1024]);
        await client.Station(1).Media.UploadAsync(file, "a.mp3", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(3, mockServer.Seen.Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheTransferTimeoutOfOneCallEndsAnUploadAsync(bool byResolver)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        await using ServiceProvider provider = CreateProvider(configure: null, stubServer);
        AzuraCastSharedClientOptions options = new() { TransferTimeout = TimeSpan.FromSeconds(1) };
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, options);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await RootTestKit.UploadAsync(client, TestContext.Current.CancellationToken));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Fact]
    public async Task ATransferTimeoutLongerThanThePipelineDefaultIsNotCutAtThirtyMinutesAsync()
    {
        FakeHttpTimerClock mockClock = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        await using ServiceProvider provider = CreateClockedProvider(static options => options.TransferTimeout = TimeSpan.FromHours(2), stubServer, mockClock);
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver: false, options: null);

        Task<Exception?> failure = Record.ExceptionAsync(async () => await RootTestKit.UploadAsync(client, TestContext.Current.CancellationToken)).AsTask();
        await mockClock.WaitForTimerAsync(TimeSpan.FromHours(2));
        await HttpTestHost.AssertRunsOutAsync(failure, mockClock, TimeSpan.FromHours(2));

        Assert.IsType<AzuraCastTransportException>(await failure);
    }

    [Fact]
    public async Task NullOptionsAreRefusedByBothOverloadsAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        await using ServiceProvider provider = CreateProvider(configure: null, stubServer);
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();
        AzuraCastConnection connection = HttpTestHost.CreateConnection();
        AzuraCastFixedConnectionResolver resolver = new(connection);

        Assert.Throws<ArgumentNullException>(() => factory.Create(connection, NullArgument.Of<AzuraCastSharedClientOptions>()));
        Assert.Throws<ArgumentNullException>(() => factory.Create(resolver, NullArgument.Of<AzuraCastSharedClientOptions>()));
        Assert.Throws<ArgumentNullException>(() => factory.Create(NullArgument.Of<AzuraCastConnection>(), new AzuraCastSharedClientOptions()));
        Assert.Throws<ArgumentNullException>(() => factory.Create(NullArgument.Of<IAzuraCastConnectionResolver>(), new AzuraCastSharedClientOptions()));
    }

    [Fact]
    public void AFactoryOfTheConsumerIsRefusedAndANullDelegateIsRefused()
    {
        ServiceCollection foreign = [];
        foreign.AddSingleton<IAzuraCastClientFactory>(new FakeRootUnsupportedFactory());
        ServiceCollection own = [];

        Assert.Throws<InvalidOperationException>(() => foreign.AddAzuraCastClientFactory(static options => options.LogSensitiveData = true));
        Assert.Throws<ArgumentNullException>(() => own.AddAzuraCastClientFactory(NullArgument.Of<Action<AzuraCastSharedClientOptions>>()));
        Assert.Throws<ArgumentNullException>(static () => NullArgument.Of<IServiceCollection>().AddAzuraCastClientFactory(static _ => { }));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheHostBodyTimeoutStillAppliesWhenTheOptionsOfOneCallSetOnlyTheTransferTimeoutAsync(bool byResolver)
    {
        FakeHttpTimerClock mockClock = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        await using ServiceProvider provider = CreateClockedProvider(static options => options.BodyTimeout = TimeSpan.FromSeconds(5), stubServer, mockClock);
        AzuraCastSharedClientOptions options = new() { TransferTimeout = TimeSpan.FromMinutes(10) };
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver, options);

        await RootTestKit.AssertStalledBodyRunsOutAsync(client, mockClock, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task ASwitchOfOneCallThatIsSetToFalseWinsOverTheSwitchOfTheHostAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        await using ServiceProvider provider = CreateProvider(static options => options.LogSensitiveData = true, stubServer, level: LogLevel.Trace);
        AzuraCastSharedClientOptions options = new() { LogSensitiveData = false };
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver: false, options);

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        FakeLogRecord sending = Assert.Single(LoggingTraceRecords(provider));
        Assert.Contains($"{RecordedAzuraCastClient.KeyHeader}: ***", LoggingTestKit.State(sending, "Headers"), StringComparison.Ordinal);
        Assert.Empty(LoggingTestKit.WithId(provider.GetFakeLogCollector(), 1007));
    }

    [Fact]
    public async Task TheOptionsOfOneCallThatSetOnlyATimeoutLeaveTheSwitchOfTheHostAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        await using ServiceProvider provider = CreateProvider(static options => options.LogSensitiveData = true, stubServer, level: LogLevel.Trace);
        AzuraCastSharedClientOptions options = new() { BodyTimeout = TimeSpan.FromSeconds(20) };
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver: false, options);

        await RootTestKit.SendDirectoriesAsync(client, 1, TestContext.Current.CancellationToken);

        FakeLogRecord sending = Assert.Single(LoggingTraceRecords(provider));
        Assert.Contains($"{RecordedAzuraCastClient.KeyHeader}: {RootTestKit.Key}", LoggingTestKit.State(sending, "Headers"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AChangeOfTheOptionsAfterCreateDoesNotReachTheClientAsync()
    {
        FakeHttpTimerClock mockClock = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        await using ServiceProvider provider = CreateClockedProvider(configure: null, stubServer, mockClock);
        AzuraCastSharedClientOptions options = new() { BodyTimeout = TimeSpan.FromSeconds(5) };
        IAzuraCastClient client = RootTestKit.MakeShared(provider.GetRequiredService<IAzuraCastClientFactory>(), byResolver: true, options);

        options.BodyTimeout = TimeSpan.FromMinutes(10);
        await RootTestKit.AssertStalledBodyRunsOutAsync(client, mockClock, TimeSpan.FromSeconds(5));
    }

    private static ServiceProvider CreateProvider(Action<AzuraCastSharedClientOptions>? configure, FakeHttpHandler server, LogLevel level = LogLevel.Information)
        => Build(configure, server, clock: null, level);

    private static ServiceProvider CreateClockedProvider(Action<AzuraCastSharedClientOptions>? configure, FakeHttpHandler server, TimeProvider clock)
        => Build(configure, server, clock, LogLevel.Information);

    private static ServiceProvider Build(Action<AzuraCastSharedClientOptions>? configure, FakeHttpHandler server, TimeProvider? clock, LogLevel level)
    {
        ServiceCollection services = RootTestKit.CreateServices(level);
        if (configure is null)
        {
            services.AddAzuraCastClientFactory(RootTestKit.Server(server));
        }
        else
        {
            services.AddAzuraCastClientFactory(configure, RootTestKit.Server(server));
        }

        if (clock is not null)
            services.AddSingleton(clock);

        return services.BuildServiceProvider();
    }

    private static IReadOnlyList<FakeLogRecord> LoggingTraceRecords(ServiceProvider provider)
        => LoggingTestKit.WithId(provider.GetFakeLogCollector(), 3000);
}
