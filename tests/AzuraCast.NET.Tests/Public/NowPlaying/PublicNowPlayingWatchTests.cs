using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Public.NowPlaying;
using AzuraCast.Api.Public.NowPlaying.Live;
using AzuraCast.NET.Testing;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Public.NowPlaying;

/// <summary>
/// <see cref="IAzuraCastPublicNowPlayingApi.WatchAsync(System.Collections.Generic.IReadOnlyCollection{AzuraCastStationRef}, System.Threading.CancellationToken)"/> on the recorded feed and on feeds that the test writes: what it asks for, what it passes on and when it ends.
/// </summary>
public sealed class PublicNowPlayingWatchTests
{
    private const int Seed = 42;
    private const string Disconnect = """{"disconnect":{"code":3001,"reason":"shutdown"}}""";

    private static string DisconnectWith(int code)
        => string.Create(CultureInfo.InvariantCulture, $$$"""{"disconnect":{"code":{{{code}}},"reason":"shutdown"}}""");

    [Fact]
    public async Task TheRecordedFeedGivesTheCurrentStateAndEveryPublicationAsync()
    {
        using RecordedAzuraCastClient recorded = new([FixtureFiles.Read("nowplaying-1"), LiveFeedFrames.Feed], new FakeTimeProvider(DateTimeOffset.UnixEpoch));

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(recorded.Client.Public.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 4);

        Assert.All(updates, static update => Assert.Equal(1, update.Station.Id));
        Assert.Equal([14, 29, 40, 55], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1798030310), updates[0].ServerTime);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1798030351), updates[3].ServerTime);
        Assert.All(updates, static update => Assert.Empty(update.Triggers));
        Assert.All(updates, static update => Assert.Equal("station_1", update.NowPlaying.Station.Shortcode));
        Assert.Equal("Quiet Wave - Long Play - Calm Tone", updates[0].NowPlaying.NowPlaying?.Song.Text);
    }

    [Fact]
    public async Task TheRequestIsAnAnonymousGetOfTheFeedWithTheConnectRequestInTheQueryAsync()
    {
        using RecordedAzuraCastClient recorded = new([FixtureFiles.Read("nowplaying-1"), LiveFeedFrames.Feed], new FakeTimeProvider(DateTimeOffset.UnixEpoch));

        _ = await LiveFeedHost.TakeAsync(recorded.Client.Public.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);

        IReadOnlyList<RecordedRequest> sent = recorded.Handler.ReceivedRequests();
        Assert.Equal("/api/nowplaying/1", sent[0].Uri?.PathAndQuery);
        Assert.Equal("GET", sent[1].Method.Method);
        Assert.Equal($"{FakeLiveFeedHandler.FeedPath}?{AzuraCastNowPlayingWatcher.ConnectKey}={LiveFeedFrames.ConnectQuery}", sent[1].Uri?.PathAndQuery);
        Assert.Equal(MediaTypeNames.Text.EventStream, Assert.Single(sent[1].Headers["Accept"]));
        Assert.All(sent, static request => Assert.False(CallAssert.SentKey(request)));
    }

    [Fact]
    public async Task TheRequestAsksForHttp2AndAcceptsHttp1Async()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0]);

        _ = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);

        LiveFeedRequest request = Assert.Single(host.Handler.Requests);
        Assert.Equal(new Version(2, 0), request.Version);
        Assert.Equal(HttpVersionPolicy.RequestVersionOrLower, request.VersionPolicy);
        Assert.Equal(MediaTypeNames.Text.EventStream, request.Accept);
        Assert.False(request.SentKey);
    }

    [Fact]
    public async Task SeveralStationsShareOneConnectionAndOneEnumerationAsync()
    {
        using LiveFeedHost host = new([LiveFeedFrames.NowPlaying(1, "1"), LiveFeedFrames.NowPlaying(2, "station_2")]);
        string unknown = LiveFeedFrames.Publication.Replace("station:station_1", "station:other", StringComparison.Ordinal);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + unknown + LiveFeedFrames.ForStation(LiveFeedFrames.WithOffset(LiveFeedFrames.Frames[2], 5), 2));

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1, "station_2"], TestContext.Current.CancellationToken), 2);

        Assert.Equal(["station_1", "station_2"], [.. updates.ConvertAll(static update => update.NowPlaying.Station.Shortcode)]);
        Assert.Equal(1, updates[0].Station.Id);
        Assert.Equal("station_2", updates[1].Station.ShortName);
        LiveFeedRequest request = Assert.Single(host.Handler.Requests);
        Assert.Equal("""{"subs":{"station:station_1":{"recover":true},"station:station_2":{"recover":true}}}""", Uri.UnescapeDataString(request.Uri.Query[$"?{AzuraCastNowPlayingWatcher.ConnectKey}=".Length..]));
    }

    [Fact]
    public async Task TheTriggersOfAPublicationReachTheUpdateAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.WithTriggers(LiveFeedFrames.Publication, """["song_changed","listener_gained"]"""));

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);

        Assert.Equal(["song_changed", "listener_gained"], Assert.Single(updates).Triggers);
    }

    [Fact]
    public async Task APublicationThatRepeatsTheLastOneIsNotPassedOnAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        string repeated = LiveFeedFrames.WithOffset(LiveFeedFrames.Publication, 145);
        string withTriggers = LiveFeedFrames.WithOffset(LiveFeedFrames.WithTriggers(LiveFeedFrames.Publication, """["song_changed"]"""), 146);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + repeated + withTriggers + LiveFeedFrames.Frames[3] + LiveFeedFrames.Frames[2]);

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 3);

        Assert.Equal([29, 29, 40], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal([0, 1, 0], [.. updates.ConvertAll(static update => update.Triggers.Count)]);
    }

    [Fact]
    public async Task CancellingWhileTheFeedIsSilentThrowsOperationCanceledExceptionAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        await using FakeLiveFeedStream stubStream = new();
        stubStream.Send(LiveFeedFrames.Publication);
        host.Handler.Enqueue(stubStream);
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], stop.Token).GetAsyncEnumerator(stop.Token);
        Assert.True(await updates.MoveNextAsync());

        Task<bool> next = updates.MoveNextAsync().AsTask();
        await stop.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await next);
    }

    [Fact]
    public async Task CancellingBeforeTheFirstUpdateThrowsOperationCanceledExceptionAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        using CancellationTokenSource stop = new();
        await stop.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], stop.Token), 1));

        Assert.Empty(host.Handler.Requests);
    }

    [Fact]
    public async Task AStationThatDoesNotExistFailsBeforeTheFeedIsOpenedAsync()
    {
        using LiveFeedHost host = new([FixtureFiles.Read("nowplaying-not-found")]);

        _ = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([99999], TestContext.Current.CancellationToken), 1));

        Assert.Empty(host.Handler.Requests);
    }

    [Fact]
    public async Task AFeedThatAnswersWithAnErrorEndsTheWatchWithoutAReconnectAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueStatus(HttpStatusCode.Forbidden);

        _ = await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));

        _ = Assert.Single(host.Handler.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "ServerException")]
    [InlineData(HttpStatusCode.TooManyRequests, "RateLimitException")]
    public async Task AFeedThatAnswersWithAServerErrorOrARateLimitIsReconnectedAsync(HttpStatusCode status, string exceptionName)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueStatus(status);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);
        await host.PassReconnectDelaysAsync(1);

        AzuraCastNowPlayingUpdate update = Assert.Single(await taken);
        Assert.Equal(40, update.NowPlaying.NowPlaying?.Elapsed);
        Assert.Equal(2, host.Handler.Requests.Count);
        FakeLogRecord record = Assert.Single(host.Logs.GetSnapshot(), static record => record.Id.Id is LiveFeedHost.ReconnectEventId);
        Assert.Contains(exceptionName, record.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task AnErrorWithARetryAfterDelaysTheNextConnectByThatWaitAndNotBeforeAsync(HttpStatusCode status)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        EnqueueFailure(host, status, TimeSpan.FromSeconds(20));

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);
        _ = await host.WaitForReconnectDelayAsync();
        host.Clock.Advance(TimeSpan.FromSeconds(19));
        await HttpTestHost.AssertStillRunsAsync(taken);

        _ = Assert.Single(host.Handler.Requests);
        host.Clock.Advance(TimeSpan.FromSeconds(1));
        _ = Assert.Single(await taken);
        Assert.Equal(2, host.Handler.Requests.Count);
        Assert.Equal(TimeSpan.FromSeconds(20), Assert.Single(host.GetReconnectDelays()));
    }

    [Fact]
    public async Task ARateLimitWithoutARetryAfterKeepsTheBackoffAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        EnqueueFailure(host, HttpStatusCode.TooManyRequests, retryAfter: null);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);
        await host.PassReconnectDelaysAsync(1);

        _ = Assert.Single(await taken);
        Assert.InRange(Assert.Single(host.GetReconnectDelays()), TimeSpan.FromSeconds(0.5), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task ARetryAfterAboveTheLongestDelayOfTheOptionsIsCappedAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        EnqueueFailure(host, HttpStatusCode.TooManyRequests, TimeSpan.FromSeconds(25));
        // The standard pipeline has timers of 10 seconds, which a wait for the delay must not find.
        TimeSpan longest = TimeSpan.FromSeconds(9);
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectDelay = longest };

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1);
        await host.PassReconnectDelaysAsync(1);

        _ = Assert.Single(await taken);
        IReadOnlyList<TimeSpan> delays = host.GetReconnectDelays();
        Assert.NotEmpty(delays);
        Assert.All(delays, delay => Assert.Equal(longest, delay));
    }

    [Fact]
    public async Task AStationThatTheListNamesTwiceIsWatchedOnceAsync()
    {
        using LiveFeedHost host = new([LiveFeedFrames.NowPlaying(1, "1"), LiveFeedFrames.NowPlaying(1, "station_1")]);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication);

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1, "station_1"], TestContext.Current.CancellationToken), 1);

        _ = Assert.Single(updates);
        LiveFeedRequest request = Assert.Single(host.Handler.Requests);
        Assert.Equal("""{"subs":{"station:station_1":{"recover":true}}}""", Uri.UnescapeDataString(request.Uri.Query[$"?{AzuraCastNowPlayingWatcher.ConnectKey}=".Length..]));
    }

    [Fact]
    public async Task AnAnswerThatIsNoEventStreamEndsTheWatchAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueOther(MediaTypeNames.Text.Html, "<html></html>");

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));

        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
        _ = Assert.Single(host.Handler.Requests);
    }

    [Fact]
    public async Task AMessageThatIsNotJsonEndsTheWatchAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame("not json"));

        _ = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));

        _ = Assert.Single(host.Handler.Requests);
    }

    [Theory]
    [InlineData("\"channel\":\"station:station_1\"", "\"channel\":\"station:station_1\",\"channel\":\"station:station_1\"")]
    [InlineData("\"np\":{\"station\":", "\"np\":{\"is_online\":true,\"station\":")]
    public async Task AMessageWithADuplicatePropertyEndsTheWatchAsync(string anchor, string replacement)
    {
        string frame = LiveFeedFrames.Publication;
        Assert.Contains(anchor, frame, StringComparison.Ordinal);
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(frame.Replace(anchor, replacement, StringComparison.Ordinal));

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));

        Assert.IsAssignableFrom<JsonException>(exception.InnerException);
    }

    [Fact]
    public async Task APublicationThatDoesNotFitTheModelEndsTheWatchAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame("""{"channel":"station:station_1","pub":{"data":{"np":{"station":5},"triggers":[],"current_time":1},"offset":1}}"""));

        _ = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));
    }

    [Fact]
    public async Task ADisconnectMessageDropsTheConnectionAndTheWatchReconnectsAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame(Disconnect));
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], stop.Token).GetAsyncEnumerator(stop.Token);
        Assert.True(await updates.MoveNextAsync());
        Assert.Equal(29, updates.Current.NowPlaying.NowPlaying?.Elapsed);

        Task<bool> next = updates.MoveNextAsync().AsTask();
        await host.PassReconnectDelaysAsync(1);

        Assert.True(await next);
        Assert.Equal(40, updates.Current.NowPlaying.NowPlaying?.Elapsed);
        Assert.Equal(2, host.Handler.Requests.Count);
    }

    [Theory]
    [InlineData(3000)]
    [InlineData(3004)]
    [InlineData(3499)]
    [InlineData(4000)]
    [InlineData(4499)]
    public async Task ADisconnectWithAReconnectCodeReconnectsAsync(int code)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame(DisconnectWith(code)));
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);
        await host.PassReconnectDelaysAsync(1);

        List<AzuraCastNowPlayingUpdate> updates = await taken;
        Assert.Equal([29, 40], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal(2, host.Handler.Requests.Count);
    }

    [Theory]
    [InlineData("""{"disconnect":{"reason":"shutdown"}}""")]
    [InlineData("""{"disconnect":{}}""")]
    public async Task ADisconnectWithoutACodeReconnectsAsync(string disconnect)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame(disconnect));
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);
        await host.PassReconnectDelaysAsync(1);

        Assert.Equal(2, (await taken).Count);
        Assert.Equal(2, host.Handler.Requests.Count);
    }

    [Theory]
    [InlineData(2999)]
    [InlineData(3500)]
    [InlineData(3501)]
    [InlineData(4500)]
    [InlineData(4501)]
    [InlineData(5000)]
    public async Task ADisconnectWithAFinalCodeEndsTheWatchAtOnceAsync(int code)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame(DisconnectWith(code)));
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        AzuraCastLiveDisconnectedException exception = await Assert.ThrowsAsync<AzuraCastLiveDisconnectedException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));

        Assert.Equal(code, exception.DisconnectCode);
        Assert.Equal("shutdown", exception.DisconnectReason);
        Assert.Equal(HttpMethod.Get, exception.Method);
        Assert.Equal(FakeLiveFeedHandler.FeedPath, exception.RequestPath);
        Assert.Contains(string.Create(CultureInfo.InvariantCulture, $"with the code {code} (shutdown)"), exception.Message, StringComparison.Ordinal);
        Assert.Contains("not to reconnect", exception.Message, StringComparison.Ordinal);
        _ = Assert.Single(host.Handler.Requests);
        Assert.Empty(host.GetReconnectDelays());
    }

    [Theory]
    [InlineData(3001, typeof(AzuraCastTransportException))]
    [InlineData(3500, typeof(AzuraCastLiveDisconnectedException))]
    public async Task TheMessageQuotesTheReasonOfADisconnectWithoutTheHostAndTheKeyOnOneLineAsync(int code, Type exceptionType)
    {
        string host = RecordedAzuraCastClient.BaseAddress.Host;
        string reason = $"Going down.\r\n  See https://{host}/status\tat {host} with {RecordedAzuraCastClient.Key}";

        AzuraCastException exception = await ReadDisconnectFailureAsync(code, reason);

        Assert.IsType(exceptionType, exception);
        Assert.Contains(string.Create(CultureInfo.InvariantCulture, $"with the code {code} (Going down. See https:///status at with)"), exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(3001)]
    [InlineData(3500)]
    public async Task TheMessageCutsALongReasonOfADisconnectAsync(int code)
    {
        AzuraCastException exception = await ReadDisconnectFailureAsync(code, new string('x', 2000));

        Assert.Contains($"({new string('x', AzuraCastText.MaxMessageLength)}...)", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AFinalDisconnectKeepsTheReasonAsItCameAsync()
    {
        string reason = $"Going down.\r\n{RecordedAzuraCastClient.BaseAddress.Host}";

        AzuraCastException exception = await ReadDisconnectFailureAsync(3500, reason);

        Assert.Equal(reason, Assert.IsType<AzuraCastLiveDisconnectedException>(exception).DisconnectReason);
    }

    [Fact]
    public async Task AFinalCodeAfterAnUpdateDeliversTheUpdateAndThenEndsTheWatchAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame(DisconnectWith(3501)));
        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);

        Assert.True(await updates.MoveNextAsync());
        AzuraCastLiveDisconnectedException exception = await Assert.ThrowsAsync<AzuraCastLiveDisconnectedException>(async () => await updates.MoveNextAsync());

        Assert.Equal(3501, exception.DisconnectCode);
        _ = Assert.Single(host.Handler.Requests);
    }

    [Fact]
    public async Task AFinalCodeDoesNotCountAgainstTheReconnectAttemptsAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 1 };
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame(DisconnectWith(4501)));

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 2)).AsTask();
        await host.PassReconnectDelaysAsync(1);

        _ = Assert.IsType<AzuraCastLiveDisconnectedException>(await failure);
        Assert.Equal(2, host.Handler.Requests.Count);
        Assert.Single(host.GetReconnectDelays());
    }

    [Fact]
    public async Task AFinalCodeEndsTheWatchEvenWhenNoReconnectIsAllowedAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 0 };
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame(DisconnectWith(3501)));

        _ = await Assert.ThrowsAsync<AzuraCastLiveDisconnectedException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1));
    }

    [Fact]
    public async Task AStreamThatEndsReconnectsWithDelaysOfAtLeastHalfTheDoubledDelayUntilTheAttemptsAreUsedAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 2, JitterSeed = Seed };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        await host.PassReconnectDelaysAsync(2);

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.Contains("the stream ended", exception.Message, StringComparison.Ordinal);
        Assert.Equal(3, host.Handler.Requests.Count);
        AssertDelaysWithinBounds(host.GetReconnectDelays(), 2, TimeSpan.FromSeconds(60));
    }

    [Fact]
    public async Task TheDelayBetweenReconnectsNeverExceedsTheLongestDelayOfTheOptionsAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        TimeSpan longest = TimeSpan.FromSeconds(3);
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 6, MaxReconnectDelay = longest, JitterSeed = Seed };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        await host.PassReconnectDelaysAsync(6);

        _ = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.Equal(7, host.Handler.Requests.Count);
        IReadOnlyList<TimeSpan> delays = host.GetReconnectDelays();
        AssertDelaysWithinBounds(delays, 6, in longest);
    }

    [Fact]
    public async Task EveryDelayIsAtLeastHalfOfTheDoubledDelayAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 8, MaxReconnectDelay = TimeSpan.FromMinutes(5), JitterSeed = 1 };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        await host.PassReconnectDelaysAsync(8);

        _ = Assert.IsType<AzuraCastTransportException>(await failure);
        IReadOnlyList<TimeSpan> delays = host.GetReconnectDelays();
        Assert.Equal(8, delays.Count);
        AssertDelaysWithinBounds(delays, 8, TimeSpan.FromMinutes(5));
    }

    [Fact]
    public async Task TheSameSeedGivesTheSameDelaysAndAnotherSeedGivesOthersAsync()
    {
        IReadOnlyList<TimeSpan> first = await ReadDelaysAsync(1);
        IReadOnlyList<TimeSpan> again = await ReadDelaysAsync(1);
        IReadOnlyList<TimeSpan> other = await ReadDelaysAsync(2);

        Assert.Equal(first, again);
        Assert.NotEqual(first, other);
    }

    [Fact]
    public async Task TheDelaysOfAWatchWithoutASeedStayWithinTheBoundsAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 4 };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        await host.PassReconnectDelaysAsync(4);

        _ = Assert.IsType<AzuraCastTransportException>(await failure);
        AssertDelaysWithinBounds(host.GetReconnectDelays(), 4, TimeSpan.FromSeconds(60));
    }

    [Fact]
    public async Task ZeroAttemptsNeverReconnectAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 0 };

        _ = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1));

        _ = Assert.Single(host.Handler.Requests);
    }

    [Fact]
    public async Task AConnectionThatDeliversAnUpdateStartsTheCountOfAttemptsAgainAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 1 };
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[4]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 3);
        await host.PassReconnectDelaysAsync(2);

        List<AzuraCastNowPlayingUpdate> updates = await taken;

        Assert.Equal([29, 40, 55], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal(3, host.Handler.Requests.Count);
    }

    [Fact]
    public async Task AFeedThatNeverAnswersEndsAfterTheConnectTimeoutOfTheOptionsAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        TaskCompletionSource asked = new(TaskCreationOptions.RunContinuationsAsynchronously);
        host.Handler.Enqueue(async cancellationToken =>
        {
            asked.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, host.Clock, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        AzuraCastNowPlayingWatchOptions options = new() { ConnectTimeout = TimeSpan.FromSeconds(5), MaxReconnectAttempts = 0 };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        await asked.Task.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
        await HttpTestHost.AssertRunsOutAsync(failure, host.Clock, TimeSpan.FromSeconds(5));

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        _ = Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Fact]
    public async Task AFeedThatSendsNothingAfterItsHeadersEndsAfterTheConnectTimeoutAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        await using FakeLiveFeedStream stubIdle = new();
        host.Handler.Enqueue(stubIdle);
        AzuraCastNowPlayingWatchOptions options = new() { ConnectTimeout = TimeSpan.FromSeconds(5), MaxReconnectAttempts = 0 };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        // The wait for the headers has a timer of its own, before the one for the first message.
        await host.Clock.WaitForTimerAsync(TimeSpan.FromSeconds(5));
        await host.Clock.WaitForTimerAsync(TimeSpan.FromSeconds(5));
        await HttpTestHost.AssertRunsOutAsync(failure, host.Clock, TimeSpan.FromSeconds(5));

        _ = Assert.IsType<AzuraCastTransportException>(await failure);
    }

    [Fact]
    public async Task ASilenceOfMoreThanThreePingIntervalsDropsTheConnectionAndAPingKeepsItAliveAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        await using FakeLiveFeedStream stubSilent = new();
        stubSilent.Send(LiveFeedFrames.Frames[0]);
        host.Handler.Enqueue(stubSilent);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], stop.Token).GetAsyncEnumerator(stop.Token);
        Assert.True(await updates.MoveNextAsync());

        Task<bool> next = updates.MoveNextAsync().AsTask();
        TimeSpan silence = TimeSpan.FromSeconds(75);
        await host.Clock.WaitForTimerAsync(silence);
        host.Clock.Advance(TimeSpan.FromSeconds(74));
        stubSilent.Send(LiveFeedFrames.Frames[3]);
        await host.Clock.WaitForTimerAsync(silence);
        host.Clock.Advance(TimeSpan.FromSeconds(74));
        await HttpTestHost.AssertStillRunsAsync(next);
        _ = Assert.Single(host.Handler.Requests);
        host.Clock.Advance(TimeSpan.FromSeconds(1));
        await host.PassReconnectDelaysAsync(1);

        Assert.True(await next);
        Assert.Equal(2, host.Handler.Requests.Count);
        _ = Assert.Single(host.Logs.GetSnapshot(), static record => record.Id.Id is LiveFeedHost.ReconnectEventId);
    }

    [Fact]
    public async Task APingIntervalBeyondAnHourCountsAsAnHourAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        await using FakeLiveFeedStream stubFeed = new();
        stubFeed.Send(LiveFeedFrames.Frames[0].Replace("\"ping\":25", "\"ping\":2000000000", StringComparison.Ordinal));
        host.Handler.Enqueue(stubFeed);
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], stop.Token).GetAsyncEnumerator(stop.Token);
        Assert.True(await updates.MoveNextAsync());

        Task<bool> next = updates.MoveNextAsync().AsTask();
        await host.Clock.WaitForTimerAsync(TimeSpan.FromHours(3));
        stubFeed.Send(LiveFeedFrames.Frames[2]);

        Assert.True(await next);
    }

    [Fact]
    public async Task AFeedWhoseCompressionIsDamagedEndsTheWatchAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.Enqueue(static _ => Task.FromResult(CreateDamagedFeed()));

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));

        _ = Assert.IsType<InvalidDataException>(exception.InnerException);
        _ = Assert.Single(host.Handler.Requests);
    }

    [Fact]
    public async Task AConsumerThatIsSlowToTakeTheNextUpdateDoesNotMakeTheFeedLookSilentAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        await using FakeLiveFeedStream stubFeed = new();
        stubFeed.Send(LiveFeedFrames.Frames[0]);
        host.Handler.Enqueue(stubFeed);
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], stop.Token).GetAsyncEnumerator(stop.Token);
        Assert.True(await updates.MoveNextAsync());

        host.Clock.Advance(TimeSpan.FromMinutes(10));
        stubFeed.Send(LiveFeedFrames.Frames[2]);
        Task<bool> next = updates.MoveNextAsync().AsTask();

        Assert.True(await next.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken));
        Assert.Equal(40, updates.Current.NowPlaying.NowPlaying?.Elapsed);
        _ = Assert.Single(host.Handler.Requests);
        Assert.DoesNotContain(host.Logs.GetSnapshot(), static record => record.Id.Id is LiveFeedHost.ReconnectEventId);
    }

    [Fact]
    public async Task ConnectionsThatOutliveTheirConnectReplyStartTheCountOfAttemptsAgainAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 1, JitterSeed = Seed };
        string lasting = LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[3];
        host.Handler.EnqueueEnding(lasting);
        host.Handler.EnqueueEnding(lasting);
        host.Handler.EnqueueEnding(lasting);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 2);
        await host.PassReconnectDelaysAsync(3);

        List<AzuraCastNowPlayingUpdate> updates = await taken;

        Assert.Equal([14, 40], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal(4, host.Handler.Requests.Count);
        IReadOnlyList<TimeSpan> delays = host.GetReconnectDelays();
        Assert.Equal(3, delays.Count);
        Assert.All(delays, static delay => Assert.InRange(delay, TimeSpan.FromSeconds(0.5), TimeSpan.FromSeconds(1)));
    }

    [Fact]
    public async Task ConnectionsThatDropRightAfterTheirConnectReplyUseTheAttemptsUpAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 1 };
        string connectReply = LiveFeedFrames.Frames[0];
        host.Handler.EnqueueEnding(connectReply);
        host.Handler.EnqueueEnding(connectReply);
        host.Handler.EnqueueEnding(connectReply);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 2);
        await host.PassReconnectDelaysAsync(1);

        _ = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await taken);
        Assert.Equal(2, host.Handler.Requests.Count);
    }

    [Fact]
    public async Task AShorterTransferTimeoutDoesNotLimitTheTimeTheFeedTakesToAnswerAsync()
    {
        using FakeLiveFeedHandler stubHandler = new([LiveFeedFrames.NowPlaying(1, "1")]);
        FakeHttpTimerClock stubClock = new();
        stubHandler.EnqueueEndingAfter(stubClock, TimeSpan.FromSeconds(6), LiveFeedFrames.Frames[0]);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddSingleton<TimeProvider>(stubClock);
        services.AddAzuraCast
        (
            "main",
            static options =>
            {
                RootTestKit.SetValid(options);
                options.TransferTimeout = TimeSpan.FromSeconds(5);
            },
            RootTestKit.Server(stubHandler)
        );
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        AzuraCastNowPlayingWatchOptions options = new() { ConnectTimeout = TimeSpan.FromSeconds(30) };

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(client.Public.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1);
        await stubClock.WaitForTimerAsync(TimeSpan.FromSeconds(6));
        stubClock.Advance(TimeSpan.FromSeconds(6));

        _ = Assert.Single(await taken);
    }

    [Fact]
    public async Task CancellingWhileTheWatchWaitsToReconnectThrowsOperationCanceledExceptionAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication);
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], stop.Token).GetAsyncEnumerator(stop.Token);
        Assert.True(await updates.MoveNextAsync());

        Task<bool> next = updates.MoveNextAsync().AsTask();
        _ = await host.WaitForReconnectDelayAsync();
        await stop.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await next);
        _ = Assert.Single(host.Handler.Requests);
    }

    [Fact]
    public void TheArgumentsAreCheckedWhenTheMethodIsCalledNotWhenTheEnumerationStarts()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();

        _ = Assert.Throws<ArgumentNullException>(() => host.NowPlaying.WatchAsync(NullArgument.Of<IReadOnlyCollection<AzuraCastStationRef>>(), TestContext.Current.CancellationToken));
        _ = Assert.Throws<ArgumentException>(() => host.NowPlaying.WatchAsync([], TestContext.Current.CancellationToken));
        _ = Assert.Throws<ArgumentException>(() => host.NowPlaying.WatchAsync([NullArgument.Of<AzuraCastStationRef>()], TestContext.Current.CancellationToken));
        _ = Assert.Throws<ArgumentNullException>(() => host.NowPlaying.WatchAsync([1], NullArgument.Of<AzuraCastNowPlayingWatchOptions>(), TestContext.Current.CancellationToken));
        Assert.Empty(host.Handler.Requests);
    }

    private static async Task<AzuraCastException> ReadDisconnectFailureAsync(int code, string reason)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        string frame = string.Create(CultureInfo.InvariantCulture, $$$"""{"disconnect":{"code":{{{code}}},"reason":"{{{JsonEncodedText.Encode(reason).Value}}}"}}""");
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame(frame));
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 0 };

        return await Assert.ThrowsAnyAsync<AzuraCastException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1));
    }

#pragma warning disable CA2000 // The response owns its content, and the client that receives it disposes both (2026-12-24).
    private static HttpResponseMessage CreateDamagedFeed()
    {
        GZipStream damaged = new(new MemoryStream("This text is not compressed."u8.ToArray()), CompressionMode.Decompress);
        HttpResponseMessage response = new(HttpStatusCode.OK) { Content = new StreamContent(damaged) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(FakeLiveFeedHandler.EventStream);
        return response;
    }
#pragma warning restore CA2000

    private static void EnqueueFailure(LiveFeedHost host, HttpStatusCode status, TimeSpan? retryAfter)
    {
        host.Handler.EnqueueStatus(status, retryAfter);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);
    }

    private static async Task<IReadOnlyList<TimeSpan>> ReadDelaysAsync(int seed)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 5, JitterSeed = seed };

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1)).AsTask();
        await host.PassReconnectDelaysAsync(5);

        _ = await failure;
        return host.GetReconnectDelays();
    }

    private static void AssertDelaysWithinBounds(IReadOnlyList<TimeSpan> delays, int expectedCount, in TimeSpan longest)
    {
        Assert.Equal(expectedCount, delays.Count);
        for (int index = 0; index < delays.Count; index++)
        {
            TimeSpan doubled = TimeSpan.FromSeconds(Math.Pow(2, index));
            TimeSpan capped = (doubled < longest) ? doubled : longest;

            Assert.InRange(delays[index], capped / 2, capped);
        }
    }
}
