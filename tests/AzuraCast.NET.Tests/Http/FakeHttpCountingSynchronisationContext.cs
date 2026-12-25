using System.Threading;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A synchronisation context that counts what is posted to it.
/// </summary>
internal sealed class FakeHttpCountingSynchronisationContext : SynchronizationContext
{
    private int _posts;

    public int Posts
        => Volatile.Read(ref _posts);

    public override void Post(SendOrPostCallback d, object? state)
    {
        Interlocked.Increment(ref _posts);
        base.Post(d, state);
    }
}
