using System.IO;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A readable stream that cannot seek and reports no length, like a stream from a network or a pipe, so a sender cannot buffer it to learn its size.
/// </summary>
/// <param name="inner">The stream to read from.</param>
internal sealed class FakeHttpForwardOnlyStream(Stream inner) : ReadOnlyStream
{
    public override int Read(byte[] buffer, int offset, int count)
        => inner.Read(buffer, offset, count);
}
