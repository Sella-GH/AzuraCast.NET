using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A readable stream whose first read waits for a delay, or for ever when the delay is infinite, until the token of the read is cancelled.
/// </summary>
/// <param name="delay">The time the first read waits, or <see cref="Timeout.InfiniteTimeSpan"/> to wait until cancelled.</param>
/// <param name="data">The bytes the stream serves after the delay.</param>
/// <param name="clock">The clock of the delay, or <see langword="null"/> for the system clock.</param>
internal sealed class FakeHttpSlowStream(TimeSpan delay, byte[] data, TimeProvider? clock = null) : ReadOnlyStream
{
    private readonly MemoryStream _data = new(data);
    private readonly TaskCompletionSource _firstRead = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private bool _waited;

    /// <summary>
    /// Gets a task that completes when the first read has started.
    /// </summary>
    public Task FirstRead
        => _firstRead.Task;

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (!_waited)
        {
            _waited = true;
            _firstRead.TrySetResult();
            await Task.Delay(delay, clock ?? TimeProvider.System, cancellationToken);
        }

        return await _data.ReadAsync(buffer, cancellationToken);
    }

    public override int Read(byte[] buffer, int offset, int count)
        => ReadAsync(buffer.AsMemory(offset, count), CancellationToken.None).AsTask().GetAwaiter().GetResult();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _data.Dispose();

        base.Dispose(disposing);
    }
}
