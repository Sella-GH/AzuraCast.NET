using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Public;
using AzuraCast.Api.Stations.Playlists;

using Microsoft.Extensions.Logging;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The resilience pipeline and the limits around it: bounded retries, safe methods only, cancellation, timeouts and a stalled body.
/// </summary>
public sealed class HttpResilienceTests
{
    public static TheoryData<LogLevel, bool> LogModes { get; } = new()
    {
        { LogLevel.Information, false },
        { LogLevel.Trace, false },
        { LogLevel.Trace, true }
    };

    [Fact]
    public async Task ARateLimitingServerIsAskedAFewTimesNotForEverAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ =>
        {
            HttpResponseMessage response = HttpFakeHandler.Respond(HttpStatusCode.TooManyRequests, MediaTypeNames.Application.Json, """{"code":429,"type":"RateLimitExceededException","message":"Slow down.","formatted_message":"Slow down.","extra_data":[],"success":false}""");
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.Zero);
            return response;
        });
        using HttpTestHost host = new(server);
        Stopwatch watch = Stopwatch.StartNew();

        AzuraCastRateLimitException exception = await Assert.ThrowsAsync<AzuraCastRateLimitException>(host.GetStatusAsync);

        Assert.Equal(4, server.Seen.Count);
        Assert.Equal(TimeSpan.Zero, exception.RetryAfter);
        Assert.InRange(watch.Elapsed, TimeSpan.Zero, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task AGetIsRetriedAfterAServerErrorAndAPostIsNotAsync()
    {
        int calls = 0;
        using HttpFakeHandler server = HttpFakeHandler.Answering(request =>
        {
            int call = Interlocked.Increment(ref calls);
            return (request.Method == HttpMethod.Get && call is > 2)
                ? HttpFakeHandler.Json(HttpTestHost.StatusAnswer)
                : HttpFakeHandler.CreateUnavailable();
        });
        using HttpTestHost host = new(server);

        AzuraCastSystemStatus status = await host.GetStatusAsync();
        Assert.True(status.Online);
        Assert.Equal(3, server.Seen.Count);

        AzuraCastRequestBuilder<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> post = new(StationsPlaylistsOperations.AddPlaylist);
        AzuraCastStationPlaylistCreateRequest body = new() { Name = "Morning" };
        post.With("station_id", 1).WithBody(body);

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await host.Sender.SendAsync(HttpTestHost.CreateConnection(), post, TestContext.Current.CancellationToken));

        Assert.Equal(4, server.Seen.Count);
        Assert.Equal(RecordedKit.PlaylistBody, Encoding.UTF8.GetString(server.Seen[3].Body));
    }

    [Fact]
    public async Task AFailedConnectionIsRetriedAndThenBecomesATransportExceptionAsync()
    {
        using HttpFakeHandler server = new(static (_, _) => throw new HttpRequestException("The connection was refused."));
        using HttpTestHost host = new(server);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.IsType<HttpRequestException>(exception.InnerException);
        Assert.Equal(4, server.Seen.Count);
        Assert.Equal("GET /api/status got no answer, because the connection failed.", exception.Message);
    }

    [Fact]
    public async Task TheCallersCancellationPassesThroughUnwrappedAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.NeverAnswering();
        using HttpTestHost host = new(server);
        using CancellationTokenSource source = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        source.CancelAfter(TimeSpan.FromMilliseconds(100));

        Exception exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await host.GetStatusWithTokenAsync(source.Token));

        Assert.IsNotAssignableFrom<AzuraCastException>(exception);
    }

    [Theory]
    [MemberData(nameof(LogModes))]
    public async Task TheCallersCancellationWhileTheBodyIsReadPassesThroughUnwrappedAsync(LogLevel level, bool logSensitiveData)
    {
        await using HttpSlowStream body = new(Timeout.InfiniteTimeSpan, []);
        using HttpFakeHandler server = HttpFakeHandler.Answering(_ => HttpTestHost.CreateStalledAnswer(body));
        using HttpTestHost host = new(server, logSensitiveData: logSensitiveData, minimumLevel: level);
        using CancellationTokenSource source = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        Task<AzuraCastSystemStatus> call = host.GetStatusWithTokenAsync(source.Token);
        await body.FirstRead.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
        await source.CancelAsync();

        Exception exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await call);

        Assert.IsNotAssignableFrom<AzuraCastException>(exception);
    }

    [Theory]
    [MemberData(nameof(LogModes))]
    public async Task ABodyThatStallsAfterTheHeadersTimesOutAsync(LogLevel level, bool logSensitiveData)
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        using HttpTestHost host = new(server, bodyTimeout: TimeSpan.FromMilliseconds(200), logSensitiveData: logSensitiveData, minimumLevel: level);
        Stopwatch watch = Stopwatch.StartNew();

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.IsAssignableFrom<OperationCanceledException>(exception.InnerException);
        Assert.Contains("timed out", exception.Message, StringComparison.Ordinal);
        Assert.InRange(watch.Elapsed, TimeSpan.Zero, TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task TheBodyTimeoutRunsOnTheClockOfTheSenderAsync()
    {
        TimeSpan bodyTimeout = TimeSpan.FromSeconds(40);
        HttpTimerClock clock = new();
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        using HttpTestHost host = new(server, bodyTimeout: bodyTimeout, timeProvider: clock);

        Task<Exception?> failure = Record.ExceptionAsync(host.GetStatusAsync).AsTask();
        await clock.WaitForTimerAsync(bodyTimeout);
        await HttpTestHost.AssertRunsOutAsync(failure, clock, bodyTimeout);

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.IsAssignableFrom<OperationCanceledException>(exception.InnerException);
    }

    [Theory]
    [MemberData(nameof(LogModes))]
    public async Task AnErrorAnswerWhoseBodyStallsKeepsItsStatusAsync(LogLevel level, bool logSensitiveData)
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ =>
        {
            HttpResponseMessage response = HttpTestHost.CreateStalledAnswer();
            response.StatusCode = HttpStatusCode.NotFound;
            return response;
        });
        using HttpTestHost host = new(server, bodyTimeout: TimeSpan.FromMilliseconds(200), logSensitiveData: logSensitiveData, minimumLevel: level);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(host.GetStatusAsync);

        Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
        Assert.DoesNotContain("no answer", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(LogModes))]
    public async Task AFailedReadOfTheBodyBecomesATransportExceptionAsync(LogLevel level, bool logSensitiveData)
    {
        HttpIOException cause = new(HttpRequestError.ResponseEnded);
        using HttpFakeHandler server = HttpFakeHandler.Answering(_ => CreateFailingAnswer(HttpStatusCode.OK, cause));
        using HttpTestHost host = new(server, logSensitiveData: logSensitiveData, minimumLevel: level);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.Same(cause, exception.InnerException);
        Assert.Equal("GET /api/status got no answer, because the connection failed.", exception.Message);
    }

    [Theory]
    [MemberData(nameof(LogModes))]
    public async Task AnErrorAnswerWhoseBodyReadFailsKeepsItsStatusAsync(LogLevel level, bool logSensitiveData)
    {
        HttpIOException cause = new(HttpRequestError.ResponseEnded);
        using HttpFakeHandler server = HttpFakeHandler.Answering(_ => CreateFailingAnswer(HttpStatusCode.BadGateway, cause));
        using HttpTestHost host = new(server, logSensitiveData: logSensitiveData, minimumLevel: level);

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(host.GetStatusAsync);

        Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
        Assert.DoesNotContain("no answer", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnErrorBodyThatStallsAfterTheMostBytesIsReadStillMapsWithItsExcerptAtInformationAsync()
    {
        byte[] head = Encoding.ASCII.GetBytes($"Upstream failed {new string('x', AzuraCastBodyReader.MaxBytes)}")[..AzuraCastBodyReader.MaxBytes];
        using HttpFakeHandler server = HttpFakeHandler.Answering(_ => HttpStallingTailStream.CreateAnswer(HttpStatusCode.BadGateway, MediaTypeNames.Text.Plain, head));
        using HttpTestHost host = new(server, bodyTimeout: TimeSpan.FromSeconds(30));

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(host.GetStatusAsync);

        Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
        Assert.StartsWith("Upstream failed", exception.ResponseExcerpt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheTotalTimeoutOfThePipelineBecomesATransportExceptionAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.NeverAnswering();
        using HttpTestHost host = new(server, static options =>
        {
            HttpTestHost.FastRetries(options);
            options.AttemptTimeout.Timeout = TimeSpan.FromMilliseconds(100);
            options.TotalRequestTimeout.Timeout = TimeSpan.FromMilliseconds(300);
        });

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.Contains("timed out", exception.Message, StringComparison.Ordinal);
    }

    private static HttpResponseMessage CreateFailingAnswer(HttpStatusCode status, Exception cause)
    {
        HttpResponseMessage response = new(status) { Content = new StreamContent(new HttpFailingStream(cause)) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(MediaTypeNames.Application.Json);
        return response;
    }
}
