using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AzuraCast.Api;

/// <summary>
/// Checks the name of an instance that a public method takes, before the method does anything else.
/// </summary>
internal static class AzuraCastInstanceName
{
    /// <summary>
    /// Throws when a value cannot be the name of an instance.
    /// </summary>
    /// <param name="name">The value of the parameter.</param>
    /// <param name="paramName">The name of the parameter, which the compiler fills in.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="name"/> is empty, white space or contains a colon.</exception>
    public static void ThrowIfInvalid([NotNull] string? name, [CallerArgumentExpression(nameof(name))] string? paramName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, paramName);
        if (name.Contains(':', StringComparison.Ordinal))
            throw new ArgumentException("The instance name must not contain a colon.", paramName);
    }
}
