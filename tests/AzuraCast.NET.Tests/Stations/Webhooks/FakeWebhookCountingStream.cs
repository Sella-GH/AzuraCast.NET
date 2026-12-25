using System;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Stations.Webhooks;

/// <summary>
/// A read-only stream that counts the bytes read from it.
/// It gives the bytes of a body and then ends, or without a body zero bytes that never end.
/// It reports that it can seek only when it is given a length, which it reports as its length, and <see cref="ReadOnlyStream.Seek"/> throws either way.
/// </summary>
internal sealed class FakeWebhookCountingStream : ReadOnlyStream
{
    private readonly byte[]? _body;
    private readonly long? _length;
    private long _position;

    public FakeWebhookCountingStream()
    { }

    public FakeWebhookCountingStream(byte[] body)
        => _body = body;

    public FakeWebhookCountingStream(long length)
        => _length = length;

    /// <summary>
    /// Gets the number of bytes read from the stream.
    /// </summary>
    public long BytesRead { get; private set; }

    public override bool CanSeek
        => _length is not null;

    public override long Length
        => _length ?? throw new NotSupportedException();

    public override long Position
    {
        get => _position;
        set => throw new NotSupportedException();
    }

    public override int Read(Span<byte> buffer)
    {
        if (_body is null)
        {
            buffer.Clear();
            BytesRead += buffer.Length;
            return buffer.Length;
        }

        int start = Convert.ToInt32(_position);
        int count = Math.Min(buffer.Length, _body.Length - start);
        _body.AsSpan(start, count).CopyTo(buffer);
        _position += count;
        BytesRead += count;
        return count;
    }

    public override int Read(byte[] buffer, int offset, int count)
        => Read(buffer.AsSpan(offset, count));

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(Read(buffer.Span));
}
