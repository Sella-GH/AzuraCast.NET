using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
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
    public async Task ABatchCallWhoseAnswerReportsASuccessHasNoErrorAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("""{"success":true,"errors":[],"files":[],"directories":[],"record":null}"""));
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();
        AzuraCastStationFileBatchUpdateRequest request = new() { Do = AzuraCastStationFileBatchAction.Delete };

        await host.Client.Station(7).Media.RunBatchAsync(request, TestContext.Current.CancellationToken);

        recorder.AssertSingle("putStationFileBatchAction", "PUT", "/station/{station_id}/files/batch", errorType: null);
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

    [Fact]
    public async Task ACallWithoutAResultGivesOneSpanAsync()
    {
        const string ErrorType = "AzuraCast.Api.Errors.AzuraCastPermissionDeniedException";
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.Forbidden, MediaTypeNames.Application.Json, "{}");
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        AzuraCastClientContext context = Assert.IsType<AzuraCastApiClient>(host.Client).Context;
        AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastNoContent> description = HttpTestDescriptions.Describe<AzuraCastNoContent>("flow", HttpMethod.Post, "/flow", AzuraCastResponseKind.None);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNoContent> request = new(description);

        Exception? exception = await Record.ExceptionAsync(async () => await context.SendNoContentAsync(station: null, request, TestContext.Current.CancellationToken));

        Assert.Equal(ErrorType, exception?.GetType().FullName);
        recorder.AssertSingle("flow", "POST", "/flow", ErrorType);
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

    private static IAzuraCastClient CreateLocalClient(TelemetryHost host, HttpLocalServer server)
    {
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), TelemetryHost.Key, allowInsecureHttp: true);
        return host.Factory.Create(connection);
    }
}
