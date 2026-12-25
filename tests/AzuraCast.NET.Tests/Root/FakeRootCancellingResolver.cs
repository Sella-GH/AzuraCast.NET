using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// Cancels the call while it supplies the connection.
/// </summary>
internal sealed class FakeRootCancellingResolver(CancellationTokenSource cancellation) : IAzuraCastConnectionResolver
{
    public async ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
    {
        await cancellation.CancelAsync();
        cancellationToken.ThrowIfCancellationRequested();
        return new AzuraCastConnection(new Uri(RootTestKit.Address));
    }
}
