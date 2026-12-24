using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AzuraCast.Api.Http;

/// <summary>
/// Checks a value that goes into a cookie of a request.
/// </summary>
internal static class AzuraCastCookieArgument
{
    private static readonly SearchValues<char> Delimiters = SearchValues.Create("\",;\\");

    /// <summary>
    /// Throws when a value cannot be the value of a cookie, with no message that holds the value.
    /// </summary>
    /// <param name="value">The value of the parameter.</param>
    /// <param name="paramName">The name of the parameter, which the compiler fills in.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="value"/> is empty or holds a character that a cookie value cannot hold.</exception>
    public static void ThrowIfInvalid([NotNull] string? value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
#pragma warning disable S3236 // The name is the parameter of the public method, which the compiler filled in at its call of this method (2026-12-24).
        ArgumentException.ThrowIfNullOrEmpty(value, paramName);
#pragma warning restore S3236
        if (!IsValue(value))
            throw new ArgumentException("The value holds a character that a cookie value cannot hold.", paramName);
    }

    /// <summary>
    /// Tells whether a text can be the value of a cookie: visible ASCII without a quotation mark, a comma, a semicolon and a backslash.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> for a text that is not empty and holds only such characters.</returns>
    public static bool IsValue(ReadOnlySpan<char> value)
        => !value.IsEmpty && value.IndexOfAnyExceptInRange('!', '~') is < 0 && value.IndexOfAny(Delimiters) is < 0;
}
