using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// Uploads in chunks: which requests go out for a file, what each one carries, what is repeated and how one time budget and the caller's stream are treated.
/// </summary>
public sealed class HttpChunkedUploadTests
{
    private const int ChunkSize = 8;

    [Fact]
    public async Task AnEmptyFileGoesAsOnePlainRequestAsync()
    {
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream([], canSeek: false);

        await UploadAsync(host, file);

        HttpFormBody body = HttpFormBody.Read(Assert.Single(mockServer.Seen));
        Assert.False(body.HasFlowFields);
        Assert.Empty(body.File.Data.ToArray());
        Assert.Equal("Jingles", body.Field("currentDirectory"));
    }

    [Theory]
    [InlineData(ChunkSize + 1, "7,2", true)]
    [InlineData(ChunkSize * 2, "8,8", false)]
    public async Task ALargerFileGoesInChunksThatDescribeItAsync(int length, string sizes, bool canSeek)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        byte[] bytes = HttpChunkedUploadTestKit.CreateBytes(length);
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(bytes, canSeek);

        await UploadAsync(host, file);

        AssertChunks(mockServer.Seen, bytes, [.. sizes.Split(',').Select(static size => int.Parse(size, CultureInfo.InvariantCulture))]);
    }

    [Fact]
    public async Task TwoUploadsCarryDifferentIdentifiersAsync()
    {
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using MemoryStream first = new(HttpChunkedUploadTestKit.CreateBytes(20));
        await using MemoryStream second = new(HttpChunkedUploadTestKit.CreateBytes(20));

        await UploadAsync(host, first);
        await UploadAsync(host, second);

        string?[] identifiers = [.. mockServer.Seen.Select(static request => HttpFormBody.Read(request).Field("flowIdentifier"))];
        Assert.Equal(6, identifiers.Length);
        Assert.Equal(2, identifiers.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public async Task AShortStreamWithoutALengthIsNotSentAgainAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.CreateUnavailable());
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(HttpChunkedUploadTestKit.CreateBytes(3), canSeek: false);

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await UploadAsync(host, file));

        Assert.Single(mockServer.Seen);
    }

    [Fact]
    public async Task TheTimeBudgetCoversTheWaitBeforeARetryAsync()
    {
        TimeSpan retryAfter = TimeSpan.FromSeconds(23);
        FakeHttpTimerClock mockClock = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(_ => FakeHttpHandler.CreateRetryLater(in retryAfter));
        using HttpTestHost host = new(mockServer, timeProvider: mockClock, transferTimeout: TimeSpan.FromSeconds(10), uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(20));

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, file)).AsTask();
        await mockClock.WaitForTimerAsync(retryAfter);
        await HttpTestHost.AssertRunsOutAsync(failure, mockClock, TimeSpan.FromSeconds(10));

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.Single(mockServer.Seen);
    }

    [Fact]
    public async Task TheTimeBudgetCoversTheReadingOfTheCallersStreamAsync()
    {
        FakeTimeProvider mockClock = new(DateTimeOffset.UnixEpoch);
        TaskCompletionSource stalled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, timeProvider: mockClock, transferTimeout: TimeSpan.FromSeconds(10), uploadChunkSize: ChunkSize);
        await using FakeHttpScriptedStream stubFile = new(HttpChunkedUploadTestKit.CreateBytes(40), interruptAfter: 0, step: async token =>
        {
            stalled.TrySetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, mockClock, token);
        });

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, stubFile)).AsTask();
        await stalled.Task.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
        await HttpTestHost.AssertRunsOutAsync(failure, mockClock, TimeSpan.FromSeconds(10));

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Fact]
    public async Task TheCallersCancellationBetweenChunksPassesUnwrappedAsync()
    {
        using CancellationTokenSource cancel = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using FakeHttpHandler mockServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(mockServer, uploadChunkSize: ChunkSize);
        await using FakeHttpScriptedStream mockFile = new(HttpChunkedUploadTestKit.CreateBytes(40), interruptAfter: ChunkSize + 2, step: async token =>
        {
            await cancel.CancelAsync();
            token.ThrowIfCancellationRequested();
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await UploadWithTokenAsync(host, mockFile, cancel.Token));

        Assert.Single(mockServer.Seen);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task AFailingStreamOfTheCallerEndsAsATransportExceptionAsync(int kind)
    {
        Exception cause = kind switch
        {
            0 => new IOException("The disk failed."),
            1 => new ObjectDisposedException("file"),
            _ => new InvalidOperationException("The source failed.")
        };
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, uploadChunkSize: ChunkSize);
        await using FakeHttpScriptedStream mockFile = new(HttpChunkedUploadTestKit.CreateBytes(40), interruptAfter: 0, step: _ => throw cause);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await UploadAsync(host, mockFile));

        HttpRequestException inner = Assert.IsType<HttpRequestException>(exception.InnerException);
        Assert.Same(cause, inner.InnerException);
        Assert.True(mockFile.CanRead);
    }

    [Fact]
    public async Task EveryChunkHasItsOwnUploadEventsAsync()
    {
        using FakeHttpHandler stubServer = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(20));

        await UploadAsync(host, file);

        Assert.Equal(3, LoggingTestKit.WithId(host.Logs, 2402).Count);
        Assert.Equal(["8", "8", "4"], LoggingTestKit.WithId(host.Logs, 2403).Select(static record => LoggingTestKit.State(record, "Bytes")), StringComparer.Ordinal);
    }

    private static void AssertChunks(IReadOnlyList<HttpSeenRequest> requests, byte[] bytes, int[] sizes)
    {
        Assert.Equal(sizes.Length, requests.Count);
        HttpFormBody[] bodies = [.. requests.Select(HttpFormBody.Read)];
        List<byte> sent = [];
        for (int index = 0; index < bodies.Length; index++)
        {
            HttpFormBody body = bodies[index];
            sent.AddRange(body.File.Data.ToArray());
            bool isLast = index == bodies.Length - 1;
            int number = index + 1;
            int total = (isLast) ? number : number + 1;

            Assert.Equal(sizes[index], body.File.Data.Length);
            Assert.Equal(number.ToString(CultureInfo.InvariantCulture), body.Field("flowChunkNumber"));
            Assert.Equal(total.ToString(CultureInfo.InvariantCulture), body.Field("flowTotalChunks"));
            Assert.Equal(sizes[index].ToString(CultureInfo.InvariantCulture), body.Field("flowCurrentChunkSize"));
            Assert.Equal(sent.Count.ToString(CultureInfo.InvariantCulture), body.Field("flowTotalSize"));
            Assert.Equal(bodies[0].Field("flowIdentifier"), body.Field("flowIdentifier"));
            Assert.Equal("a.mp3", body.Field("flowFilename"));
            Assert.Null(body.Field("flowRelativePath"));
            Assert.Equal("Jingles", body.Field("currentDirectory"));
            Assert.Equal("a.mp3", body.File.FileName);
            Assert.Equal(RecordedKit.AudioType, body.File.ContentType);
            Assert.Equal("file", body.File.Name);
        }

        Assert.Equal(32, bodies[0].Field("flowIdentifier")?.Length);
        Assert.Equal(bytes, sent);
    }

    private static async Task UploadAsync(HttpTestHost host, Stream file)
        => await UploadWithTokenAsync(host, file, TestContext.Current.CancellationToken);

    private static async Task UploadWithTokenAsync(HttpTestHost host, Stream file, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithChunkedFile("file", file, "a.mp3", RecordedKit.AudioType).WithText("currentDirectory", "Jingles");

        AzuraCastStatus status = await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, cancellationToken);

        Assert.True(status.Success);
    }
}
