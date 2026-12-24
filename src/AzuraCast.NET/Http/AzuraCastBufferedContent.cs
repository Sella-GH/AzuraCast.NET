using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Http;

/// <summary>
/// The content of a file part whose bytes are in memory, which sends the same bytes each time it is copied, so its request can be sent again.
/// </summary>
/// <param name="data">The bytes of the part, which must not change while a request can still read them.</param>
/// <param name="contentType">The media type of the file, or <see langword="null"/> for <c language="text">application/octet-stream</c>.</param>
internal sealed class AzuraCastBufferedContent(ReadOnlyMemory<byte> data, string? contentType) : AzuraCastFileContent(contentType)
{
    /// <inheritdoc/>
    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        => await SerializeToStreamAsync(stream, context, CancellationToken.None).ConfigureAwait(false);

    /// <inheritdoc/>
    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
    {
        long started = StartCopy();
        await stream.WriteAsync(data, cancellationToken).ConfigureAwait(false);
        ReportCopied(data.Length, started);
    }

    /// <inheritdoc/>
    protected override void SerializeToStream(Stream stream, TransportContext? context, CancellationToken cancellationToken)
    {
        long started = StartCopy();
        stream.Write(data.Span);
        ReportCopied(data.Length, started);
    }

    /// <inheritdoc/>
    protected override bool TryComputeLength(out long length)
    {
        length = data.Length;
        return true;
    }
}
