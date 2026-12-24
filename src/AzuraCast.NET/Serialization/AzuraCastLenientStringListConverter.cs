using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads a list of texts whose items may arrive as JSON numbers, and writes them as texts.
/// </summary>
/// <remarks>
/// AzuraCast builds the labels of a chart from the keys of a PHP array, which turns a key such as <c language="php">'128'</c> into a number.
/// Each item is read as <see cref="AzuraCastLenientStringConverter"/> reads a single text.
/// </remarks>
public sealed class AzuraCastLenientStringListConverter : JsonConverter<IReadOnlyList<string>>
{
    private static readonly AzuraCastLenientStringConverter ItemConverter = new();

    /// <inheritdoc/>
    public override IReadOnlyList<string>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType is not JsonTokenType.StartArray)
            throw new JsonException("A list of texts must be an array.");

        List<string> values = [];
        while (reader.Read() && reader.TokenType is not JsonTokenType.EndArray)
        {
            values.Add(ItemConverter.Read(ref reader, typeof(string), options)!);
        }

        return values;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, IReadOnlyList<string> value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);

        writer.WriteStartArray();
        foreach (string item in value)
        {
            writer.WriteStringValue(item);
        }

        writer.WriteEndArray();
    }
}
