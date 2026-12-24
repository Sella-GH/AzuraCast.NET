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
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(length, canSeek);
        HttpUploadProgressRecorder progress = new();

        await UploadAsync(host, file, progress);

        Assert.Equal([length], progress.Values);
        Assert.Single(server.Seen);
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

        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(length, canSeek);
        HttpUploadProgressRecorder progress = new();

        await UploadAsync(host, file, progress);

        Assert.Equal(values, string.Join(',', progress.Values));
    }

    [Theory]
    [InlineData(17, "3")]
    [InlineData(8, "8,12")]
    public async Task AStreamThatStartsInTheMiddleCountsOnlyItsRestAsync(int position, string values)
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        file.Position = position;
        HttpUploadProgressRecorder progress = new();

        await UploadAsync(host, file, progress);

        Assert.Equal(values, string.Join(',', progress.Values));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(0, false)]
    [InlineData(5, true)]
    public async Task AnEmptyRestReportsASingleZeroAsync(int position, bool canSeek)
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(position, canSeek);
        if (canSeek)
            file.Position = position;

        HttpUploadProgressRecorder progress = new();

        await UploadAsync(host, file, progress);

        Assert.Equal([0L], progress.Values);
    }

    [Fact]
    public async Task APositionPastTheEndReportsZeroAsync()
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(3, canSeek: true);
        file.Position = 10;
        HttpUploadProgressRecorder progress = new();

        await UploadAsync(host, file, progress);

        Assert.Equal([0L], progress.Values);
    }

    [Fact]
    public async Task AChunkThatIsSentAgainCountsOnceAsync()
    {
        TimeSpan retryAfter = TimeSpan.FromSeconds(7);
        HttpTimerClock clock = new();
        int requests = 0;
        using HttpFakeHandler server = HttpFakeHandler.Answering(request => (Interlocked.Increment(ref requests) is 2)
            ? HttpFakeHandler.CreateRetryLater(in retryAfter)
            : HttpChunkedUploadTestKit.AnswerChunk(request));

        using HttpTestHost host = new(server, timeProvider: clock, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        HttpUploadProgressRecorder progress = new();

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, file, progress)).AsTask();
        await clock.WaitForTimerAsync(retryAfter);
        Assert.Equal([8L], progress.Values);
        clock.Advance(retryAfter);

        Assert.Null(await failure);
        Assert.Equal([8L, 16L, 20L], progress.Values);
        Assert.Equal(4, server.Seen.Count);
    }

    [Theory]
    [InlineData(1, "")]
    [InlineData(3, "8,16")]
    public async Task ARefusedChunkNeverReportsTheSizeAsync(int refused, string values)
    {
        int requests = 0;
        using HttpFakeHandler server = HttpFakeHandler.Answering(request => (Interlocked.Increment(ref requests) == refused)
            ? HttpFakeHandler.Respond(HttpStatusCode.BadRequest, MediaTypeNames.Text.Plain, "no")
            : HttpChunkedUploadTestKit.AnswerChunk(request));

        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        HttpUploadProgressRecorder progress = new();

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await UploadAsync(host, file, progress));

        Assert.Equal(values, string.Join(',', progress.Values));
    }

    [Theory]
    [InlineData(5, "")]
    [InlineData(20, "8,16")]
    public async Task AStatusWithoutSuccessNeverReportsTheSizeAsync(int length, string values)
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static request => (HttpChunkedUploadTestKit.IsLast(request))
            ? HttpFakeHandler.Json(RecordedKit.RefusedBody)
            : new HttpResponseMessage(HttpStatusCode.OK));

        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(length, canSeek: true);
        HttpUploadProgressRecorder progress = new();

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await UploadAsync(host, file, progress));

        Assert.Equal(values, string.Join(',', progress.Values));
    }

    [Fact]
    public async Task ANoContentAnswerToTheLastChunkNeverReportsTheSizeAsync()
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateNoContentServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        HttpUploadProgressRecorder progress = new();

        await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await UploadAsync(host, file, progress));

        Assert.Equal([8L, 16L], progress.Values);
    }

    [Fact]
    public async Task ACancellationBetweenChunksReportsOnlyWhatWasConfirmedAsync()
    {
        using CancellationTokenSource cancel = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(40, canSeek: true);
        // A cancellation by the report itself falls between two chunks.
#pragma warning disable MA0045 // A report is synchronous (2026-12-23).
        HttpUploadProgressRecorder progress = new(_ => cancel.Cancel());
#pragma warning restore MA0045

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await UploadWithTokenAsync(host, file, progress, cancel.Token));

        Assert.Equal([8L], progress.Values);
        Assert.Single(server.Seen);
    }

    [Theory]
    [InlineData(LogLevel.Debug)]
    [InlineData(LogLevel.Information)]
    public async Task TheValuesDoNotDependOnTheLogLevelAsync(LogLevel level)
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, minimumLevel: level, uploadChunkSize: ChunkSize);
        await using Stream large = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        await using Stream small = HttpChunkedUploadTestKit.CreateStream(5, canSeek: true);
        HttpUploadProgressRecorder progress = new();

        await UploadAsync(host, large, progress);
        await UploadAsync(host, small, progress);

        Assert.Equal([8L, 16L, 20L, 5L], progress.Values);
    }

    [Fact]
    public async Task AJsonAnswerReportsTooAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static request => (HttpChunkedUploadTestKit.IsLast(request))
            ? HttpFakeHandler.Json(HttpChunkedUploadTestKit.ImportAnswer)
            : new HttpResponseMessage(HttpStatusCode.OK));

        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        HttpUploadProgressRecorder progress = new();
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStationBulkMediaImport> request = new(StationsMediaOperations.PostStationBulkMediaUpload);
        request.With("station_id", 1).WithChunkedFile("file", file, "a.csv", progress: progress);

        await host.Sender.SendAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.Equal([8L, 16L, 20L], progress.Values);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task AThrowingProgressObjectChangesNothingAndIsWarnedOfOnceAsync(int kind)
    {
        Exception thrown = CreateFailure(kind);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        HttpUploadProgressRecorder progress = new(_ => throw thrown);

        await UploadAsync(host, file, progress);

        Assert.Equal([8L, 16L, 20L], progress.Values);
        Assert.Equal(3, server.Seen.Count);
        FakeLogRecord warning = Assert.Single(LoggingTestKit.WithId(host.Logs, WarningId));
        Assert.Equal(LogLevel.Warning, warning.Level);
        Assert.Equal("UploadProgressFailed", warning.Id.Name);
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
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream first = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        await using Stream second = HttpChunkedUploadTestKit.CreateStream(5, canSeek: true);
        HttpUploadProgressRecorder progress = new(static _ => throw CreateFailure(0));

        await UploadAsync(host, first, progress);
        await UploadAsync(host, second, progress);

        Assert.Equal(2, LoggingTestKit.WithId(host.Logs, WarningId).Count);
    }

    [Fact]
    public async Task ALogProviderThatThrowsOnTheWarningDoesNotFailTheUploadAsync()
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, configureBuilders: static builders => builders.Client.Services.AddSingleton<ILoggerProvider>(static _ => new LoggingThrowingProvider(WarningId)), uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(20, canSeek: true);
        HttpUploadProgressRecorder progress = new(static _ => throw CreateFailure(0));

        await UploadAsync(host, file, progress);

        Assert.Equal([8L, 16L, 20L], progress.Values);
        Assert.Equal(3, server.Seen.Count);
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
        => await UploadWithTokenAsync(host, file, progress, TestContext.Current.CancellationToken);

    private static async Task UploadWithTokenAsync(HttpTestHost host, Stream file, IProgress<long> progress, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithChunkedFile("file", file, "a.mp3", progress: progress);

        AzuraCastStatus status = await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, cancellationToken);

        Assert.True(status.Success);
    }
}
