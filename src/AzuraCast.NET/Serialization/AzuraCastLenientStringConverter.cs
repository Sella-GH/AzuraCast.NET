using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads a text that may arrive as a JSON number, and writes it as a text.
/// </summary>
/// <remarks>
/// AzuraCast stores the configuration of a webhook as a client sent it, so a chat ID that another program saved as a number comes back as a number.
/// It also takes the label of a chart value and the custom field of a bulk preview from the key of a PHP array, which turns a key such as <c language="php">'128'</c> into a number.
/// A number keeps the digits that the server wrote.
/// </remarks>
public sealed class AzuraCastLenientStringConverter : JsonConverter<string>
{
    /// <inheritdoc/>
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => JsonElement.ParseValue(ref reader).GetRawText(),
            JsonTokenType.None or JsonTokenType.StartObject or JsonTokenType.EndObject or JsonTokenType.StartArray or JsonTokenType.EndArray or JsonTokenType.PropertyName or JsonTokenType.Comment or JsonTokenType.True or JsonTokenType.False or JsonTokenType.Null or _ => throw new JsonException($"A {reader.TokenType} cannot be read as a text.")
        };
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteStringValue(value);
    }
}
