using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The server limited the rate of requests, also after the retries of a request that the library sends again: a 429.
/// </summary>
public sealed class AzuraCastRateLimitException : AzuraCastApiException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastRateLimitException"/> class.
    /// </summary>
    public AzuraCastRateLimitException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastRateLimitException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastRateLimitException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastRateLimitException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastRateLimitException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastRateLimitException"/> class from what the mapper found out.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastRateLimitException(AzuraCastErrorDetails details)
        : base(details)
    { }
}
