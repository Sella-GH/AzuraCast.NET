using System;
using System.Collections.Generic;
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
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.PublicApi.NowPlaying.Live;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.PublicApi.NowPlaying;

/// <summary>
/// <see cref="IAzuraCastPublicNowPlayingApi.WatchAsync(System.Collections.Generic.IReadOnlyCollection{AzuraCastStationRef}, System.Threading.CancellationToken)"/> on the recorded feed and on feeds that the test writes: what it asks for, what it passes on and when it ends.
/// </summary>
public sealed class PublicNowPlayingWatchTests
{
    [Fact]
    public async Task TheRecordedFeedGivesTheCurrentStateAndEveryPublicationAsync()
    {
        using RecordedAzuraCastClient recorded = new([FixtureFiles.Read("nowplaying-1"), LiveFeedFrames.Feed], new FakeTimeProvider(DateTimeOffset.UnixEpoch));

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(recorded.Client.PublicApi.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 4);

        Assert.All(updates, static update => Assert.Equal(1, update.Station.Id));
        Assert.Equal([26, 39, 53, 67], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1798594786), updates[0].ServerTime);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1798594827), updates[3].ServerTime);
        Assert.All(updates, static update => Assert.Empty(update.Triggers));
        Assert.All(updates, static update => Assert.Equal("station_1", update.NowPlaying.Station.Shortcode));
        Assert.Equal("Quiet Wave - Long Play - Calm Tone", updates[0].NowPlaying.NowPlaying?.Song.Text);
    }

    [Fact]
    public async Task TheRequestIsAnAnonymousGetOfTheFeedWithTheConnectRequestInTheQueryAsync()
    {
        using RecordedAzuraCastClient recorded = new([FixtureFiles.Read("nowplaying-1"), LiveFeedFrames.Feed], new FakeTimeProvider(DateTimeOffset.UnixEpoch));

        _ = await LiveFeedHost.TakeAsync(recorded.Client.PublicApi.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);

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
        string repeated = LiveFeedFrames.WithOffset(LiveFeedFrames.Publication, 164);
        string withTriggers = LiveFeedFrames.WithOffset(LiveFeedFrames.WithTriggers(LiveFeedFrames.Publication, """["song_changed"]"""), 165);
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + repeated + withTriggers + LiveFeedFrames.Frames[3] + LiveFeedFrames.Frames[2]);

        List<AzuraCastNowPlayingUpdate> updates = await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 3);

        Assert.Equal([39, 39, 53], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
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

        Assert.IsType<JsonException>(exception.InnerException, exactMatch: false);
    }

    [Fact]
    public async Task APublicationThatDoesNotFitTheModelEndsTheWatchAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame("""{"channel":"station:station_1","pub":{"data":{"np":{"station":5},"triggers":[],"current_time":1},"offset":1}}"""));

        _ = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1));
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
    public void TheArgumentsAreCheckedWhenTheMethodIsCalledNotWhenTheEnumerationStarts()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();

        _ = Assert.Throws<ArgumentNullException>(() => host.NowPlaying.WatchAsync(NullArgument.Of<IReadOnlyCollection<AzuraCastStationRef>>(), TestContext.Current.CancellationToken));
        _ = Assert.Throws<ArgumentException>(() => host.NowPlaying.WatchAsync([], TestContext.Current.CancellationToken));
        _ = Assert.Throws<ArgumentException>(() => host.NowPlaying.WatchAsync([NullArgument.Of<AzuraCastStationRef>()], TestContext.Current.CancellationToken));
        _ = Assert.Throws<ArgumentNullException>(() => host.NowPlaying.WatchAsync([1], NullArgument.Of<AzuraCastNowPlayingWatchOptions>(), TestContext.Current.CancellationToken));
        Assert.Empty(host.Handler.Requests);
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
}
