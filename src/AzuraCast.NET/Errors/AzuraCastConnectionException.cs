using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The library got no connection for a call: the connection resolver failed to supply one, or the options of an instance or of the shared clients are invalid.
/// </summary>
/// <remarks>
/// The inner exception is the failure of the resolver or of the options, or an <see cref="System.InvalidOperationException"/> when the resolver supplied no connection.
/// </remarks>
public sealed class AzuraCastConnectionException : AzuraCastException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastConnectionException"/> class.
    /// </summary>
    public AzuraCastConnectionException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastConnectionException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastConnectionException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastConnectionException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastConnectionException(string message, Exception? innerException)
        : base(message, innerException)
    { }
}
