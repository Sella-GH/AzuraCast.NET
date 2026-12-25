using System;
using System.Globalization;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The server answered with an error.
/// </summary>
/// <remarks>
/// This is the base of the exceptions for a status or an AzuraCast error type.
/// </remarks>
public class AzuraCastApiException : AzuraCastException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastApiException"/> class.
    /// </summary>
    public AzuraCastApiException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastApiException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastApiException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastApiException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastApiException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastApiException"/> class from what the mapper found out, with every shared property filled.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastApiException(AzuraCastErrorDetails details)
        : base(details.Message)
    {
        Method = details.Method;
        RequestPath = details.RequestPath;
        StatusCode = details.StatusCode;
        ErrorType = details.ErrorType;
        ErrorCode = details.ErrorCode;
        FormattedMessage = details.FormattedMessage;
        ExtraData = details.ExtraData;
        ContentType = details.ContentType;
        ResponseExcerpt = details.ResponseExcerpt;
        RetryAfter = details.RetryAfter;
        Shown = details.Shown;
    }

    /// <summary>
    /// Gets the wait the server asked for in its <c language="text">Retry-After</c> header, or <see langword="null"/> when it named none.
    /// </summary>
    public TimeSpan? RetryAfter { get; init; }

    /// <summary>
    /// Creates the text of the exception: the text of <see cref="AzuraCastException.ToString"/> followed by <see cref="RetryAfter"/>.
    /// </summary>
    /// <returns>The text, which holds text of the server and is therefore untrusted.</returns>
    public override string ToString()
        => AzuraCastExceptionText.Append(base.ToString(), (nameof(RetryAfter), RetryAfter?.ToString("c", CultureInfo.InvariantCulture)));
}
