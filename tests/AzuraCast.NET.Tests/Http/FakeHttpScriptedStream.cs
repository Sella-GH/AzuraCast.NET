using System;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A forward-only stream that serves at most a few bytes for each read, and that runs a step of the test once it has served a number of bytes.
/// </summary>
/// <param name="data">The bytes the stream serves.</param>
/// <param name="maxRead">The most bytes of one read.</param>
/// <param name="interruptAfter">The number of bytes after which each read runs the step first.</param>
/// <param name="step">The step, which may throw, wait or cancel.</param>
internal sealed class FakeHttpScriptedStream(byte[] data, int maxRead = int.MaxValue, int interruptAfter = int.MaxValue, Func<CancellationToken, ValueTask>? step = null) : ReadOnlyStream
{
    private int _served;

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (_served >= interruptAfter && step is not null)
            await step(cancellationToken);

        int limit = Math.Min(Math.Min(buffer.Length, maxRead), data.Length - _served);
        if (_served < interruptAfter)
            limit = Math.Min(limit, interruptAfter - _served);

        data.AsMemory(_served, limit).CopyTo(buffer);
        _served += limit;
        return limit;
    }

    public override int Read(byte[] buffer, int offset, int count)
        => ReadAsync(buffer.AsMemory(offset, count), CancellationToken.None).AsTask().GetAwaiter().GetResult();
}
