using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AzuraCast.Api.Errors;

/// <summary>
/// The server rejected the request as invalid: a 400, or AzuraCast's error type <c language="text">ValidationException</c> or <c language="text">NotNormalizableValueException</c>.
/// </summary>
public sealed class AzuraCastValidationException : AzuraCastApiException
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastValidationException"/> class.
    /// </summary>
    public AzuraCastValidationException()
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastValidationException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    public AzuraCastValidationException(string message)
        : base(message)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastValidationException"/> class with a message and the exception that caused it.
    /// </summary>
    /// <param name="message">The message that describes the failure.</param>
    /// <param name="innerException">The exception that caused the failure, or <see langword="null"/>.</param>
    public AzuraCastValidationException(string message, Exception? innerException)
        : base(message, innerException)
    { }

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastValidationException"/> class from what the mapper found out.
    /// </summary>
    /// <param name="details">What the mapper found out about the answer.</param>
    internal AzuraCastValidationException(AzuraCastErrorDetails details)
        : base(details)
        => FieldMessages = (details.ServerMessage is null)
            ? ReadOnlyDictionary<string, IReadOnlyList<string>>.Empty
            : AzuraCastValidationMessages.Parse(details.ServerMessage);

    /// <summary>
    /// Gets the messages of the rejected fields, keyed by the field's name, such as <c language="text">short_name</c>, or empty when the server named no field.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> FieldMessages { get; init; } = ReadOnlyDictionary<string, IReadOnlyList<string>>.Empty;

    /// <summary>
    /// Creates the text of the exception: the text of <see cref="AzuraCastApiException.ToString"/> followed by one line for each field of <see cref="FieldMessages"/>.
    /// </summary>
    /// <returns>The text, which holds text of the server and is therefore untrusted.</returns>
    public override string ToString()
    {
        IReadOnlyDictionary<string, IReadOnlyList<string>> shown = (Shown is null)
            ? FieldMessages
            : Shown.FieldMessages;

        List<KeyValuePair<string, string>> fields = [with(shown.Count)];
        foreach ((string field, IReadOnlyList<string> messages) in shown)
        {
            fields.Add(KeyValuePair.Create(field, string.Join(' ', messages)));
        }

        return AzuraCastExceptionText.AppendEntries(base.ToString(), nameof(FieldMessages), fields);
    }
}
