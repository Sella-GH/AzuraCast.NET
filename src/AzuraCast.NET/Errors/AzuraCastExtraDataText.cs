using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Turns the supplemental data of an error into texts, one for each entry, and cleans every name and string on the way.
/// </summary>
/// <remarks>
/// A string is cleaned as it was meant, not as JSON escapes it, so an escaped slash or quote cannot hide what the cleaning looks for.
/// </remarks>
internal static class AzuraCastExtraDataText
{
    private const string Unreadable = "(unreadable)";

    /// <summary>
    /// Reads the entries in the order of the data, where a string is its own text and any other value is compact JSON.
    /// </summary>
    /// <param name="extraData">The supplemental data.</param>
    /// <param name="clean">Cleans a name, a string and the finished JSON of a value, such as by removing the secrets of the request.</param>
    /// <returns>The names and the texts, neither shortened.</returns>
    public static IReadOnlyList<KeyValuePair<string, string>> Read(IReadOnlyDictionary<string, JsonElement> extraData, Func<string, string> clean)
    {
        ArgumentNullException.ThrowIfNull(extraData);
        ArgumentNullException.ThrowIfNull(clean);

        List<KeyValuePair<string, string>> entries = [with(extraData.Count)];
        foreach ((string name, JsonElement value) in extraData)
        {
            entries.Add(KeyValuePair.Create(clean(name), Describe(in value, clean)));
        }

        return entries;
    }

    private static string Describe(in JsonElement value, Func<string, string> clean)
    {
        try
        {
            return value.ValueKind switch
            {
                JsonValueKind.Undefined => string.Empty,
                JsonValueKind.String => clean(value.GetString() ?? string.Empty),
                JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null or _ => clean(Write(in value, clean))
            };
        }
        catch (InvalidOperationException)
        {
            // The server decides what it sends, and a string with half a surrogate pair cannot be read.
            return Unreadable;
        }
    }

    private static string Write(in JsonElement value, Func<string, string> clean)
    {
        ArrayBufferWriter<byte> buffer = new();
        // The letters of every language stay readable, such as in a message that the server translated.
        JsonWriterOptions options = new() { Encoder = JavaScriptEncoder.Create(UnicodeRanges.All) };
#pragma warning disable MA0045 // The writer fills a buffer in memory, so its disposal does no input or output (2026-12-25).
        using (Utf8JsonWriter writer = new(buffer, options))
        {
            Copy(writer, in value, clean);
        }
#pragma warning restore MA0045

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }

    private static void Copy(Utf8JsonWriter writer, in JsonElement value, Func<string, string> clean)
    {
        if (value.ValueKind is JsonValueKind.Object)
        {
            writer.WriteStartObject();
            foreach (JsonProperty property in value.EnumerateObject())
            {
                writer.WritePropertyName(clean(property.Name));
                JsonElement member = property.Value;
                Copy(writer, in member, clean);
            }

            writer.WriteEndObject();
        }
        else if (value.ValueKind is JsonValueKind.Array)
        {
            writer.WriteStartArray();
            foreach (JsonElement item in value.EnumerateArray())
            {
                Copy(writer, in item, clean);
            }

            writer.WriteEndArray();
        }
        else if (value.ValueKind is JsonValueKind.String)
        {
            writer.WriteStringValue(clean(value.GetString() ?? string.Empty));
        }
        else
        {
            value.WriteTo(writer);
        }
    }
}
