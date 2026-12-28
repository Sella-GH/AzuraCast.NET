using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;

using Xunit;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// The span and the measurement of a connection attempt of the live feed, which end when the stream opens or the attempt fails.
/// </summary>
[Collection(nameof(TelemetryListening))]
public sealed class TelemetryLiveFeedTests
{
    private const string ConnectOperation = "connectLiveNowPlaying";
    private const string FeedTemplate = "/live/nowplaying/sse";

    [Fact]
    public async Task AnOpenedFeedGivesOneSpanBesideTheCallThatReadsTheStationAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        await using FakeLiveFeedStream stubStream = new();
        host.Handler.Enqueue(stubStream);
        stubStream.Send(LiveFeedFrames.Frames[0]);
        using TelemetryRecorder recorder = new();

        await using IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken).GetAsyncEnumerator(TestContext.Current.CancellationToken);
        Assert.True(await updates.MoveNextAsync());

        Assert.Equal(["getStationNowPlaying", ConnectOperation], recorder.Spans.Select(static span => span.OperationName), StringComparer.Ordinal);
        AssertAttempt(recorder.Spans[1], recorder.Measurements[1], errorType: null);
    }

    [Fact]
    public async Task ARefusedAttemptIsAnErrorAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueStatus(HttpStatusCode.ServiceUnavailable);
        AzuraCastNowPlayingWatchOptions options = new() { MaxReconnectAttempts = 0 };
        using TelemetryRecorder recorder = new();

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], options, TestContext.Current.CancellationToken), 1));

        Assert.Equal(2, recorder.Spans.Count);
        AssertAttempt(recorder.Spans[1], recorder.Measurements[1], "AzuraCast.Api.Errors.AzuraCastServerException");
    }

    private static void AssertAttempt(Activity span, TelemetryMeasurement measurement, string? errorType)
        => TelemetryRecorder.AssertTagsAndStatus(span, measurement, ConnectOperation, "GET", FeedTemplate, errorType);
}
