using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AzuraCast.Api;

/// <summary>
/// Supplies the connection of an instance registered by name, built from its options once for each change of the options.
/// </summary>
internal sealed class AzuraCastInstanceConnectionResolver : IAzuraCastConnectionResolver
{
    private readonly IOptionsMonitor<AzuraCastClientOptions> _options;
    private readonly string _name;
    private readonly ILogger<AzuraCastInstanceConnectionResolver> _logger;
    private AzuraCastInstanceConnection? _built;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastInstanceConnectionResolver"/> class.
    /// </summary>
    /// <param name="options">The monitor of the named options.</param>
    /// <param name="name">The name of the instance.</param>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    public AzuraCastInstanceConnectionResolver(IOptionsMonitor<AzuraCastClientOptions> options, string name, ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(loggerFactory);

        _options = options;
        _name = name;
        _logger = loggerFactory.CreateLogger<AzuraCastInstanceConnectionResolver>();
    }

    /// <inheritdoc/>
    public ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default)
    {
        AzuraCastClientOptions current = _options.Get(_name);
        AzuraCastInstanceConnection? built = Volatile.Read(ref _built);
        if (built is null || !ReferenceEquals(built.Options, current))
        {
            AzuraCastInstanceConnection? previous = built;
            built = new AzuraCastInstanceConnection(current, current.ToConnection());
            Volatile.Write(ref _built, built);
            if (previous is not null)
                _logger.InstanceOptionsReloaded(_name);
        }

        return ValueTask.FromResult(built.Connection);
    }
}
