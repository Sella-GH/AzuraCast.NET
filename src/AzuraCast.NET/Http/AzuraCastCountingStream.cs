using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Http;

/// <summary>
/// A read-only view of a stream that counts the bytes read through it and otherwise behaves like the stream it wraps.
/// </summary>
/// <remarks>
/// The library wraps a stream only while <c language="text">Debug</c> is on, for the byte counts of the events 2401 and 2403.
/// Every read, seek and length member goes to the wrapped stream, so the caller sees the same bytes, the same exceptions and the same cancellation.
/// </remarks>
internal sealed class AzuraCastCountingStream : Stream
{
    private readonly Stream _inner;
    private long _bytesRead;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastCountingStream"/> class.
    /// </summary>
    /// <param name="inner">The readable stream to count, which this stream disposes with itself.</param>
    public AzuraCastCountingStream(Stream inner)
    {
        ArgumentNullException.ThrowIfNull(inner);

        _inner = inner;
    }

    /// <summary>
    /// Gets the number of bytes that were read through this stream.
    /// </summary>
    public long BytesRead
        => Interlocked.Read(ref _bytesRead);

    /// <inheritdoc/>
    public override bool CanRead
        => _inner.CanRead;

    /// <inheritdoc/>
    public override bool CanSeek
        => _inner.CanSeek;

    /// <inheritdoc/>
    public override bool CanWrite
        => false;

    /// <inheritdoc/>
    public override bool CanTimeout
        => _inner.CanTimeout;

    /// <inheritdoc/>
    public override long Length
        => _inner.Length;

    /// <inheritdoc/>
    public override long Position
    {
        get => _inner.Position;
        set => _inner.Position = value;
    }

    /// <inheritdoc/>
    public override int ReadTimeout
    {
        get => _inner.ReadTimeout;
        set => _inner.ReadTimeout = value;
    }

    /// <inheritdoc/>
    public override int Read(byte[] buffer, int offset, int count)
        => Count(_inner.Read(buffer, offset, count));

    /// <inheritdoc/>
    public override int Read(Span<byte> buffer)
        => Count(_inner.Read(buffer));

    /// <inheritdoc/>
    public override int ReadByte()
    {
        int value = _inner.ReadByte();
        if (value is >= 0)
            Count(1);

        return value;
    }

    /// <inheritdoc/>
    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        ValidateBufferArguments(buffer, offset, count);
        return Count(await _inner.ReadAsync(buffer.AsMemory(offset, count), cancellationToken).ConfigureAwait(false));
    }

    /// <inheritdoc/>
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => Count(await _inner.ReadAsync(buffer, cancellationToken).ConfigureAwait(false));

    /// <inheritdoc/>
    public override long Seek(long offset, SeekOrigin origin)
        => _inner.Seek(offset, origin);

    /// <inheritdoc/>
    public override void Flush()
        => _inner.Flush();

    /// <inheritdoc/>
    public override async Task FlushAsync(CancellationToken cancellationToken)
        => await _inner.FlushAsync(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public override void SetLength(long value)
        => throw new NotSupportedException();

    /// <inheritdoc/>
    public override void Write(byte[] buffer, int offset, int count)
        => throw new NotSupportedException();

    /// <inheritdoc/>
    public override async ValueTask DisposeAsync()
    {
        await _inner.DisposeAsync().ConfigureAwait(false);
        await base.DisposeAsync().ConfigureAwait(false);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _inner.Dispose();

        base.Dispose(disposing);
    }

    private int Count(int read)
    {
        if (read is > 0)
            Interlocked.Add(ref _bytesRead, read);

        return read;
    }
}
