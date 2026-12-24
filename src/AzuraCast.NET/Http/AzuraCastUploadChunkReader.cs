using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Http;

/// <summary>
/// Reads a stream as the chunks of one upload, through one buffer that reads two bytes ahead, so it finds the last chunk of a stream without a known length.
/// </summary>
/// <param name="stream">The readable stream, which is read from its current position and stays open.</param>
/// <param name="chunkSize">The most bytes of one chunk, two or more.</param>
/// <remarks>
/// A chunk has the full size, except the last one and one that is followed by a single byte, which is one byte shorter.
/// The data of a chunk is valid until the next read, which reuses the buffer.
/// The buffer is not rented from a pool, because <see cref="System.Net.Http.HttpClient"/> may still read a request body after its send has ended.
/// </remarks>
internal sealed class AzuraCastUploadChunkReader(Stream stream, int chunkSize)
{
    private const int LookAhead = 2;

    private readonly byte[] _buffer = new byte[chunkSize + LookAhead];
    private readonly string _identifier = Guid.NewGuid().ToString("N");
    private int _number;
    private long _bytesBefore;
    private int _carryStart;
    private int _carried;

    /// <summary>
    /// Reads the next chunk, which the caller asks for only while the chunk before was not the last.
    /// </summary>
    /// <param name="cancellationToken">A token to stop the read.</param>
    /// <returns>The chunk, which is empty only for an empty stream.</returns>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public async Task<AzuraCastUploadChunk> ReadAsync(CancellationToken cancellationToken)
    {
        _buffer.AsSpan(_carryStart, _carried).CopyTo(_buffer);
        Memory<byte> rest = _buffer.AsMemory(_carried);
        int filled = _carried + await stream.ReadAtLeastAsync(rest, rest.Length, throwOnEndOfStream: false, cancellationToken).ConfigureAwait(false);
        bool isLast = filled <= chunkSize;
        int length = Math.Min(filled, chunkSize);
        // AzuraCast 0.24.3 refuses a stored chunk that PHP calls empty, which the single byte "0" is.
        if (filled - length is 1)
            length--;

        _carryStart = length;
        _carried = filled - length;
        _number++;
        AzuraCastUploadChunk chunk = new()
        {
            Identifier = _identifier,
            Number = _number,
            TotalChunks = (isLast) ? _number : _number + 1,
            TotalSize = _bytesBefore + length,
            Data = _buffer.AsMemory(0, length)
        };

        _bytesBefore += length;
        return chunk;
    }
}
