using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Stations.Media;

/// <summary>
/// A write-only stream that counts the bytes written to it and keeps none of them.
/// </summary>
internal sealed class FakeStationMediaUploadCountingStream : Stream
{
    /// <summary>
    /// Gets the number of bytes written to the stream.
    /// </summary>
    public long BytesWritten { get; private set; }

    public override bool CanRead
        => false;

    public override bool CanSeek
        => false;

    public override bool CanWrite
        => true;

    public override long Length
        => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
        => BytesWritten += count;

    public override void Write(ReadOnlySpan<byte> buffer)
        => BytesWritten += buffer.Length;

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        BytesWritten += buffer.Length;
        return ValueTask.CompletedTask;
    }

    public override void Flush()
    { }

    public override int Read(byte[] buffer, int offset, int count)
        => throw new NotSupportedException();

    public override long Seek(long offset, SeekOrigin origin)
        => throw new NotSupportedException();

    public override void SetLength(long value)
        => throw new NotSupportedException();
}
