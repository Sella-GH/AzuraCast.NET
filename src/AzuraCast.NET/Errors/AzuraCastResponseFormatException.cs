using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The server answered with a body that is not JSON where JSON is expected, that does not fit the model or that cannot be decompressed or decoded, or without a cookie that the call needs, or the body of a webhook is not the now-playing object.
/// </summary>
/// <remarks>
/// The inner exception is the <see cref="System.Text.Json.JsonException"/> of a body that does not fit, or the exception of the read of a body that cannot be decompressed or decoded, if any.
/// </remarks>
public sealed class AzuraCastResponseFormatException : AzuraCastException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastResponseFormatException"/> class.
    /// </summary>
    public AzuraCastResponseFormatException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastResponseFormatException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastResponseFormatException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastResponseFormatException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastResponseFormatException(string message, Exception? innerException)
        : base(message, innerException)
    { }
}
