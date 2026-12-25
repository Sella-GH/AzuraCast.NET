using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads a switch that may arrive as a JSON number or a text, and writes it as <c language="json">true</c> or <c language="json">false</c>.
/// </summary>
/// <remarks>
/// AzuraCast stores the configuration of a webhook as a client sent it, so a switch that another program saved as <c language="json">1</c> or <c language="json">"true"</c> comes back in that form.
/// A number except zero is on, a text is on when it is <c language="text">true</c>, <c language="text">1</c> or starts with <c language="text">y</c>, and every other text is off, as the Discord webhook of AzuraCast reads whole numbers and texts.
/// The RadioReg webhook takes every text except an empty one and <c language="text">0</c> as on, so there a stored <c language="json">"false"</c> is on for the server and off here.
/// </remarks>
public sealed class AzuraCastLenientBooleanConverter : JsonConverter<bool>
{
    /// <inheritdoc/>
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.Number => reader.GetDouble() is not 0,
            JsonTokenType.String => IsOn(reader.GetString()),
            JsonTokenType.None or JsonTokenType.StartObject or JsonTokenType.EndObject or JsonTokenType.StartArray or JsonTokenType.EndArray or JsonTokenType.PropertyName or JsonTokenType.Comment or JsonTokenType.Null or _ => throw new JsonException($"A {reader.TokenType} cannot be read as a switch.")
        };
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteBooleanValue(value);
    }

    private static bool IsOn(string? text)
    {
        string value = text?.Trim() ?? string.Empty;
        return string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) || value is ['y' or 'Y', ..];
    }
}
