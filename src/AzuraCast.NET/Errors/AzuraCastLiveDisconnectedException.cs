using System;
using System.Globalization;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The live feed ended, because the server disconnected the client with a code after which it must not reconnect.
/// </summary>
/// <remarks>
/// Centrifugo's rule is that a client reconnects after a disconnect with a code from 3000 to 3499 or from 4000 to 4499 and stops after every other code, so the watch ends at once with this exception and does not count it against the reconnect attempts of the options.
/// Another disconnect, and one without a code, is a drop that the watch reconnects after, and it ends with an <see cref="AzuraCastTransportException"/> only when the attempts are used up.
/// The message, <see cref="DisconnectReason"/> and <see cref="ToString"/> carry text that the server sent, so treat them as untrusted, and no log record of the library carries them, except the <see cref="Microsoft.Extensions.Logging.LogLevel.Trace"/> record of the frame while <see cref="AzuraCastClientOptions.LogSensitiveData"/>, or <see cref="AzuraCastSharedClientOptions.LogSensitiveData"/> for a shared client, is on.
/// </remarks>
public sealed class AzuraCastLiveDisconnectedException : AzuraCastException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastLiveDisconnectedException"/> class.
    /// </summary>
    public AzuraCastLiveDisconnectedException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastLiveDisconnectedException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastLiveDisconnectedException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastLiveDisconnectedException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastLiveDisconnectedException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Gets the code that the server sent with the disconnect, or <see langword="null"/> for an exception that the watch did not create.
    /// </summary>
    public int? DisconnectCode { get; init; }

    /// <summary>
    /// Gets the reason that the server sent with the disconnect, or <see langword="null"/> when it sent none or the watch did not create the exception.
    /// </summary>
    /// <remarks>
    /// The property keeps the reason as it came, and the message and <see cref="ToString"/> quote it without the host, the query and the API key, cut to 500 characters.
    /// </remarks>
    public string? DisconnectReason { get; init; }

    /// <summary>
    /// Creates the text of the exception: the text of <see cref="AzuraCastException.ToString"/> followed by <see cref="DisconnectCode"/> and <see cref="DisconnectReason"/>.
    /// </summary>
    /// <returns>The text, which holds text of the server and is therefore untrusted.</returns>
    public override string ToString()
        => AzuraCastExceptionText.Append
        (
            base.ToString(),
            (nameof(DisconnectCode), DisconnectCode?.ToString(CultureInfo.InvariantCulture)),
            (nameof(DisconnectReason), (Shown is null) ? DisconnectReason : Shown.DisconnectReason)
        );
}
