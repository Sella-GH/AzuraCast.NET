using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A fake clock that tells when the code under test has set a timer, so a test moves the time only after that and gives the same result at any load of the machine.
/// </summary>
internal sealed class FakeHttpTimerClock() : FakeTimeProvider(DateTimeOffset.UnixEpoch)
{
    /// <summary>
    /// The due times in the order of their timers.
    /// A full channel drops the oldest time, so a test that falls this far behind fails at its wait and cannot pass by mistake.
    /// </summary>
    private readonly Channel<TimeSpan> _dueTimes = Channel.CreateBounded<TimeSpan>(new BoundedChannelOptions(capacity: 10_000) { FullMode = BoundedChannelFullMode.DropOldest });

    /// <summary>
    /// Waits until a timer with a due time was set.
    /// </summary>
    /// <param name="dueTime">The due time, which should be one that no other timer of the call has.</param>
    public async Task WaitForTimerAsync(TimeSpan dueTime)
        => _ = await WaitForTimerAsync(candidate => candidate == dueTime);

    /// <summary>
    /// Waits until a timer with a matching due time was set, and fails after a minute of real time without a new timer.
    /// </summary>
    /// <param name="matches">Tells whether a due time is the awaited one.</param>
    /// <returns>The due time.</returns>
    /// <remarks>
    /// Each timer ends one wait only, and a wait passes over every timer that was set before the one it finds.
    /// </remarks>
    public async Task<TimeSpan> WaitForTimerAsync(Func<TimeSpan, bool> matches)
    {
        ArgumentNullException.ThrowIfNull(matches);

        while (true)
        {
            TimeSpan dueTime = await _dueTimes.Reader.ReadAsync(TestContext.Current.CancellationToken).AsTask().WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
            if (matches(dueTime))
                return dueTime;
        }
    }

    /// <summary>
    /// Waits until the code waits for one of the delays that it has logged before.
    /// </summary>
    /// <param name="getDelays">Reads the delays from the log.</param>
    /// <returns>The time until the delay ends, in the whole milliseconds that <see cref="Task.Delay(TimeSpan, TimeProvider)"/> counts.</returns>
    public async Task<TimeSpan> WaitForDelayAsync(Func<IEnumerable<TimeSpan>> getDelays)
        => await WaitForTimerAsync(dueTime => getDelays().Any(delay => TimeSpan.FromMilliseconds(Math.Truncate(delay.TotalMilliseconds)) == dueTime));

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        FakeHttpReportingTimer timer = new(base.CreateTimer(callback, state, dueTime, period), _dueTimes.Writer);
        _dueTimes.Writer.TryWrite(dueTime);
        return timer;
    }
}
