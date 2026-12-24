using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.Testing;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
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

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(ChunkSize, true)]
    [InlineData(0, false)]
    [InlineData(3, false)]
    [InlineData(ChunkSize, false)]
    public async Task AFileOfAtMostOneChunkGoesAsOnePlainRequestAsync(int length, bool canSeek)
    {
        byte[] bytes = HttpChunkedUploadTestKit.CreateBytes(length);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(bytes, canSeek);

        await UploadAsync(host, file);

        HttpFormBody body = HttpFormBody.Read(Assert.Single(server.Seen));
        Assert.False(body.HasFlowFields);
        Assert.Equal(bytes, body.File.Data.ToArray());
        Assert.Equal("Jingles", body.Field("currentDirectory"));
    }

    [Theory]
    [InlineData(ChunkSize + 1, "7,2", true)]
    [InlineData(ChunkSize + 2, "8,2", true)]
    [InlineData(ChunkSize * 2, "8,8", true)]
    [InlineData((ChunkSize * 2) + 1, "8,7,2", true)]
    [InlineData(ChunkSize * 3, "8,8,8", true)]
    [InlineData(ChunkSize + 1, "7,2", false)]
    [InlineData(ChunkSize + 2, "8,2", false)]
    [InlineData(ChunkSize * 2, "8,8", false)]
    [InlineData((ChunkSize * 2) + 1, "8,7,2", false)]
    [InlineData(ChunkSize * 3, "8,8,8", false)]
    public async Task ALargerFileGoesInChunksThatDescribeItAsync(int length, string sizes, bool canSeek)
    {
        ArgumentNullException.ThrowIfNull(sizes);

        byte[] bytes = HttpChunkedUploadTestKit.CreateBytes(length);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(bytes, canSeek);

        await UploadAsync(host, file);

        AssertChunks(server.Seen, bytes, [.. sizes.Split(',').Select(static size => int.Parse(size, CultureInfo.InvariantCulture))]);
    }

    [Fact]
    public async Task TheLastChunkIsNeverTheSingleCharacterThatTheServerReadsAsEmptyAsync()
    {
        byte[] bytes = Encoding.ASCII.GetBytes("abcdefg0");
        byte[] longer = [.. bytes, .. "0"u8];
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(longer);

        await UploadAsync(host, file);

        AssertChunks(server.Seen, longer, [ChunkSize - 1, 2]);
        Assert.Equal("00"u8.ToArray(), HttpFormBody.Read(server.Seen[^1]).File.Data.ToArray());
    }

    [Fact]
    public async Task OnlyTheRestOfAStreamAfterItsPositionIsSentAsync()
    {
        byte[] bytes = HttpChunkedUploadTestKit.CreateBytes(30);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(bytes);
        file.Position = 10;

        await UploadAsync(host, file);

        AssertChunks(server.Seen, bytes[10..], [ChunkSize, ChunkSize, 4]);
        Assert.True(file.CanRead);
        Assert.Equal(bytes.Length, file.Position);
    }

    [Fact]
    public async Task AStreamThatReturnsShortReadsFillsEveryChunkAsync()
    {
        byte[] bytes = HttpChunkedUploadTestKit.CreateBytes(29);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using HttpScriptedStream file = new(bytes, maxRead: 3);

        await UploadAsync(host, file);

        AssertChunks(server.Seen, bytes, [ChunkSize, ChunkSize, ChunkSize, 5]);
    }

    [Fact]
    public async Task TwoUploadsCarryDifferentIdentifiersAsync()
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using MemoryStream first = new(HttpChunkedUploadTestKit.CreateBytes(20));
        await using MemoryStream second = new(HttpChunkedUploadTestKit.CreateBytes(20));

        await UploadAsync(host, first);
        await UploadAsync(host, second);

        string?[] identifiers = [.. server.Seen.Select(static request => HttpFormBody.Read(request).Field("flowIdentifier"))];
        Assert.Equal(6, identifiers.Length);
        Assert.Equal(2, identifiers.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public async Task AChunkBeforeTheLastThatFailsWithAServerErrorIsSentAgainWithTheSameBytesAsync()
    {
        TimeSpan retryAfter = TimeSpan.FromSeconds(7);
        HttpTimerClock clock = new();
        int requests = 0;
        using HttpFakeHandler server = HttpFakeHandler.Answering(request => (Interlocked.Increment(ref requests) is 1)
            ? HttpFakeHandler.CreateRetryLater(in retryAfter)
            : HttpChunkedUploadTestKit.AnswerChunk(request));

        using HttpTestHost host = new(server, timeProvider: clock, uploadChunkSize: ChunkSize);
        byte[] bytes = HttpChunkedUploadTestKit.CreateBytes(20);
        await using MemoryStream file = new(bytes);

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, file)).AsTask();
        await clock.WaitForTimerAsync(retryAfter);
        clock.Advance(retryAfter);
        Assert.Null(await failure);

        Assert.Equal(4, server.Seen.Count);
        HttpFormBody failed = HttpFormBody.Read(server.Seen[0]);
        HttpFormBody repeated = HttpFormBody.Read(server.Seen[1]);
        Assert.Equal(failed.File.Data.ToArray(), repeated.File.Data.ToArray());
        Assert.Equal("1", repeated.Field("flowChunkNumber"));
        AssertChunks([.. server.Seen.Skip(1)], bytes, [ChunkSize, ChunkSize, 4]);
    }

    [Fact]
    public async Task TheLastChunkIsNotSentAgainAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static request => (HttpChunkedUploadTestKit.IsLast(request))
            ? HttpFakeHandler.CreateUnavailable()
            : new HttpResponseMessage(HttpStatusCode.OK));

        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(20));

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await UploadAsync(host, file));

        Assert.Equal(3, server.Seen.Count);
    }

    [Fact]
    public async Task AShortStreamWithoutALengthIsNotSentAgainAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.CreateUnavailable());
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using Stream file = HttpChunkedUploadTestKit.CreateStream(HttpChunkedUploadTestKit.CreateBytes(3), canSeek: false);

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await UploadAsync(host, file));

        Assert.Single(server.Seen);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.RequestEntityTooLarge)]
    [InlineData(HttpStatusCode.Found)]
    public async Task AChunkBeforeTheLastThatIsRefusedThrowsAndNoLaterChunkGoesOutAsync(HttpStatusCode status)
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(status, MediaTypeNames.Text.Html, "<h1>no</h1>");
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(20));

        AzuraCastApiException exception = await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await UploadAsync(host, file));

        Assert.Equal(status, exception.StatusCode);
        Assert.Single(server.Seen);
        Assert.True(file.CanRead);
    }

    [Fact]
    public async Task ANoContentAnswerToTheLastChunkIsNoSuccessOfAStatusAsync()
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateNoContentServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(20));

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await UploadAsync(host, file));

        Assert.Equal(HttpStatusCode.NoContent, exception.StatusCode);
        Assert.Equal(3, server.Seen.Count);
    }

    [Fact]
    public async Task ANoContentAnswerToTheLastChunkIsNoSuccessOfAJsonAnswerAsync()
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateNoContentServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(20));
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStationBulkMediaImport> request = new(StationsMediaOperations.PostStationBulkMediaUpload);
        request.With("station_id", 1).WithChunkedFile("file", file, "a.csv");

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await host.Sender.SendAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.NoContent, exception.StatusCode);
        Assert.Equal(3, server.Seen.Count);
    }

    [Fact]
    public async Task OneTimeBudgetCoversEveryChunkAsync()
    {
        FakeTimeProvider clock = new(DateTimeOffset.UnixEpoch);
        using HttpFakeHandler server = new((request, cancellationToken) =>
        {
            clock.Advance(TimeSpan.FromSeconds(25));
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(HttpChunkedUploadTestKit.AnswerChunk(request));
        });
        using HttpTestHost host = new(server, timeProvider: clock, transferTimeout: TimeSpan.FromSeconds(60), minimumLevel: LogLevel.Debug, uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(40));

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await UploadAsync(host, file));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.Equal(3, server.Seen.Count);
        FakeLogRecord elapsed = Assert.Single(LoggingTestKit.WithId(host.Logs, 2204));
        Assert.Equal(AzuraCastTimeoutNames.Transfer, LoggingTestKit.State(elapsed, "TimeoutName"));
    }

    [Fact]
    public async Task TheTimeBudgetCoversTheWaitBeforeARetryAsync()
    {
        TimeSpan retryAfter = TimeSpan.FromSeconds(23);
        HttpTimerClock clock = new();
        using HttpFakeHandler server = HttpFakeHandler.Answering(_ => HttpFakeHandler.CreateRetryLater(in retryAfter));
        using HttpTestHost host = new(server, timeProvider: clock, transferTimeout: TimeSpan.FromSeconds(10), uploadChunkSize: ChunkSize);
        await using MemoryStream file = new(HttpChunkedUploadTestKit.CreateBytes(20));

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, file)).AsTask();
        await clock.WaitForTimerAsync(retryAfter);
        await HttpTestHost.AssertRunsOutAsync(failure, clock, TimeSpan.FromSeconds(10));

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.Single(server.Seen);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(ChunkSize + 4)]
    public async Task TheTimeBudgetCoversTheReadingOfTheCallersStreamAsync(int stallAfter)
    {
        FakeTimeProvider clock = new(DateTimeOffset.UnixEpoch);
        TaskCompletionSource stalled = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, timeProvider: clock, transferTimeout: TimeSpan.FromSeconds(10), uploadChunkSize: ChunkSize);
        await using HttpScriptedStream file = new(HttpChunkedUploadTestKit.CreateBytes(40), interruptAfter: stallAfter, step: async token =>
        {
            stalled.TrySetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, clock, token);
        });

        Task<Exception?> failure = Record.ExceptionAsync(async () => await UploadAsync(host, file)).AsTask();
        await stalled.Task.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
        await HttpTestHost.AssertRunsOutAsync(failure, clock, TimeSpan.FromSeconds(10));

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Fact]
    public async Task TheCallersCancellationBetweenChunksPassesUnwrappedAsync()
    {
        using CancellationTokenSource cancel = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using HttpScriptedStream file = new(HttpChunkedUploadTestKit.CreateBytes(40), interruptAfter: ChunkSize + 2, step: async token =>
        {
            await cancel.CancelAsync();
            token.ThrowIfCancellationRequested();
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await UploadWithTokenAsync(host, file, cancel.Token));

        Assert.Single(server.Seen);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(0, ChunkSize + 4)]
    [InlineData(1, ChunkSize + 4)]
    [InlineData(2, ChunkSize + 4)]
    public async Task AFailingStreamOfTheCallerEndsAsATransportExceptionAsync(int kind, int failAfter)
    {
        Exception cause = kind switch
        {
            0 => new IOException("The disk failed."),
            1 => new ObjectDisposedException("file"),
            _ => new InvalidOperationException("The source failed.")
        };
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, uploadChunkSize: ChunkSize);
        await using HttpScriptedStream file = new(HttpChunkedUploadTestKit.CreateBytes(40), interruptAfter: failAfter, step: _ => throw cause);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await UploadAsync(host, file));

        HttpRequestException inner = Assert.IsType<HttpRequestException>(exception.InnerException);
        Assert.Same(cause, inner.InnerException);
        Assert.True(file.CanRead);
    }

    [Fact]
    public async Task EveryChunkHasItsOwnUploadEventsAsync()
    {
        using HttpFakeHandler server = HttpChunkedUploadTestKit.CreateFlowServer();
        using HttpTestHost host = new(server, minimumLevel: LogLevel.Debug, uploadChunkSize: ChunkSize);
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
