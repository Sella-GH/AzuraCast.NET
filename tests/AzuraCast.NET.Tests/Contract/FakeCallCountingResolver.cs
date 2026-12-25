using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// A resolver that throws for every call and counts the calls, so a test sees whether a method asked it.
/// </summary>
internal sealed class FakeCallCountingResolver : IAzuraCastConnectionResolver
{
    private int _calls;

    public int Calls
        => Volatile.Read(ref _calls);

    public async ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _calls);
        await Task.CompletedTask;
        throw new InvalidOperationException("The resolver of the test supplies no connection.");
    }
}
