using System;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A readable stream that serves what the test writes into it, waits while there is nothing to read, and ends when the test completes it, so a test controls what a live feed sends and when.
/// </summary>
internal sealed class FakeLiveFeedStream : ReadOnlyStream
{
    private readonly Channel<byte[]> _chunks = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(capacity: 256) { FullMode = BoundedChannelFullMode.Wait });
    private byte[] _current = [];
    private int _position;

    /// <summary>
    /// Creates a stream that serves a text and then ends.
    /// </summary>
    public static FakeLiveFeedStream Ending(string text)
    {
        FakeLiveFeedStream stream = new();
        stream.Send(text);
        stream.Complete();
        return stream;
    }

    /// <summary>
    /// Makes the text available to the reader.
    /// </summary>
    public void Send(string text)
    {
        if (!_chunks.Writer.TryWrite(Encoding.UTF8.GetBytes(text)))
            throw new InvalidOperationException("The feed takes no further text, because it has ended or its reader is too far behind.");
    }

    /// <summary>
    /// Ends the stream after the text written so far.
    /// </summary>
    public void Complete()
        => _chunks.Writer.TryComplete();

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        while (_position >= _current.Length)
        {
            if (!await _chunks.Reader.WaitToReadAsync(cancellationToken) || !_chunks.Reader.TryRead(out byte[]? next))
                return 0;

            _current = next;
            _position = 0;
        }

        int count = Math.Min(buffer.Length, _current.Length - _position);
        _current.AsMemory(_position, count).CopyTo(buffer);
        _position += count;
        return count;
    }

    public override int Read(byte[] buffer, int offset, int count)
        => ReadAsync(buffer.AsMemory(offset, count), CancellationToken.None).AsTask().GetAwaiter().GetResult();
}
