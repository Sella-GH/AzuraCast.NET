using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A readable stream that serves its bytes and then waits until the token of the read is cancelled.
/// </summary>
/// <param name="data">The bytes the stream serves before it stalls.</param>
internal sealed class FakeHttpStallingTailStream(byte[] data) : ReadOnlyStream
{
    private readonly MemoryStream _data = new(data);

    /// <summary>
    /// Gives an answer whose body serves its bytes and never ends.
    /// </summary>
    /// <param name="status">The status of the answer.</param>
    /// <param name="contentType">The content type of the answer.</param>
    /// <param name="head">The bytes that the body serves before it stalls.</param>
    public static HttpResponseMessage CreateAnswer(HttpStatusCode status, string contentType, byte[] head)
    {
        HttpResponseMessage response = new(status) { Content = new StreamContent(new FakeHttpStallingTailStream(head)) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        return response;
    }

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        int read = await _data.ReadAsync(buffer, cancellationToken);
        if (read is 0)
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

        return read;
    }

    public override int Read(byte[] buffer, int offset, int count)
        => ReadAsync(buffer.AsMemory(offset, count), CancellationToken.None).AsTask().GetAwaiter().GetResult();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _data.Dispose();

        base.Dispose(disposing);
    }
}
