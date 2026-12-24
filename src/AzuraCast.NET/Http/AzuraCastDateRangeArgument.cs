using System;

namespace AzuraCast.Api.Http;

/// <summary>
/// Checks the range of dates that a query gives, before the method does anything else.
/// </summary>
internal static class AzuraCastDateRangeArgument
{
    /// <summary>
    /// Throws when a range has an end but no start.
    /// </summary>
    /// <param name="start">The start of the range.</param>
    /// <param name="end">The end of the range.</param>
    /// <param name="paramName">The name of the parameter that holds the range.</param>
    /// <exception cref="System.ArgumentException"><paramref name="end"/> has a value and <paramref name="start"/> has none.</exception>
    /// <remarks>
    /// AzuraCast takes the start of today for the missing start and swaps the two when the end is before it, so it would answer what comes after the end.
    /// The list of the listeners ignores such an end and answers who is connected now, and the public schedule ignores it and answers what comes next.
    /// </remarks>
    public static void ThrowIfEndWithoutStart(DateTimeOffset? start, DateTimeOffset? end, string paramName)
    {
        if (start is null && end is not null)
            throw new ArgumentException("The range has an end but no start. Set the start as well.", paramName);
    }
}
