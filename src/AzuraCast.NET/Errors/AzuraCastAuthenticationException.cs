using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The server did not accept the caller as logged in: a 401, or a 403 of AzuraCast's error type <c language="text">NotLoggedInException</c>, as for a wrong or revoked API key.
/// </summary>
public sealed class AzuraCastAuthenticationException : AzuraCastApiException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastAuthenticationException"/> class.
    /// </summary>
    public AzuraCastAuthenticationException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastAuthenticationException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastAuthenticationException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastAuthenticationException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastAuthenticationException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastAuthenticationException"/> class from what the mapper found out.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastAuthenticationException(AzuraCastErrorDetails details)
        : base(details)
    { }
}
