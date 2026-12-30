using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.PublicApi.NowPlaying.Live;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The events of the live now-playing feed, the Debug events 2500 to 2505 and the Trace event 3500, and that no record at Debug or above carries a key, a host, a query or a frame.
/// </summary>
public sealed class LoggingLiveEventTests
{
    private const string Disconnect = """{"disconnect":{"code":3001,"reason":"SECRET-SHUTDOWN-REASON"}}""";
    private const string FeedPath = FakeLiveFeedHandler.FeedPath;

    [Fact]
    public async Task TheStreamLogsItsConnectionItsPingAndEveryPublicationAtDebugAsync()
    {
        using LiveFeedHost host = new([LiveFeedFrames.NowPlaying(1, "1")], minimumLevel: LogLevel.Debug);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[1] + LiveFeedFrames.Frames[3] + LiveFeedFrames.Frames[4]);

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 3);

        Assert.Equal(3, updates.Count);
        FakeLogRecord connecting = Assert.Single(LoggingTestKit.WithId(host.Logs, 2500));
        Assert.Equal("LiveConnecting", connecting.Id.Name);
        Assert.Equal(LogLevel.Debug, connecting.Level);
        Assert.Equal("AzuraCast.Api.PublicApi.NowPlaying.Live.AzuraCastNowPlayingWatcher", connecting.Category);
        Assert.Equal($"The now-playing stream {FeedPath} connects to station:station_1", connecting.Message);
        FakeLogRecord connected = Assert.Single(LoggingTestKit.WithId(host.Logs, 2501));
        Assert.Equal("LiveConnected", connected.Id.Name);
        Assert.Equal($"The now-playing stream {FeedPath} is connected with a ping every 00:00:25 and 1 recovered publications", connected.Message);
        Assert.Equal("1", LoggingTestKit.State(connected, "Recovered"));
        IReadOnlyList<FakeLogRecord> publications = LoggingTestKit.WithId(host.Logs, 2502);
        Assert.Equal(["162", "163", "165"], States(publications, "Offset"));
        Assert.All(publications, static record => Assert.Equal("station:station_1", LoggingTestKit.State(record, "Channel")));
        Assert.Equal("The channel station:station_1 published at offset 162", publications[0].Message);
        FakeLogRecord ping = Assert.Single(LoggingTestKit.WithId(host.Logs, 2503));
        Assert.Equal("LivePingReceived", ping.Id.Name);
        Assert.Equal($"The now-playing stream {FeedPath} received a ping", ping.Message);
    }

    [Fact]
    public async Task SeveralChannelsAreJoinedInTheConnectingEventAsync()
    {
        using LiveFeedHost host = new([LiveFeedFrames.NowPlaying(1, "1"), LiveFeedFrames.NowPlaying(2, "station_2")], minimumLevel: LogLevel.Debug);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication);

        _ = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1, "station_2"], TestContext.Current.CancellationToken), 1);

        Assert.Equal("station:station_1, station:station_2", LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(host.Logs, 2500)), "Channels"));
    }

    [Fact]
    public async Task APublicationWithoutAnOffsetIsLoggedAsNoneAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Debug);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication.Replace(""","offset":163""", string.Empty, StringComparison.Ordinal));

        _ = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);

        Assert.Equal("none", LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(host.Logs, 2502)), "Offset"));
    }

    [Fact]
    public async Task APublicationThatRepeatsTheLastOneIsLoggedAsDroppedAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Debug);
        string repeated = LiveFeedFrames.WithOffset(LiveFeedFrames.Publication, 164);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + repeated + LiveFeedFrames.Frames[2]);

        _ = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);

        FakeLogRecord dropped = Assert.Single(LoggingTestKit.WithId(host.Logs, 2504));
        Assert.Equal("LiveDuplicateDropped", dropped.Id.Name);
        Assert.Equal(LogLevel.Debug, dropped.Level);
        Assert.Equal("The channel station:station_1 repeats its last update at offset 164, so it is dropped", dropped.Message);
        Assert.Equal(3, LoggingTestKit.WithId(host.Logs, 2502).Count);
    }

    [Fact]
    public async Task ADisconnectAfterAnUpdateEndsAHealthyRunWithItsCodeAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Debug);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame(Disconnect));
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);
        await host.PassReconnectDelaysAsync(1);

        Assert.Equal(2, (await taken).Count);
        FakeLogRecord ended = Assert.Single(LoggingTestKit.WithId(host.Logs, 2505));
        Assert.Equal("LiveStreamEnded", ended.Id.Name);
        Assert.Equal(LogLevel.Debug, ended.Level);
        Assert.Equal($"The now-playing stream {FeedPath} ended with a disconnect with the code 3001 after a healthy run, failure 1 in a row", ended.Message);
        FakeLogRecord dropped = Assert.Single(LoggingTestKit.WithId(host.Logs, LiveFeedHost.ReconnectEventId));
        Assert.Equal(LogLevel.Warning, dropped.Level);
        Assert.Equal("AzuraCast.Api.PublicApi.NowPlaying.Live.AzuraCastNowPlayingWatcher", dropped.Category);
        Assert.StartsWith($"The now-playing stream {FeedPath} dropped with AzuraCastTransportException, so it reconnects in ", dropped.Message, StringComparison.Ordinal);
        Assert.EndsWith(" as attempt 1 of 10", dropped.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AStreamThatEndsWithoutAnythingEndsAnUnhealthyRunWithAGrowingFailureCountAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Debug);
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 2, JitterSeed = 42 };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        await host.PassReconnectDelaysAsync(2);

        _ = Assert.IsType<AzuraCastTransportException>(await failure);
        IReadOnlyList<FakeLogRecord> ended = LoggingTestKit.WithId(host.Logs, 2505);
        Assert.Equal(["1", "2", "3"], States(ended, "Failures"));
        Assert.All(ended, static record =>
        {
            Assert.Equal("the end of the stream", LoggingTestKit.State(record, "EndType"));
            Assert.Equal("unhealthy", LoggingTestKit.State(record, "Health"));
        });
        Assert.Equal(2, LoggingTestKit.WithId(host.Logs, LiveFeedHost.ReconnectEventId).Count);
    }

    [Fact]
    public async Task AFailureToConnectIsNamedByItsTypeInTheEndEventAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Debug);
        host.Handler.EnqueueStatus(HttpStatusCode.InternalServerError);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);
        await host.PassReconnectDelaysAsync(1);

        _ = await taken;
        FakeLogRecord ended = Assert.Single(LoggingTestKit.WithId(host.Logs, 2505));
        Assert.Equal("AzuraCastServerException", LoggingTestKit.State(ended, "EndType"));
        Assert.Equal("unhealthy", LoggingTestKit.State(ended, "Health"));
        Assert.Equal(2, LoggingTestKit.WithId(host.Logs, 2500).Count);
    }

    [Fact]
    public async Task EveryFrameIsLoggedAsItsLengthWithAMaskedUrlWhileTheSwitchIsOffAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Trace);
        const string Custom = "event: custom\ndata: {}\n\n";
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[3] + Custom + LiveFeedFrames.Frames[2]);

        _ = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);

        IReadOnlyList<FakeLogRecord> frames = LoggingTestKit.WithId(host.Logs, 3500);
        Assert.Equal([Length(Json(LiveFeedFrames.Frames[0])), Length("{}"), Length("{}"), Length(Json(LiveFeedFrames.Frames[2]))], States(frames, "Frame"));
        Assert.All(frames, static record => Assert.Equal($"{FeedPath}?cf_connect=***", LoggingTestKit.State(record, "Url")));
        FakeLogRecord first = frames[0];
        Assert.Equal("LiveFrameReceived", first.Id.Name);
        Assert.Equal("AzuraCast.Api.PublicApi.NowPlaying.Live.AzuraCastLiveStream", first.Category);
        Assert.Equal(LogLevel.Trace, first.Level);
        Assert.Equal($"The now-playing stream {FeedPath}?cf_connect=*** received {LoggingTestKit.State(first, "Frame")}", first.Message);
        AssertNoRawFrame(host);
    }

    [Fact]
    public async Task EveryFrameIsLoggedRawWithTheAbsoluteUrlWhileTheSwitchIsOnAsync()
    {
        using LiveFeedHost host = new([LiveFeedFrames.NowPlaying(1, "1")], logSensitiveData: true, minimumLevel: LogLevel.Trace);
        const string Custom = "event: custom\ndata: {}\n\n";
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[3] + Custom + LiveFeedFrames.Frames[2]);

        _ = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);

        IReadOnlyList<FakeLogRecord> frames = LoggingTestKit.WithId(host.Logs, 3500);
        Assert.Equal(4, frames.Count);
        string address = $"{new Uri(RecordedAzuraCastClient.BaseAddress, FeedPath).AbsoluteUri}?{AzuraCastNowPlayingWatcher.ConnectKey}={LiveFeedFrames.ConnectQuery}";
        Assert.All(frames, record => Assert.Equal(address, LoggingTestKit.State(record, "Url")));
        Assert.Equal(Json(LiveFeedFrames.Frames[0]), LoggingTestKit.State(frames[0], "Frame"));
        Assert.Equal("{}", LoggingTestKit.State(frames[1], "Frame"));
        Assert.Equal("{} with the event type custom", LoggingTestKit.State(frames[2], "Frame"));
        Assert.Equal(Json(LiveFeedFrames.Frames[2]), LoggingTestKit.State(frames[3], "Frame"));
    }

    [Fact]
    public async Task NoRecordAtDebugOrAboveCarriesAKeyAHostAQueryOrAFrameAsync()
    {
        using LiveFeedHost host = new([LiveFeedFrames.NowPlaying(1, "1")], logSensitiveData: true, minimumLevel: LogLevel.Trace);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[1] + LiveFeedFrames.Frames[3] + LiveFeedFrames.Publication + LiveFeedFrames.Frame(Disconnect));
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 3);
        await host.PassReconnectDelaysAsync(1);
        _ = await taken;

        int checkedRecords = LoggingTestKit.AssertRecords(host.Logs, static record => record.Level is >= LogLevel.Debug, AssertNoSensitiveData);

        Assert.True(checkedRecords is >= 10);
        Assert.Single(LoggingTestKit.WithId(host.Logs, 2505));
        Assert.Single(LoggingTestKit.WithId(host.Logs, 2504));
    }

    [Fact]
    public async Task AFinalDisconnectIsLoggedAsEndedWithItsCodeAndNeverAsDroppedOrWithItsReasonAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Debug);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame("""{"disconnect":{"code":3501,"reason":"SECRET-SHUTDOWN-REASON"}}"""));

        AzuraCastLiveDisconnectedException exception = await Assert.ThrowsAsync<AzuraCastLiveDisconnectedException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2));

        Assert.Contains("SECRET-SHUTDOWN-REASON", exception.Message, StringComparison.Ordinal);
        FakeLogRecord ended = Assert.Single(LoggingTestKit.WithId(host.Logs, 2505));
        Assert.Equal($"The now-playing stream {FeedPath} ended with a disconnect with the code 3501 after a healthy run, failure 1 in a row", ended.Message);
        Assert.Empty(LoggingTestKit.WithId(host.Logs, LiveFeedHost.ReconnectEventId));
        int checkedRecords = LoggingTestKit.AssertRecords(host.Logs, static record => record.Level is >= LogLevel.Debug, AssertNoSensitiveData);
        Assert.True(checkedRecords is >= 4);
    }

    [Fact]
    public async Task AtInformationTheFeedLogsNothingAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne(LogLevel.Information);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[3] + LiveFeedFrames.Frames[2]);

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);

        Assert.Equal(2, updates.Count);
        Assert.Empty(LoggingTestKit.OfLibrary(host.Logs));
    }

    private static List<string> States(IReadOnlyList<FakeLogRecord> records, string name)
    {
        List<string> values = [];
        foreach (FakeLogRecord record in records)
        {
            values.Add(LoggingTestKit.State(record, name));
        }

        return values;
    }

    private static string Json(string frame)
        => frame["data: ".Length..].TrimEnd('\n');

    private static void AssertNoRawFrame(LiveFeedHost host)
    {
        foreach (FakeLogRecord record in host.Logs.GetSnapshot())
        {
            AssertNoRawFrame(record.Message);
            foreach (KeyValuePair<string, string?> pair in record.StructuredState ?? [])
            {
                AssertNoRawFrame(pair.Value);
            }
        }
    }

    private static void AssertNoRawFrame(string? text)
    {
        if (text is null)
            return;

        Assert.DoesNotContain("station_1\",\"pub\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("\"connect\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain($"{AzuraCastNowPlayingWatcher.ConnectKey}=%7B", text, StringComparison.Ordinal);
        Assert.DoesNotContain("event type", text, StringComparison.Ordinal);
    }

    private static string Length(string data)
        => string.Create(CultureInfo.InvariantCulture, $"{Encoding.UTF8.GetByteCount(data)} bytes");

    private static void AssertNoSensitiveData(string? text)
    {
        if (text is null)
            return;

        Assert.DoesNotContain(RecordedAzuraCastClient.Key, text, StringComparison.Ordinal);
        Assert.DoesNotContain(RecordedAzuraCastClient.BaseAddress.Host, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(AzuraCastNowPlayingWatcher.ConnectKey, text, StringComparison.Ordinal);
        Assert.DoesNotContain("\"recover\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("SECRET-SHUTDOWN-REASON", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Test Tone", text, StringComparison.Ordinal);
        Assert.DoesNotContain("\"np\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain(RecordedAzuraCastClient.KeyHeader, text, StringComparison.OrdinalIgnoreCase);
    }
}
