using System;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api;

/// <summary>
/// Supplies the same connection for every call, for a client made from a connection.
/// </summary>
internal sealed class AzuraCastFixedConnectionResolver : IAzuraCastConnectionResolver
{
    private readonly AzuraCastConnection _connection;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastFixedConnectionResolver"/> class.
    /// </summary>
    /// <param name="connection">The connection of every call.</param>
    public AzuraCastFixedConnectionResolver(AzuraCastConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        _connection = connection;
    }

    /// <inheritdoc/>
    public ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(_connection);
}
