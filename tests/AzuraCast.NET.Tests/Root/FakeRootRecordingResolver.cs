using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// Supplies a connection that the test can replace, and keeps the context of each call.
/// </summary>
internal sealed class FakeRootRecordingResolver(AzuraCastConnection connection) : IAzuraCastConnectionResolver
{
    private readonly List<AzuraCastCallContext> _contexts = [];
    private readonly Lock _gate = new();

    public AzuraCastConnection Connection { get; set; } = connection;

    public IReadOnlyList<AzuraCastCallContext> Contexts
    {
        get
        {
            lock (_gate)
            {
                return [.. _contexts];
            }
        }
    }

    public ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            _contexts.Add(context);
        }

        return ValueTask.FromResult(Connection);
    }
}
