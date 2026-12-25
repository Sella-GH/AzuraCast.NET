using System;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A readable stream whose every read throws the exception it was given.
/// </summary>
/// <param name="toThrow">The exception every read throws.</param>
internal sealed class FakeHttpFailingStream(Exception toThrow) : ReadOnlyStream
{
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        => throw toThrow;

    public override int Read(byte[] buffer, int offset, int count)
        => throw toThrow;
}
