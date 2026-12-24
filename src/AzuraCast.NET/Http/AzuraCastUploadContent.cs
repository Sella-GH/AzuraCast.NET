using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Http;

/// <summary>
/// The content of a file part of an upload: it copies the caller's stream to the request without buffering it, and leaves the stream open when the request is disposed.
/// </summary>
/// <remarks>
/// <see cref="System.Net.Http.StreamContent"/> disposes its stream, which would close the stream that belongs to the caller.
/// </remarks>
internal sealed class AzuraCastUploadContent : AzuraCastFileContent
{
    internal const string UnreadableStreamMessage = "The stream to upload must be readable.";

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "The stream belongs to the caller of the upload, who keeps it open (2026-12-13).")]
    private readonly Stream _stream;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "The counter wraps the caller's stream, which stays open, so the counter is never disposed (2026-12-16).")]
    private AzuraCastCountingStream? _counter;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastUploadContent"/> class.
    /// </summary>
    /// <param name="stream">The readable stream to send from its current position, which the caller keeps.</param>
    /// <param name="contentType">The media type of the file, or <see langword="null"/> for <c language="text">application/octet-stream</c>.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="stream"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The stream is not readable, or the media type is not valid.</exception>
    public AzuraCastUploadContent(Stream stream, string? contentType)
        : base(contentType)
    {
        ArgumentNullException.ThrowIfNull(stream);
        if (!stream.CanRead)
            throw new ArgumentException(UnreadableStreamMessage, nameof(stream));

        _stream = stream;
    }

    /// <inheritdoc/>
    public override void ReportSent(TimeProvider clock, Action<long, TimeSpan> sent)
    {
        base.ReportSent(clock, sent);
        _counter = new AzuraCastCountingStream(_stream);
    }

    /// <inheritdoc/>
    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        => await SerializeToStreamAsync(stream, context, CancellationToken.None).ConfigureAwait(false);

    /// <inheritdoc/>
    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context, CancellationToken cancellationToken)
    {
        long started = StartCopy();
        await (_counter ?? _stream).CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
        ReportCopied(_counter?.BytesRead ?? 0, started);
    }

    /// <inheritdoc/>
    protected override void SerializeToStream(Stream stream, TransportContext? context, CancellationToken cancellationToken)
    {
        long started = StartCopy();
        (_counter ?? _stream).CopyTo(stream);
        ReportCopied(_counter?.BytesRead ?? 0, started);
    }

    /// <inheritdoc/>
    protected override bool TryComputeLength(out long length)
    {
        length = (_stream.CanSeek) ? Math.Max(0, _stream.Length - _stream.Position) : 0;

        return _stream.CanSeek;
    }
}
