using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Http.Resilience;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// Uploads: a multipart file part that is streamed, never encoded, and leaves the caller's stream open, on a client without the short timeouts.
/// </summary>
public sealed class HttpUploadTests
{
    private static readonly TimeSpan TotalTimeout = TimeSpan.FromSeconds(2);

    [Fact]
    public async Task TheFileIsAMultipartPartWithItsRawBytesAndTheCallersStreamStaysOpenAsync()
    {
        byte[] bytes = [0, 1, 2, 3, 200, 201, 202, 203];
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer);
        await using MemoryStream file = new(bytes);

        await UploadAsync(host, file);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        string body = Encoding.Latin1.GetString(request.Body);
        Assert.StartsWith(MediaTypeNames.Multipart.FormData, request.Header("Content-Type"), StringComparison.Ordinal);
        Assert.Contains("name=file", body, StringComparison.Ordinal);
        Assert.Contains("filename=\"Rock & Roll.mp3\"", body, StringComparison.Ordinal);
        Assert.Contains(Encoding.Latin1.GetString(bytes), body, StringComparison.Ordinal);
        Assert.DoesNotContain(Convert.ToBase64String(bytes), body, StringComparison.Ordinal);
        Assert.True(file.CanRead);
        Assert.Equal(bytes.Length, file.Position);
    }

    [Theory]
    [InlineData("Größe.mp3", "Größe.mp3")]
    [InlineData("日本語😀.mp3", "日本語😀.mp3")]
    [InlineData("""a"b.mp3""", """a\"b.mp3""")]
    [InlineData("""a\ü.mp3""", """a\\ü.mp3""")]
    [InlineData("a\r\nb.mp3", "a%0D%0Ab.mp3")]
    public async Task TheFileNameGoesOutInPlainUtf8WithItsQuotationMarksAndLineBreaksEscapedAsync(string fileName, string sent)
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer);
        await using MemoryStream file = new([1, 2, 3]);

        await UploadAsync(host, file, fileName);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        string body = Encoding.UTF8.GetString(request.Body);
        Assert.Contains($"Content-Disposition: form-data; name=file; filename=\"{sent}\"\r\n", body, StringComparison.Ordinal);
        Assert.DoesNotContain("filename*", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AStreamThatCannotSeekIsStreamedWithoutKnowingItsLengthAsync()
    {
        byte[] bytes = new byte[3 * 1024 * 1024];
        RandomNumberGenerator.Fill(bytes);
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer);
        await using MemoryStream source = new(bytes);
        await using FakeHttpForwardOnlyStream stubFile = new(source);

        await UploadAsync(host, stubFile);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        Assert.Null(request.Header("Content-Length"));
        Assert.True(request.Body.AsSpan().IndexOf(bytes.AsSpan(1000, 4096)) is >= 0);
        Assert.InRange(request.Body.Length, bytes.Length, bytes.Length + 1024);
    }

    [Fact]
    public async Task AnUploadIsNotCutOffByTheShortTimeoutsOfOrdinaryCallsAsync()
    {
        FakeHttpTimerClock mockClock = new();
        TaskCompletionSource arrived = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using FakeHttpHandler stubServer = new(async (request, cancellationToken) => await HoldTheUploadAsync(request, arrived, release.Task, cancellationToken));
        using HttpTestHost host = new(stubServer, ConfigureShortTimeouts, timeProvider: mockClock);
        await using MemoryStream file = new([1, 2, 3]);

        Task upload = Task.Run(async () => await UploadAsync(host, file), TestContext.Current.CancellationToken);
        await arrived.Task.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
        mockClock.Advance(TotalTimeout + TimeSpan.FromSeconds(1));
        await HttpTestHost.AssertStillRunsAsync(upload);
        release.TrySetResult();
        await upload;

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> ordinary = new(PublicApiOperations.GetStatus);
        Task<Exception?> failure = Record.ExceptionAsync(async () => await host.Sender.SendAsync(HttpTestHost.CreateConnection(), ordinary, TestContext.Current.CancellationToken)).AsTask();
        await mockClock.WaitForTimerAsync(TotalTimeout);
        await HttpTestHost.AssertRunsOutAsync(failure, mockClock, TotalTimeout);

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Fact]
    public async Task AFailedUploadKeepsTheCallersStreamOpenAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.BadRequest, MediaTypeNames.Application.Json, """{"code":400,"type":"ValidationException","message":"No.","formatted_message":"No.","extra_data":[],"success":false}""");
        using HttpTestHost host = new(stubServer);
        await using MemoryStream file = new([1, 2, 3]);

        await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await UploadAsync(host, file));

        Assert.True(file.CanRead);
    }

    [Fact]
    public void AStreamThatCannotBeReadIsRejected()
    {
        MemoryStream closed = new();
        closed.Dispose();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => CreateContent(closed, contentType: null));

        Assert.Equal("stream", exception.ParamName);
        Assert.Throws<ArgumentNullException>(static () => CreateContent(NullArgument.Of<Stream>(), contentType: null));
    }

    [Theory]
    [InlineData("not a media type")]
    [InlineData("audio/")]
    [InlineData("")]
    public void AMediaTypeThatIsNotValidIsRejected(string contentType)
    {
        using MemoryStream file = new([1]);

        ArgumentException exception = Assert.Throws<ArgumentException>(() => CreateContent(file, contentType));

        Assert.Equal("contentType", exception.ParamName);
    }

    [Fact]
    public void WithoutAMediaTypeTheFileIsOctetStreamAndItsLengthIsTheRestOfTheStream()
    {
        using MemoryStream file = new([1, 2, 3, 4]);
        file.Position = 1;
        using AzuraCastUploadContent content = new(file, contentType: null);

        Assert.Equal(MediaTypeNames.Application.Octet, content.Headers.ContentType?.MediaType);
        Assert.Equal(3, content.Headers.ContentLength);
    }

    [Fact]
    public void TheContentCanBeCopiedSynchronously()
    {
        byte[] bytes = [5, 6, 7];
        using MemoryStream file = new(bytes);
        using AzuraCastUploadContent content = new(file, RecordedKit.AudioType);
        using MemoryStream target = new();

        content.CopyTo(target, context: null, TestContext.Current.CancellationToken);

        Assert.Equal(bytes, target.ToArray());
        Assert.True(file.CanRead);
    }

    private static void CreateContent(Stream file, string? contentType)
    {
        using AzuraCastUploadContent content = new(file, contentType);
    }

    private static async Task<HttpResponseMessage> HoldTheUploadAsync(HttpSeenRequest request, TaskCompletionSource arrived, Task release, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Post)
            return await FakeHttpHandler.StallAsync(cancellationToken);

        arrived.TrySetResult();
        await release.WaitAsync(cancellationToken);
        return FakeHttpHandler.Json(RecordedKit.StatusBody);
    }

    private static void ConfigureShortTimeouts(HttpStandardResilienceOptions options)
    {
        HttpTestHost.FastRetries(options);
        options.AttemptTimeout.Timeout = TimeSpan.FromMilliseconds(200);
        options.TotalRequestTimeout.Timeout = TotalTimeout;
    }

    private static async Task UploadAsync(HttpTestHost host, Stream file, string fileName = "Rock & Roll.mp3")
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithFile("file", file, fileName, RecordedKit.AudioType);

        AzuraCastStatus status = await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.True(status.Success);
    }
}
