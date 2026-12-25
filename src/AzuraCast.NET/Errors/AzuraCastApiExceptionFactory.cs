using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Creates the subtype of <see cref="AzuraCastApiException"/> that the details select, with every property filled.
/// </summary>
internal static class AzuraCastApiExceptionFactory
{
    /// <summary>
    /// Creates the exception of the details' kind.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastApiException Create(AzuraCastErrorDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);

        return details.Kind switch
        {
            AzuraCastErrorKind.Validation => new AzuraCastValidationException(details),
            AzuraCastErrorKind.Authentication => new AzuraCastAuthenticationException(details),
            AzuraCastErrorKind.PermissionDenied => new AzuraCastPermissionDeniedException(details),
            AzuraCastErrorKind.NotFound => new AzuraCastNotFoundException(details),
            AzuraCastErrorKind.RateLimit => new AzuraCastRateLimitException(details),
            AzuraCastErrorKind.StationUnsupported => new AzuraCastStationUnsupportedException(details),
            AzuraCastErrorKind.Server => new AzuraCastServerException(details),
            AzuraCastErrorKind.Api or _ => new AzuraCastApiException(details)
        };
    }
}
