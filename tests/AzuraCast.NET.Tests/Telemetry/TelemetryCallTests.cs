using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// The span and the measurement of a call: one of each for every kind of answer, every class of error, a retry, a chunked upload, a download and a cancellation.
/// </summary>
[Collection(nameof(TelemetryListening))]
public sealed class TelemetryCallTests
{
    private const string DirectoriesOperation = "getStationFileDirectories";
    private const string DirectoriesTemplate = "/station/{station_id}/files/directories";
    private const string UploadOperation = "postUploadFile";
    private const string UploadTemplate = "/station/{station_id}/files/upload";

    [Fact]
    public async Task ASuccessfulCallGivesOneSpanAndItsDurationAsync()
    {
        FakeTimeProvider stubClock = new(DateTimeOffset.UnixEpoch);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ =>
        {
            stubClock.Advance(TimeSpan.FromSeconds(3));
            return FakeHttpHandler.Json(RootTestKit.Directories);
        });
        using TelemetryHost host = new(stubServer, stubClock);
        using TelemetryRecorder recorder = new();

        await host.Client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Activity span = recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate);
        Assert.False(string.IsNullOrEmpty(span.Source.Version));
        Assert.Equal(3, Assert.Single(recorder.Measurements).Value);
    }

    [Fact]
    public async Task TheSpanIsAChildOfTheSpanOfTheHostWhichStaysCurrentAsync()
    {
        using FakeHttpHandler stubServer = RootTestKit.CreateDirectoriesServer();
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();
        using Activity parent = new("host");
        parent.Start();

        await host.Client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(parent.SpanId, Assert.Single(recorder.Spans).ParentSpanId);
        Assert.Same(parent, Activity.Current);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, "{}", typeof(AzuraCastValidationException))]
    [InlineData(HttpStatusCode.Unauthorized, "{}", typeof(AzuraCastAuthenticationException))]
    [InlineData(HttpStatusCode.Forbidden, "{}", typeof(AzuraCastPermissionDeniedException))]
    [InlineData(HttpStatusCode.NotFound, "{}", typeof(AzuraCastNotFoundException))]
    [InlineData(HttpStatusCode.Conflict, "{}", typeof(AzuraCastApiException))]
    [InlineData(HttpStatusCode.TooManyRequests, "{}", typeof(AzuraCastRateLimitException))]
    [InlineData(HttpStatusCode.InternalServerError, "{}", typeof(AzuraCastServerException))]
    [InlineData(HttpStatusCode.InternalServerError, """{"code":500,"type":"StationUnsupportedException","message":"No.","formatted_message":"No.","extra_data":[],"success":false}""", typeof(AzuraCastStationUnsupportedException))]
    [InlineData(HttpStatusCode.OK, "[1", typeof(AzuraCastResponseFormatException))]
    public async Task AnErrorAnswerGivesTheTypeOfItsExceptionAsync(HttpStatusCode status, string body, Type exceptionType)
    {
        ArgumentNullException.ThrowIfNull(exceptionType);

        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(status, MediaTypeNames.Application.Json, body);
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        await Assert.ThrowsAsync(exceptionType, async () => await host.Client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken));

        recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate, $"AzuraCast.Api.Errors.{exceptionType.Name}");
    }

    [Fact]
    public async Task ACallWithoutAnAnswerGivesTheTransportExceptionAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => throw new HttpRequestException($"No such host is known. ({TelemetryHost.Host}:443)"));
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await host.Client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken));

        recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate, "AzuraCast.Api.Errors.AzuraCastTransportException");
    }

    [Fact]
    public async Task ABodyThatTimesOutIsAnErrorAndCountsItsWaitAsync()
    {
        FakeHttpTimerClock stubClock = new();
        TimeSpan bodyTimeout = TimeSpan.FromSeconds(17);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => HttpTestHost.CreateStalledAnswer());
        using TelemetryHost host = new(stubServer, stubClock, options => options.BodyTimeout = bodyTimeout);
        using TelemetryRecorder recorder = new();

        Task call = host.Client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken);
        await stubClock.WaitForTimerAsync(bodyTimeout);
        stubClock.Advance(bodyTimeout);
        await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await call);

        recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate, "AzuraCast.Api.Errors.AzuraCastTransportException");
        Assert.Equal(bodyTimeout.TotalSeconds, Assert.Single(recorder.Measurements).Value);
    }

    [Fact]
    public async Task AFailingResolverIsAnErrorOfTheCallAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        using TelemetryHost host = new(mockServer);
        IAzuraCastClient client = host.Factory.Create(new FakeRootFailingResolver(new InvalidOperationException($"No key for {TelemetryHost.Host}.")));
        using TelemetryRecorder recorder = new();

        await Assert.ThrowsAsync<AzuraCastConnectionException>(async () => await client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken));

        recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate, "AzuraCast.Api.Errors.AzuraCastConnectionException");
        Assert.Empty(mockServer.Seen);
    }

    [Theory]
    [InlineData("""{"success":true,"errors":[],"files":[],"directories":[],"record":null}""", null)]
    [InlineData("""{"success":false,"errors":["No."],"files":[],"directories":[],"record":null}""", "AzuraCast.Api.Errors.AzuraCastApiException")]
    public async Task ABatchCallFollowsTheSuccessThatItsAnswerReportsAsync(string answer, string? errorType)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => FakeHttpHandler.Json(answer));
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();
        AzuraCastStationFileBatchUpdateRequest request = new() { Do = AzuraCastStationFileBatchAction.Delete };

        Exception? exception = await Record.ExceptionAsync(async () => await host.Client.Station(7).Media.RunBatchAsync(request, TestContext.Current.CancellationToken));

        Assert.Equal(errorType, exception?.GetType().FullName);
        recorder.AssertSingle("putStationFileBatchAction", "PUT", "/station/{station_id}/files/batch", errorType);
    }

    [Theory]
    [InlineData(RecordedKit.StatusBody, null)]
    [InlineData(RecordedKit.RefusedBody, "AzuraCast.Api.Errors.AzuraCastApiException")]
    public async Task AStatusAnswerFollowsItsSuccessAsync(string answer, string? errorType)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => FakeHttpHandler.Json(answer));
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        Exception? exception = await Record.ExceptionAsync(async () => await RootTestKit.UploadAsync(host.Client, TestContext.Current.CancellationToken));

        Assert.Equal(errorType, exception?.GetType().FullName);
        recorder.AssertSingle(UploadOperation, "POST", UploadTemplate, errorType);
    }

    [Fact]
    public async Task ATextAnswerGivesOneSpanAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, "text/x-yaml", "openapi: 3.0.0");
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        await host.Client.PublicApi.GetOpenApiSpecAsync(TestContext.Current.CancellationToken);

        recorder.AssertSingle("getOpenApiSpec", "GET", "/openapi.yml");
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, null)]
    [InlineData(HttpStatusCode.Forbidden, "AzuraCast.Api.Errors.AzuraCastPermissionDeniedException")]
    public async Task ACallWithoutAResultGivesOneSpanAsync(HttpStatusCode status, string? errorType)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(status, MediaTypeNames.Application.Json, "{}");
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        AzuraCastClientContext context = Assert.IsType<AzuraCastApiClient>(host.Client).Context;
        AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastNoContent> description = HttpTestDescriptions.Describe<AzuraCastNoContent>("flow", HttpMethod.Post, "/flow", AzuraCastResponseKind.None);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNoContent> request = new(description);

        Exception? exception = await Record.ExceptionAsync(async () => await context.SendNoContentAsync(station: null, request, TestContext.Current.CancellationToken));

        Assert.Equal(errorType, exception?.GetType().FullName);
        recorder.AssertSingle("flow", "POST", "/flow", errorType);
    }

    [Fact]
    public async Task ARetryStaysInsideOneSuccessfulSpanAsync()
    {
        int requests = 0;
        using HttpLocalServer server = new(_ => (Interlocked.Increment(ref requests) is 1)
            ? new HttpLocalResponse() { Status = 503 }
            : HttpLocalResponse.Json(RootTestKit.Directories));

        using TelemetryHost host = new();
        IAzuraCastClient client = CreateLocalClient(host, server);
        using TelemetryRecorder recorder = new(withHttp: true);

        await client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Activity span = recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate);
        Assert.Equal(2, recorder.HttpSpans.Count);
        Assert.All(recorder.HttpSpans, attempt => Assert.Equal(span.SpanId, attempt.ParentSpanId));
    }

    [Fact]
    public async Task AnUploadInChunksIsOneSpanAroundItsRequestsAsync()
    {
        const int ChunkSize = 64 * 1024;
        using HttpLocalServer server = new(static _ => HttpLocalResponse.Json(RecordedKit.StatusBody));
        using TelemetryHost host = new(configure: static options => options.UploadChunkSize = ChunkSize);
        IAzuraCastClient client = CreateLocalClient(host, server);
        await using MemoryStream file = new(new byte[ChunkSize * 3]);
        using TelemetryRecorder recorder = new(withHttp: true);

        await client.Station(7).Media.UploadAsync(file, "a.mp3", cancellationToken: TestContext.Current.CancellationToken);

        Activity span = recorder.AssertSingle(UploadOperation, "POST", UploadTemplate);
        Assert.Equal(3, recorder.HttpSpans.Count);
        Assert.All(recorder.HttpSpans, chunk => Assert.Equal(span.SpanId, chunk.ParentSpanId));
    }

    [Fact]
    public async Task ADownloadEndsItsSpanWhenTheCallerGetsTheStreamAsync()
    {
        FakeTimeProvider stubClock = new(DateTimeOffset.UnixEpoch);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, "abc");
        using TelemetryHost host = new(stubServer, stubClock);
        using TelemetryRecorder recorder = new();

        await using AzuraCastDownload download = await host.Client.Station(7).Media.DownloadByPathAsync("a.mp3", TestContext.Current.CancellationToken);
        Activity span = recorder.AssertSingle("getStationFileDownload", "GET", "/station/{station_id}/files/download");
        stubClock.Advance(TimeSpan.FromHours(1));
        using StreamReader reader = new(download.Stream);

        Assert.Equal("abc", await reader.ReadToEndAsync(TestContext.Current.CancellationToken));
        Assert.Same(span, Assert.Single(recorder.Spans));
        Assert.Equal(0, Assert.Single(recorder.Measurements).Value);
    }

    [Fact]
    public async Task ADownloadThatBreaksWhileTheCallerReadsItStaysASuccessAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new FakeHttpFailingStream(new IOException("The connection dropped."))) });
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        await using AzuraCastDownload download = await host.Client.Station(7).Media.DownloadByPathAsync("a.mp3", TestContext.Current.CancellationToken);
        using StreamReader reader = new(download.Stream);
        await Assert.ThrowsAsync<IOException>(async () => await reader.ReadToEndAsync(TestContext.Current.CancellationToken));

        recorder.AssertSingle("getStationFileDownload", "GET", "/station/{station_id}/files/download");
    }

    [Fact]
    public async Task ACancellationOfTheCallerIsAnErrorWithOneFixedTypeAsync()
    {
        TaskCompletionSource received = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using FakeHttpHandler stubServer = new(async (_, cancellationToken) =>
        {
            received.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, TimeProvider.System, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        using TelemetryHost host = new(stubServer);
        using CancellationTokenSource caller = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using TelemetryRecorder recorder = new();

        Task call = host.Client.Station(7).Media.ListDirectoriesAsync(cancellationToken: caller.Token);
        await received.Task.WaitAsync(TestContext.Current.CancellationToken);
        await caller.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await call);

        recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate, "System.OperationCanceledException");
    }

    [Fact]
    public async Task AnAddressThatIsOnlyBuiltGivesNoSpanAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("{}"));
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        await host.Client.PublicApi.NowPlaying.GetArtUriAsync(7, TestContext.Current.CancellationToken);

        Assert.Empty(recorder.Spans);
        Assert.Empty(recorder.Measurements);
    }

    [Fact]
    public async Task TheStaticClientIsMeasuredTooAsync()
    {
        using HttpLocalServer server = new(static _ => HttpLocalResponse.Json(RootTestKit.Directories));
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), TelemetryHost.Key, allowInsecureHttp: true);
        IAzuraCastClient client = AzuraCastClient.Create(connection);
        using TelemetryRecorder recorder = new();

        await client.Station(7).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken);

        recorder.AssertSingle(DirectoriesOperation, "GET", DirectoriesTemplate);
    }

    private static IAzuraCastClient CreateLocalClient(TelemetryHost host, HttpLocalServer server)
    {
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), TelemetryHost.Key, allowInsecureHttp: true);
        return host.Factory.Create(connection);
    }
}
