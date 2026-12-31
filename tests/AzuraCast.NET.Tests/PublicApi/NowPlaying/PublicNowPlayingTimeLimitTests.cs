using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;

using Microsoft.Extensions.DependencyInjection;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.PublicApi.NowPlaying;

/// <summary>
/// The time limits of a watch: how long a feed may take to answer or stay silent before the watch drops it, and which other timeouts do not reach it.
/// </summary>
public sealed class PublicNowPlayingTimeLimitTests
{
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
        Assert.Equal(61, updates.Current.NowPlaying.NowPlaying?.Elapsed);
        _ = Assert.Single(host.Handler.Requests);
        Assert.DoesNotContain(host.Logs.GetSnapshot(), static record => record.Id.Id is LiveFeedHost.ReconnectEventId);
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

        Task<List<AzuraCastNowPlayingUpdate>> taken = LiveFeedHost.TakeAsync(client.PublicApi.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1);
        await stubClock.WaitForTimerAsync(TimeSpan.FromSeconds(6));
        stubClock.Advance(TimeSpan.FromSeconds(6));

        _ = Assert.Single(await taken);
    }
}
