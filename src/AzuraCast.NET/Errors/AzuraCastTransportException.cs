using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The call got no complete answer: the connection failed, a timeout elapsed, the resilience pipeline refused the request, as an open circuit breaker does, a stream of the call broke, or the answer passes a limit of the HTTP client, such as <see cref="System.Net.Http.HttpClient.MaxResponseContentBufferSize"/>.
/// </summary>
/// <remarks>
/// The inner exception is the cause.
/// The message names no host, but the inner exception is the framework's, whose message can name the host and port, as "No such host is known" does.
/// Log <see cref="System.Exception.Message"/> where the host must stay out of the log, not <see cref="System.Exception.ToString()"/>.
/// </remarks>
public sealed class AzuraCastTransportException : AzuraCastException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastTransportException"/> class.
    /// </summary>
    public AzuraCastTransportException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastTransportException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastTransportException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastTransportException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastTransportException(string message, Exception? innerException)
        : base(message, innerException)
    { }
}
