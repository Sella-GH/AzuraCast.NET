using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Returns a task that failed with the given failure, or supplies no connection when there is none.
/// </summary>
internal sealed class FakeRootFailingResolver(Exception? failure) : IAzuraCastConnectionResolver
{
    public async ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
        return (failure is null) ? NullArgument.Of<AzuraCastConnection>() : throw failure;
    }
}
