using System;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The station does not support the feature the request needs: AzuraCast's error type <c language="text">StationUnsupportedException</c>.
/// </summary>
public sealed class AzuraCastStationUnsupportedException : AzuraCastApiException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastStationUnsupportedException"/> class.
    /// </summary>
    public AzuraCastStationUnsupportedException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastStationUnsupportedException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastStationUnsupportedException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastStationUnsupportedException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastStationUnsupportedException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastStationUnsupportedException"/> class from what the mapper found out.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastStationUnsupportedException(AzuraCastErrorDetails details)
        : base(details)
    { }
}
