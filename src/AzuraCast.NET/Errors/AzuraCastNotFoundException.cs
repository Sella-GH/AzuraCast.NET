using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The server found nothing at the request's path: a 404.
/// </summary>
public sealed class AzuraCastNotFoundException : AzuraCastApiException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastNotFoundException"/> class.
    /// </summary>
    public AzuraCastNotFoundException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastNotFoundException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastNotFoundException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastNotFoundException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastNotFoundException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastNotFoundException"/> class from what the mapper found out.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastNotFoundException(AzuraCastErrorDetails details)
        : base(details)
    { }
}
