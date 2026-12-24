using System;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace AzuraCast.Api;

/// <summary>
/// Reports the changes of a configuration section to the options monitor, and keeps a failure of the reloaded options inside the reload.
/// </summary>
/// <typeparam name="TOptions">The type of the options that the section holds.</typeparam>
/// <remarks>
/// The options monitor builds the options again in the callback of the change token, so options that a reload makes invalid would throw out of <see cref="Microsoft.Extensions.Configuration.IConfigurationRoot.Reload"/>, or out of the thread of a file watcher.
/// The monitor drops the cached options before it builds them, so the next read builds them again and the call that reads them reports the failure.
/// The callback is registered again before the failure arrives here, so a later change of the section still reaches the monitor.
/// </remarks>
internal sealed class AzuraCastConfigurationChangeTokenSource<TOptions> : IOptionsChangeTokenSource<TOptions>
{
    private readonly ConfigurationChangeTokenSource<TOptions> _inner;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastConfigurationChangeTokenSource{TOptions}"/> class.
    /// </summary>
    /// <param name="name">The name of the options, the name of an instance or <see cref="Microsoft.Extensions.Options.Options.DefaultName"/> for the shared clients.</param>
    /// <param name="configuration">The section that the options are bound from.</param>
    public AzuraCastConfigurationChangeTokenSource(string name, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(configuration);

        _inner = new ConfigurationChangeTokenSource<TOptions>(name, configuration);
    }

    /// <inheritdoc/>
    public string? Name
        => _inner.Name;

    /// <inheritdoc/>
    public IChangeToken GetChangeToken()
        => new AzuraCastGuardedChangeToken(_inner.GetChangeToken());
}
