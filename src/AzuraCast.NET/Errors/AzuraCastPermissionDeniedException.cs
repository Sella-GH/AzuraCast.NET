using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The caller is logged in but lacks the permission for the request: a 403 of any other error type.
/// </summary>
public sealed class AzuraCastPermissionDeniedException : AzuraCastApiException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastPermissionDeniedException"/> class.
    /// </summary>
    public AzuraCastPermissionDeniedException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastPermissionDeniedException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastPermissionDeniedException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastPermissionDeniedException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastPermissionDeniedException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastPermissionDeniedException"/> class from what the mapper found out.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastPermissionDeniedException(AzuraCastErrorDetails details)
        : base(details)
    { }
}
