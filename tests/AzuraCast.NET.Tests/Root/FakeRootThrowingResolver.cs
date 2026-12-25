using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// Throws the given failure before there is a task, as a resolver without <see langword="async"/> does.
/// </summary>
internal sealed class FakeRootThrowingResolver(Exception failure) : IAzuraCastConnectionResolver
{
    public ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
        => throw failure;
}
