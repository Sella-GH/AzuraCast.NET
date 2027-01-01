using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The progress of an upload: which values the caller's object receives, when the last one comes and what a failing object changes.
/// </summary>
public sealed class HttpUploadProgressTests
{
    private const int ChunkSize = 8;
    private const int WarningId = 1008;
    private const string FailureText = "SECRET-PROGRESS-FAILURE";

    [Fact]
    public async Task AStreamThatStartsInTheMiddleCountsOnlyItsRestAsync()
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        file.Position = 17;
        FakeHttpUploadProgressRecorder mockProgress = new();

        await UploadAsync(host, file, mockProgress);

        Assert.Equal(3L, Assert.Single(mockProgress.Values));
    }

    [Fact]
    public async Task APositionPastTheEndReportsZeroAsync()
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(3, canSeek: true);
        file.Position = 10;
        FakeHttpUploadProgressRecorder mockProgress = new();

        await UploadAsync(host, file, mockProgress);

        Assert.Equal([0L], mockProgress.Values);
    }

    [Fact]
    public async Task AJsonAnswerReportsTooAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static request => (HttpChunkedUploadTestKit.IsLast(request))
            ? FakeHttpHandler.Json(HttpChunkedUploadTestKit.ImportAnswer)
            : new HttpResponseMessage(HttpStatusCode.OK));

        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new();
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStationBulkMediaImport> request = new(StationsMediaOperations.PostStationBulkMediaUpload);
        request.With("station_id", 1).WithChunkedFile("file", file, "a.csv", progress: mockProgress);

        await host.Sender.SendAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.Equal([8L, 16L, 20L], mockProgress.Values);
    }

    [Fact]
    public async Task AChunkThatIsSentAgainHasTheSameBytesAndCountsOnceAsync()
    {
        TimeSpan retryAfter = TimeSpan.FromSeconds(7);
        FakeHttpTimerClock stubClock = new();
        int requests = 0;
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(request => (Interlocked.Increment(ref requests) is 2)
            ? FakeHttpHandler.CreateRetryLater(in retryAfter)
            : HttpChunkedUploadTestKit.AnswerChunk(request));

        using HttpTestHost host = new(mockServer, timeProvider: stubClock, uploadChunkSize: ChunkSize);
        byte[] bytes = HttpChunkedUploadTestKit.CreateBytes(20);
        await using MemoryStream file = new(bytes);
        FakeHttpUploadProgressRecorder mockProgress = new();

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, file, mockProgress)).AsTask();
        await stubClock.WaitForTimerAsync(retryAfter);
        Assert.Equal([8L], mockProgress.Values);
        stubClock.Advance(retryAfter);

        Assert.Null(await failure);
        Assert.Equal([8L, 16L, 20L], mockProgress.Values);
        Assert.Equal(4, mockServer.Seen.Count);
        HttpFormBody repeated = HttpFormBody.Read(mockServer.Seen[2]);
        Assert.Equal("2", repeated.Field("flowChunkNumber"));
        Assert.Equal(bytes[8..16], repeated.File.Data.ToArray());
    }

    [Fact]
    public async Task AThrowingProgressObjectChangesNothingAndIsWarnedOfOnceAsync()
    {
        Exception thrown = CreateFailure(1);
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new(_ => throw thrown);

        await UploadAsync(host, file, mockProgress);

        Assert.Equal([8L, 16L, 20L], mockProgress.Values);
        Assert.Equal(3, mockServer.Seen.Count);
        FakeLogRecord warning = Assert.Single(LoggingTestKit.WithId(host.Logs, WarningId));
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Equal("UploadProgressFailed", warning.Id.Name);
        Assert.Equal("AzuraCast.Api.Http.AzuraCastUploadProgress", warning.Category);
        Assert.Equal("POST", LoggingTestKit.State(warning, "Method"));
        Assert.Equal("/api/station/1/files/upload", LoggingTestKit.State(warning, "RequestPath"));
        Assert.Equal(thrown.GetType().Name, LoggingTestKit.State(warning, "FailureType"));
        Assert.Null(warning.Exception);
        Assert.DoesNotContain(FailureText, warning.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(warning.StructuredState ?? [], static pair => pair.Value?.Contains(FailureText, StringComparison.Ordinal) is true);
    }

    [Fact]
    public async Task EveryUploadWithAThrowingProgressObjectHasItsOwnWarningAsync()
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream first = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        await using Stream second = HttpChunkedUploadTestKit.CreateStream(5, canSeek: true);
        FakeHttpUploadProgressRecorder stubProgress = new(static _ => throw CreateFailure(0));

        await UploadAsync(host, first, stubProgress);
        await UploadAsync(host, second, stubProgress);

        Assert.Equal(2, LoggingTestKit.WithId(host.Logs, WarningId).Count);
    }

    [Fact]
    public async Task ALogProviderThatThrowsOnTheWarningDoesNotFailTheUploadAsync()
    {
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, configureBuilders: static builders => builders.Client.Services.AddSingleton<ILoggerProvider>(static _ => new FakeLoggingThrowingProvider(WarningId)), uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new(static _ => throw CreateFailure(0));

        await UploadAsync(host, file, mockProgress);

        Assert.Equal([8L, 16L, 20L], mockProgress.Values);
        Assert.Equal(3, mockServer.Seen.Count);
    }

    [Fact]
    public async Task WithoutAProgressObjectTheBuilderHasNoneAsync()
    {
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(3, canSeek: true);
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        Assert.Null(request.UploadProgress);

        request.WithChunkedFile("file", file, "a.mp3");

        Assert.Null(request.UploadProgress);
    }

    private static Exception CreateFailure(int kind)
        => kind switch
        {
            0 => new InvalidOperationException(FailureText),
            1 => new IOException(FailureText),
            _ => new OperationCanceledException(FailureText)
        };

    private static async Task UploadAsync(HttpTestHost host, Stream file, IProgress<long> progress)
        => await UploadWithTokenAsync(host, file, TestContext.Current.CancellationToken, progress);

    private static async Task UploadWithTokenAsync(HttpTestHost host, Stream file, CancellationToken cancellationToken, IProgress<long> progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithChunkedFile("file", file, "a.mp3", progress: progress);

        AzuraCastStatus status = await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, cancellationToken);

        Assert.True(status.Success);
    }
}
