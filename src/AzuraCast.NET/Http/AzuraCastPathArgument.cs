using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AzuraCast.Api.Http;

/// <summary>
/// Checks a value that a public method puts into the path of a request, before the method does anything else.
/// </summary>
internal static class AzuraCastPathArgument
{
    /// <summary>
    /// Throws when a value is not a path segment that keeps the path of the request.
    /// </summary>
    /// <param name="value">The value of the parameter.</param>
    /// <param name="paramName">The name of the parameter, which the compiler fills in.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="value"/> is empty or a dot segment.</exception>
    public static void ThrowIfInvalid([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Validate(value, paramName);

    /// <summary>
    /// Throws when a value is not a path segment that keeps the path of the request, naming a parameter that the caller chooses.
    /// </summary>
    /// <param name="value">The value of the parameter.</param>
    /// <param name="paramName">The name of the parameter, such as the name that an operation description gives it.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="value"/> is empty or a dot segment.</exception>
    public static void Validate([NotNull] string? value, string? paramName)
    {
#pragma warning disable S3236 // The name is the parameter that the operation description gives, not an expression of the caller (2026-12-13).
        ArgumentException.ThrowIfNullOrEmpty(value, paramName);
#pragma warning restore S3236
        if (IsDotSegment(value))
            throw new ArgumentException("The value must not be a dot segment, because it would change the path of the request.", paramName);
    }

    /// <summary>
    /// Tells whether a path segment is <c language="text">.</c> or <c language="text">..</c>, which a request path resolves to its own or its parent's.
    /// </summary>
    /// <param name="segment">The path segment.</param>
    /// <returns><see langword="true"/> for a dot segment.</returns>
    public static bool IsDotSegment(string segment)
        => string.Equals(segment, ".", StringComparison.Ordinal) || string.Equals(segment, "..", StringComparison.Ordinal);
}
