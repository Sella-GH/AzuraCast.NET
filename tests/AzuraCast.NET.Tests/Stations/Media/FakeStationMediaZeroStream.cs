using System;

namespace AzuraCast.NET.Tests.Stations.Media;

/// <summary>
/// A readable stream of zero bytes with a fixed length that cannot seek, so a test can send a very large file without holding it.
/// </summary>
internal sealed class FakeStationMediaZeroStream(long length) : ReadOnlyStream
{
    private long _remaining = length;

    public override int Read(byte[] buffer, int offset, int count)
        => Read(buffer.AsSpan(offset, count));

    public override int Read(Span<byte> buffer)
    {
        int count = Convert.ToInt32(Math.Min(buffer.Length, _remaining));
        buffer[..count].Clear();
        _remaining -= count;
        return count;
    }
}
