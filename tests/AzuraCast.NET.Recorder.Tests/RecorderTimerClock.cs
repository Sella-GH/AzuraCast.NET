using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Time.Testing;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// A fake clock that tells when the recorder has set its first timer, so a test moves the time only after that.
/// </summary>
internal sealed class RecorderTimerClock : FakeTimeProvider
{
    private readonly TaskCompletionSource<TimeSpan> _firstTimer = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// Gets the due time of the first timer, once one is set.
    /// </summary>
    public Task<TimeSpan> FirstTimer
        => _firstTimer.Task;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        ITimer timer = base.CreateTimer(callback, state, dueTime, period);
        _firstTimer.TrySetResult(dueTime);
        return timer;
    }
}
