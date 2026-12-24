namespace AzuraCast.Api.Errors;

/// <summary>
/// The subtype of <see cref="AzuraCastApiException"/> that an error answer maps to.
/// </summary>
internal enum AzuraCastErrorKind
{
    /// <summary>
    /// A 4xx or other answer that no subtype covers: <see cref="AzuraCastApiException"/>.
    /// </summary>
    Api,

    /// <summary>
    /// <see cref="AzuraCastValidationException"/>.
    /// </summary>
    Validation,

    /// <summary>
    /// <see cref="AzuraCastAuthenticationException"/>.
    /// </summary>
    Authentication,

    /// <summary>
    /// <see cref="AzuraCastPermissionDeniedException"/>.
    /// </summary>
    PermissionDenied,

    /// <summary>
    /// <see cref="AzuraCastNotFoundException"/>.
    /// </summary>
    NotFound,

    /// <summary>
    /// <see cref="AzuraCastRateLimitException"/>.
    /// </summary>
    RateLimit,

    /// <summary>
    /// <see cref="AzuraCastStationUnsupportedException"/>.
    /// </summary>
    StationUnsupported,

    /// <summary>
    /// <see cref="AzuraCastServerException"/>.
    /// </summary>
    Server
}
