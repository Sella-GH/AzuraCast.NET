using System;
using System.Net.Http.Headers;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Reads the wait a server asked for in its <c language="text">Retry-After</c> header.
/// </summary>
internal static class AzuraCastRetryAfter
{
    /// <summary>
    /// Converts the header to a wait, which is never negative.
    /// </summary>
    /// <param name="header">The header, or <see langword="null"/> when the answer had none.</param>
    /// <param name="timeProvider">The clock that turns an HTTP date into a wait.</param>
    /// <returns>The wait, or <see langword="null"/> when the header is missing or holds neither delta seconds nor a date.</returns>
    public static TimeSpan? Read(RetryConditionHeaderValue? header, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);

        TimeSpan? wait = header?.Delta ?? (header?.Date - timeProvider.GetUtcNow());
        return (wait is { } value && value < TimeSpan.Zero) ? TimeSpan.Zero : wait;
    }
}
