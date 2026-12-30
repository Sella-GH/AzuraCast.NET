using System;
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

    [Theory]
    [InlineData(1, true)]
    [InlineData(ChunkSize, true)]
    [InlineData(3, false)]
    [InlineData(ChunkSize, false)]
    public async Task AFileInOneRequestReportsItsSizeOnceAsync(int length, bool canSeek)
    {
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(length, canSeek);
        FakeHttpUploadProgressRecorder mockProgress = new();

        await UploadAsync(host, file, mockProgress);

        Assert.Equal([length], mockProgress.Values);
        Assert.Single(mockServer.Seen);
    }

    [Theory]
    [InlineData((ChunkSize * 2) + 4, "8,16,20", true)]
    [InlineData((ChunkSize * 2) + 4, "8,16,20", false)]
    [InlineData((ChunkSize * 2) + 1, "8,15,17", true)]
    [InlineData((ChunkSize * 2) + 1, "8,15,17", false)]
    [InlineData(ChunkSize * 2, "8,16", true)]
    [InlineData(ChunkSize * 2, "8,16", false)]
    public async Task AFileInChunksReportsTheConfirmedBytesAndAtLastItsSizeAsync(int length, string values, bool canSeek)
    {
        ArgumentNullException.ThrowIfNull(values);

        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(length, canSeek);
        FakeHttpUploadProgressRecorder mockProgress = new();

        await UploadAsync(host, file, mockProgress);

        Assert.Equal(values, string.Join(',', mockProgress.Values));
    }

    [Theory]
    [InlineData(17, "3")]
    [InlineData(8, "8,12")]
    public async Task AStreamThatStartsInTheMiddleCountsOnlyItsRestAsync(int position, string values)
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        file.Position = position;
        FakeHttpUploadProgressRecorder mockProgress = new();

        await UploadAsync(host, file, mockProgress);

        Assert.Equal(values, string.Join(',', mockProgress.Values));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(0, false)]
    [InlineData(5, true)]
    public async Task AnEmptyRestReportsASingleZeroAsync(int position, bool canSeek)
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = CreateStreamAt(position, canSeek);
        FakeHttpUploadProgressRecorder mockProgress = new();

        await UploadAsync(host, file, mockProgress);

        Assert.Equal([0L], mockProgress.Values);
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
    public async Task AChunkThatIsSentAgainCountsOnceAsync()
    {
        TimeSpan retryAfter = TimeSpan.FromSeconds(7);
        FakeHttpTimerClock stubClock = new();
        int requests = 0;
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(request => (Interlocked.Increment(ref requests) is 2)
            ? FakeHttpHandler.CreateRetryLater(in retryAfter)
            : HttpChunkedUploadTestKit.AnswerChunk(request));

        using HttpTestHost host = new(mockServer, timeProvider: stubClock, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new();

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, file, mockProgress)).AsTask();
        await stubClock.WaitForTimerAsync(retryAfter);
        Assert.Equal([8L], mockProgress.Values);
        stubClock.Advance(retryAfter);

        Assert.Null(await failure);
        Assert.Equal([8L, 16L, 20L], mockProgress.Values);
        Assert.Equal(4, mockServer.Seen.Count);
    }

    [Theory]
    [InlineData(1, "")]
    [InlineData(3, "8,16")]
    public async Task ARefusedChunkNeverReportsTheSizeAsync(int refused, string values)
    {
        int requests = 0;
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(request => (Interlocked.Increment(ref requests) == refused)
            ? FakeHttpHandler.Respond(HttpStatusCode.BadRequest, MediaTypeNames.Text.Plain, "no")
            : HttpChunkedUploadTestKit.AnswerChunk(request));

        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new();

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await UploadAsync(host, file, mockProgress));

        Assert.Equal(values, string.Join(',', mockProgress.Values));
    }

    [Theory]
    [InlineData(5, "")]
    [InlineData(20, "8,16")]
    public async Task AStatusWithoutSuccessNeverReportsTheSizeAsync(int length, string values)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static request => (HttpChunkedUploadTestKit.IsLast(request))
            ? FakeHttpHandler.Json(RecordedKit.RefusedBody)
            : new HttpResponseMessage(HttpStatusCode.OK));

        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(length, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new();

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await UploadAsync(host, file, mockProgress));

        Assert.Equal(values, string.Join(',', mockProgress.Values));
    }

    [Fact]
    public async Task ANoContentAnswerToTheLastChunkNeverReportsTheSizeAsync()
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateNoContentServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new();

        await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await UploadAsync(host, file, mockProgress));

        Assert.Equal([8L, 16L], mockProgress.Values);
    }

    [Fact]
    public async Task ACancellationBetweenChunksReportsOnlyWhatWasConfirmedAsync()
    {
        using CancellationTokenSource cancel = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(40, canSeek: true);
        // A cancellation by the report itself falls between two chunks.
#pragma warning disable MA0045 // A report is synchronous (2026-12-23).
        FakeHttpUploadProgressRecorder mockProgress = new(_ => cancel.Cancel());
#pragma warning restore MA0045

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await UploadWithTokenAsync(host, file, cancel.Token, mockProgress));

        Assert.Equal([8L], mockProgress.Values);
        Assert.Single(mockServer.Seen);
    }

    [Theory]
    [InlineData(LogLevel.Debug)]
    [InlineData(LogLevel.Information)]
    public async Task TheValuesDoNotDependOnTheLogLevelAsync(LogLevel level)
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, minimumLevel: level, uploadChunkSize: ChunkSize);
        await using Stream large = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        await using Stream small = HttpChunkedUploadTestKit.CreateStream(5, canSeek: true);
        FakeHttpUploadProgressRecorder mockProgress = new();

        await UploadAsync(host, large, mockProgress);
        await UploadAsync(host, small, mockProgress);

        Assert.Equal([8L, 16L, 20L, 5L], mockProgress.Values);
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

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task AThrowingProgressObjectChangesNothingAndIsWarnedOfOnceAsync(int kind)
    {
        Exception thrown = CreateFailure(kind);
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

    private static Stream CreateStreamAt(int position, bool canSeek)
    {
        Stream file = HttpChunkedUploadTestKit.CreateStream(position, canSeek);
        if (canSeek)
            file.Position = position;

        return file;
    }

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
