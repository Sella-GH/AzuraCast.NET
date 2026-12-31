using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;

using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.PublicApi.NowPlaying;

/// <summary>
/// The reconnects of a watch: which endings of a feed lead to another connect, how long the watch waits before it and when it gives up.
/// </summary>
public sealed class PublicNowPlayingReconnectTests
{
    private const int Seed = 42;

    private static string DisconnectWith(int code)
        => string.Create(CultureInfo.InvariantCulture, $$$"""{"disconnect":{"code":{{{code}}},"reason":"shutdown"}}""");

    [Fact]
    public async Task AFeedThatAnswersWithARateLimitIsReconnectedAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueStatus(HttpStatusCode.TooManyRequests);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);
        await host.PassReconnectDelaysAsync(1);

        AzuraCastNowPlayingUpdate update = Assert.Single(await taken);
        Assert.Equal(61, update.NowPlaying.NowPlaying?.Elapsed);
        Assert.Equal(2, host.Handler.Requests.Count);
        FakeLogRecord record = Assert.Single(host.Logs.GetSnapshot(), static record => record.Id.Id is LiveFeedHost.ReconnectEventId);
        Assert.Contains("RateLimitException", record.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnErrorWithARetryAfterDelaysTheNextConnectByThatWaitAndNotBeforeAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        EnqueueFailure(host, HttpStatusCode.ServiceUnavailable, TimeSpan.FromSeconds(20));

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

    [Theory]
    [InlineData(3000)]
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
        Assert.Equal([46, 61], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal(2, host.Handler.Requests.Count);
    }

    [Fact]
    public async Task ADisconnectWithoutACodeOrAReasonReconnectsAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame("""{"disconnect":{}}"""));
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2);
        await host.PassReconnectDelaysAsync(1);

        Assert.Equal(2, (await taken).Count);
        Assert.Equal(2, host.Handler.Requests.Count);
    }

    [Theory]
    [InlineData(2999)]
    [InlineData(4500)]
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

    [Fact]
    public async Task TheMessageCutsALongReasonOfADisconnectAsync()
    {
        AzuraCastException exception = await ReadDisconnectFailureAsync(3001, new string('x', 2000));

        Assert.Contains($"({new string('x', AzuraCastText.MaxMessageLength)}...)", exception.Message, StringComparison.Ordinal);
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
    public async Task TheSameSeedGivesTheSameDelaysAndAnotherSeedGivesOthersAsync()
    {
        IReadOnlyList<TimeSpan> first = await ReadDelaysAsync(1);
        IReadOnlyList<TimeSpan> again = await ReadDelaysAsync(1);
        IReadOnlyList<TimeSpan> other = await ReadDelaysAsync(2);

        Assert.Equal(first, again);
        Assert.NotEqual(first, other);
    }

    [Fact]
    public async Task AConnectionThatDeliversAPingStartsTheCountOfAttemptsAgainAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 1 };
        string lasting = LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[3];
        host.Handler.EnqueueEnding(lasting);
        host.Handler.EnqueueEnding(lasting);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0] + LiveFeedFrames.Frames[2]);

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 2);
        await host.PassReconnectDelaysAsync(2);

        List<AzuraCastNowPlayingUpdate> updates = await taken;
        Assert.Equal([32, 61], [.. updates.ConvertAll(static update => update.NowPlaying.NowPlaying?.Elapsed ?? 0)]);
        Assert.Equal(3, host.Handler.Requests.Count);
    }

    [Fact]
    public async Task AConnectionThatDropsRightAfterItsConnectReplyUsesAnAttemptUpAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 1 };
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication);
        host.Handler.EnqueueEnding(LiveFeedFrames.Frames[0]);

        Task<Exception?> failure = Record.ExceptionAsync(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 3)).AsTask();
        await host.PassReconnectDelaysAsync(1);

        _ = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.Equal(2, host.Handler.Requests.Count);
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

    private static async Task<AzuraCastException> ReadDisconnectFailureAsync(int code, string reason)
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        string frame = string.Create(CultureInfo.InvariantCulture, $$$"""{"disconnect":{"code":{{{code}}},"reason":"{{{JsonEncodedText.Encode(reason).Value}}}"}}""");
        host.Handler.EnqueueEnding(LiveFeedFrames.Frame(frame));
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 0 };

        return await Assert.ThrowsAnyAsync<AzuraCastException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1));
    }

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
