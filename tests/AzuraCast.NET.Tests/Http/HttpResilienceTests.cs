using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.Stations.Playlists;

using Microsoft.Extensions.Logging;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The resilience pipeline and the limits around it: bounded retries, safe methods only, cancellation, timeouts and a stalled body.
/// </summary>
public sealed class HttpResilienceTests
{
    [Fact]
    public async Task ARateLimitingServerIsAskedAFewTimesNotForEverAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ =>
        {
            HttpResponseMessage response = FakeHttpHandler.Respond(HttpStatusCode.TooManyRequests, MediaTypeNames.Application.Json, """{"code":429,"type":"RateLimitExceededException","message":"Slow down.","formatted_message":"Slow down.","extra_data":[],"success":false}""");
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.Zero);
            return response;
        });
        using HttpTestHost host = new(mockServer);

        AzuraCastRateLimitException exception = await Assert.ThrowsAsync<AzuraCastRateLimitException>(host.GetStatusAsync);

        Assert.Equal(4, mockServer.Seen.Count);
        Assert.Equal(TimeSpan.Zero, exception.RetryAfter);
    }

    [Fact]
    public async Task AGetIsRetriedAfterAServerErrorAndAPostIsNotAsync()
    {
        int calls = 0;
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(request =>
        {
            int call = Interlocked.Increment(ref calls);
            return (request.Method == HttpMethod.Get && call is > 2)
                ? FakeHttpHandler.Json(HttpTestHost.StatusAnswer)
                : FakeHttpHandler.CreateUnavailable();
        });
        using HttpTestHost host = new(mockServer);

        AzuraCastSystemStatus status = await host.GetStatusAsync();
        Assert.True(status.Online);
        Assert.Equal(3, mockServer.Seen.Count);

        AzuraCastRequestBuilder<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> post = new(StationsPlaylistsOperations.AddPlaylist);
        AzuraCastStationPlaylistCreateRequest body = new() { Name = "Morning" };
        post.With("station_id", 1).WithBody(body);

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await host.Sender.SendAsync(HttpTestHost.CreateConnection(), post, TestContext.Current.CancellationToken));

        Assert.Equal(4, mockServer.Seen.Count);
        Assert.Equal(RecordedKit.PlaylistBody, Encoding.UTF8.GetString(mockServer.Seen[3].Body));
    }

    [Fact]
    public async Task TheCallersCancellationPassesThroughUnwrappedAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        using HttpTestHost host = new(stubServer);
        using CancellationTokenSource source = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        source.CancelAfter(TimeSpan.FromMilliseconds(100));

        Exception exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await host.GetStatusWithTokenAsync(source.Token));

        Assert.IsNotType<AzuraCastException>(exception, exactMatch: false);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TheCallersCancellationWhileTheBodyIsReadPassesThroughUnwrappedAsync(bool logSensitiveData)
    {
        await using FakeHttpSlowStream stubBody = new(Timeout.InfiniteTimeSpan, []);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => HttpTestHost.CreateStalledAnswer(stubBody));
        using HttpTestHost host = new(stubServer, logSensitiveData: logSensitiveData, minimumLevel: LogLevel.Trace);
        using CancellationTokenSource source = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        Task<AzuraCastSystemStatus> call = host.GetStatusWithTokenAsync(source.Token);
        await stubBody.FirstRead.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
        await source.CancelAsync();

        Exception exception = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await call);

        Assert.IsNotType<AzuraCastException>(exception, exactMatch: false);
    }

    [Fact]
    public async Task AnErrorAnswerWhoseBodyStallsKeepsItsStatusAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ =>
        {
            HttpResponseMessage response = HttpTestHost.CreateStalledAnswer();
            response.StatusCode = HttpStatusCode.NotFound;
            return response;
        });
        using HttpTestHost host = new(stubServer, bodyTimeout: TimeSpan.FromMilliseconds(200), logSensitiveData: true, minimumLevel: LogLevel.Trace);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(host.GetStatusAsync);

        Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
    }

    [Fact]
    public async Task AFailedReadOfTheBodyBecomesATransportExceptionAsync()
    {
        HttpIOException cause = new(HttpRequestError.ResponseEnded);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => CreateFailingAnswer(HttpStatusCode.OK, cause));
        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.GetStatusAsync);

        Assert.Same(cause, exception.InnerException);
        Assert.Equal("GET /api/status got no answer, because the connection failed.", exception.Message);
    }

    private static HttpResponseMessage CreateFailingAnswer(HttpStatusCode status, Exception cause)
    {
        HttpResponseMessage response = new(status) { Content = new StreamContent(new FakeHttpFailingStream(cause)) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(MediaTypeNames.Application.Json);
        return response;
    }
}
