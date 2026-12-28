using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A client of the public factory on a fake clock, whose server is a <see cref="FakeLiveFeedHandler"/>, for the tests of the live now-playing stream.
/// </summary>
internal sealed partial class LiveFeedHost : IDisposable
{
    /// <summary>
    /// The ID of the log event that announces a reconnect of the watch.
    /// </summary>
    public const int ReconnectEventId = 1005;

    private readonly ServiceProvider _provider;

    public LiveFeedHost(IEnumerable<RecordedFixture> fixtures, bool logSensitiveData = false, LogLevel minimumLevel = LogLevel.Trace)
    {
        ArgumentNullException.ThrowIfNull(fixtures);

        Clock = new FakeHttpTimerClock();
        Handler = new FakeLiveFeedHandler(fixtures);
        ServiceCollection services = RootTestKit.CreateServices(minimumLevel);
        services.AddSingleton<TimeProvider>(Clock);
        if (logSensitiveData)
        {
            services.AddAzuraCast
            (
                "live",
                static options =>
                {
                    options.BaseAddress = RecordedAzuraCastClient.BaseAddress;
                    options.ApiKey = RecordedAzuraCastClient.Key;
                    options.LogSensitiveData = true;
                },
                RootTestKit.Server(Handler)
            );
        }
        else
        {
            services.AddAzuraCastClientFactory(RootTestKit.Server(Handler));
        }

        _provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = _provider.GetRequiredService<IAzuraCastClientFactory>();
        Client = (logSensitiveData)
            ? factory.Create("live")
            : factory.Create(new AzuraCastConnection(RecordedAzuraCastClient.BaseAddress, RecordedAzuraCastClient.Key));

        Logs = _provider.GetFakeLogCollector();
    }

    public FakeHttpTimerClock Clock { get; }
    public FakeLiveFeedHandler Handler { get; }
    public IAzuraCastClient Client { get; }
    public FakeLogCollector Logs { get; }

    public IAzuraCastPublicNowPlayingApi NowPlaying
        => Client.PublicApi.NowPlaying;

    /// <summary>
    /// Creates a host that serves the first station's now-playing call and the recorded feed's frames to the connections that the test scripts.
    /// </summary>
    public static LiveFeedHost ForStationOne(LogLevel minimumLevel = LogLevel.Trace)
        => new([LiveFeedFrames.NowPlaying(1, "1")], minimumLevel: minimumLevel);

    /// <summary>
    /// Takes updates until there are as many as asked for, then stops the enumeration.
    /// </summary>
    public static async Task<List<AzuraCastNowPlayingUpdate>> TakeAsync(IAsyncEnumerable<AzuraCastNowPlayingUpdate> updates, int count)
    {
        ArgumentNullException.ThrowIfNull(updates);

        List<AzuraCastNowPlayingUpdate> taken = [];
        await foreach (AzuraCastNowPlayingUpdate update in updates.WithCancellation(TestContext.Current.CancellationToken))
        {
            taken.Add(update);
            if (taken.Count == count)
                break;
        }

        return taken;
    }

    /// <summary>
    /// Gets the delays that the log of the library announced before each reconnect, parsed from the text of the log.
    /// </summary>
    public IReadOnlyList<TimeSpan> GetReconnectDelays()
    {
        List<TimeSpan> delays = [];
        foreach (FakeLogRecord record in Logs.GetSnapshot().Where(static record => record.Id.Id is ReconnectEventId))
        {
            delays.Add(TimeSpan.ParseExact(DelayPattern.Match(record.Message).Groups["delay"].Value, "c", CultureInfo.InvariantCulture));
        }

        return delays;
    }

    /// <summary>
    /// Waits until the watch waits to reconnect.
    /// </summary>
    /// <returns>The time until the reconnect.</returns>
    public async Task<TimeSpan> WaitForReconnectDelayAsync()
        => await Clock.WaitForDelayAsync(GetReconnectDelays);

    /// <summary>
    /// Lets the delays before the next reconnects pass, each once the watch has started to wait.
    /// </summary>
    /// <param name="count">The number of reconnects.</param>
    public async Task PassReconnectDelaysAsync(int count)
    {
        for (int passed = 0; passed < count; passed++)
        {
            Clock.Advance(await WaitForReconnectDelayAsync());
        }
    }

    [GeneratedRegex(@"reconnects in (?<delay>\d\d:\d\d:\d\d(?:\.\d+)?)", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DelayPattern { get; }

    public void Dispose()
    {
        _provider.Dispose();
        Handler.Dispose();
    }
}
