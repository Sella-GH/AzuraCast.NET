using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Options;

namespace AzuraCast.Api;

/// <summary>
/// Reads the options of the host for a client of a connection or a resolver before it asks the resolver of the caller, so options that turned invalid fail the call.
/// </summary>
/// <remarks>
/// The client context turns the failure into an <see cref="Errors.AzuraCastConnectionException"/>, as it does for an instance whose options turned invalid.
/// </remarks>
internal sealed class AzuraCastSharedOptionsResolver : IAzuraCastConnectionResolver
{
    private readonly IAzuraCastConnectionResolver _inner;
    private readonly IOptionsMonitor<AzuraCastSharedClientOptions> _options;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastSharedOptionsResolver"/> class.
    /// </summary>
    /// <param name="inner">The resolver of the caller.</param>
    /// <param name="options">The monitor of the options of the host.</param>
    public AzuraCastSharedOptionsResolver(IAzuraCastConnectionResolver inner, IOptionsMonitor<AzuraCastSharedClientOptions> options)
    {
        ArgumentNullException.ThrowIfNull(inner);
        ArgumentNullException.ThrowIfNull(options);

        _inner = inner;
        _options = options;
    }

    /// <inheritdoc/>
    public async ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
    {
        _ = _options.CurrentValue;
        return await _inner.ResolveAsync(context, cancellationToken).ConfigureAwait(false);
    }
}
