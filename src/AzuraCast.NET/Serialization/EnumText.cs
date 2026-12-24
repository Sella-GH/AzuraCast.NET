using System;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads a text as a value of an enum only when the enum writes that text.
/// </summary>
internal static class EnumText
{
    /// <summary>
    /// Reads the value on which a reader stands as a value of an enum.
    /// </summary>
    /// <remarks>
    /// Metadata that writes the enum as numbers comes from the options of an application without a string converter for enums.
    /// Such a value is read as the framework reads it, so a number comes back and a text is refused instead of being taken for an unknown one.
    /// </remarks>
    /// <typeparam name="TEnum">The enum of the value.</typeparam>
    /// <param name="reader">A reader that stands on the value and stays on it.</param>
    /// <param name="info">The metadata of the enum.</param>
    /// <param name="value">The value, which counts only when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> when the enum has the value, and <see langword="false"/> for a text that it does not write.</returns>
    /// <exception cref="System.Text.Json.JsonException">The value is no text although the enum is written as one, or it is a text and the enum is written as numbers.</exception>
    public static bool TryRead<TEnum>(ref Utf8JsonReader reader, JsonTypeInfo<TEnum> info, out TEnum value)
        where TEnum : struct, Enum
    {
        if (!IsWrittenAsText(info))
        {
            value = JsonSerializer.Deserialize(ref reader, info);
            return true;
        }

        if (reader.TokenType is not JsonTokenType.String)
            throw new JsonException("The value of an enum must be a text.");

        string? text = reader.GetString();
        try
        {
            // The value is read from a copy of the reader, so the reader of the caller stays on the text when the enum refuses it.
            Utf8JsonReader copy = reader;
            value = JsonSerializer.Deserialize(ref copy, info);
        }
        catch (JsonException)
        {
            value = default;
            return false;
        }

        // The enum converter of the framework also reads a number in a text and names with spaces or commas, so only the text that it writes back counts.
        JsonElement written = JsonSerializer.SerializeToElement(value, info);
        return written.ValueKind is JsonValueKind.String && written.ValueEquals(text);
    }

    private static bool IsWrittenAsText<TEnum>(JsonTypeInfo<TEnum> info)
        where TEnum : struct, Enum
    {
        // A value without a name is written as a number by every converter, so the answer comes from one that has a name.
        TEnum[] values = Enum.GetValues<TEnum>();
        return values is [TEnum first, ..] && JsonSerializer.SerializeToElement(first, info).ValueKind is JsonValueKind.String;
    }
}
