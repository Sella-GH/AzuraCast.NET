using System;
using System.Threading;

using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace AzuraCast.Api.Http;

/// <summary>
/// Tells the options monitor of the standard pipeline of an instance that the options of the instance changed, so the pipeline reads its timeouts again.
/// </summary>
/// <remarks>
/// The change comes from the monitor of the options of the instance and not from their change token sources, because the monitor has the new options ready when it reports, while a token may reach this source before the monitor has read them.
/// </remarks>
internal sealed class AzuraCastStandardPipelineChangeTokenSource : IOptionsChangeTokenSource<HttpStandardResilienceOptions>, IDisposable
{
    private readonly string _instanceName;
    private readonly IDisposable? _registration;
    private CancellationTokenSource _changed = new();

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastStandardPipelineChangeTokenSource"/> class.
    /// </summary>
    /// <param name="name">The name of the options of the standard pipeline, as its builder names them.</param>
    /// <param name="instanceName">The name of the instance whose changes the pipeline follows.</param>
    /// <param name="options">The monitor of the named options of the instances.</param>
    public AzuraCastStandardPipelineChangeTokenSource(string name, string instanceName, IOptionsMonitor<AzuraCastClientOptions> options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(instanceName);
        ArgumentNullException.ThrowIfNull(options);

        Name = name;
        _instanceName = instanceName;
        _registration = options.OnChange(OnChanged);
    }

    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public IChangeToken GetChangeToken()
        => new CancellationChangeToken(Volatile.Read(ref _changed).Token);

    /// <inheritdoc/>
    public void Dispose()
    {
        _registration?.Dispose();
        _changed.Dispose();
    }

    private void OnChanged(AzuraCastClientOptions options, string? name)
    {
        if (!string.Equals(name ?? Options.DefaultName, _instanceName, StringComparison.Ordinal))
            return;

        CancellationTokenSource previous = Interlocked.Exchange(ref _changed, new CancellationTokenSource());
#pragma warning disable MA0045 // The monitor of the pipeline options must have read the new options when this method returns (2026-12-13).
        previous.Cancel();
#pragma warning restore MA0045

        // The previous source stays undisposed, because a caller of GetChangeToken may still read its token, and a source without a timer holds nothing to release.
    }
}
