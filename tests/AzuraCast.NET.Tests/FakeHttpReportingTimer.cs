using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A timer that reports each new due time.
/// </summary>
internal sealed class FakeHttpReportingTimer(ITimer timer, ChannelWriter<TimeSpan> dueTimes) : ITimer
{
    public bool Change(TimeSpan dueTime, TimeSpan period)
    {
        bool changed = timer.Change(dueTime, period);
        dueTimes.TryWrite(dueTime);
        return changed;
    }

    public void Dispose()
        => timer.Dispose();

    public async ValueTask DisposeAsync()
        => await timer.DisposeAsync();
}
