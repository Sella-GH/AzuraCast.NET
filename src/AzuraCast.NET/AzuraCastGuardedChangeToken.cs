using System;

using Microsoft.Extensions.Primitives;

namespace AzuraCast.Api;

/// <summary>
/// A change token that keeps the failure of invalid options inside the callback, so a reload does not throw it.
/// </summary>
/// <param name="inner">The change token of the configuration.</param>
internal sealed class AzuraCastGuardedChangeToken(IChangeToken inner) : IChangeToken
{
    public bool HasChanged
        => inner.HasChanged;

    public bool ActiveChangeCallbacks
        => inner.ActiveChangeCallbacks;

    public IDisposable RegisterChangeCallback(Action<object?> callback, object? state)
    {
        ArgumentNullException.ThrowIfNull(callback);

        return inner.RegisterChangeCallback(registered => Invoke(callback, registered), state);
    }

    private static void Invoke(Action<object?> callback, object? state)
    {
        try
        {
            callback(state);
        }
        catch (Exception exception) when (AzuraCastOptionFailure.IsInvalidInstance(exception))
        {
            // The next read of the options builds them again and reports the failure to the call that reads them.
        }
    }
}
