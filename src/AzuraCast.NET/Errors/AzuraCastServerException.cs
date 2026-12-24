using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The server failed to answer the request: a 5xx that no other type of the tree describes.
/// </summary>
public sealed class AzuraCastServerException : AzuraCastApiException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastServerException"/> class.
    /// </summary>
    public AzuraCastServerException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastServerException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastServerException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastServerException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastServerException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastServerException"/> class from what the mapper found out.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastServerException(AzuraCastErrorDetails details)
        : base(details)
    { }
}
