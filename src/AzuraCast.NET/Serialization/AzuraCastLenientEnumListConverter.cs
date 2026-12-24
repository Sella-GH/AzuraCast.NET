using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads a list of enum values and skips every text that the enum does not have.
/// </summary>
/// <remarks>
/// AzuraCast stores some lists as a client sent them, and PHP writes <c language="json">[""]</c> for an empty list that it builds with <c language="php">explode(',', ...)</c>.
/// A list that holds something other than texts is still refused.
/// With options that write the enum as numbers, the entries are read as the framework reads them, so a text is refused.
/// </remarks>
/// <typeparam name="TEnum">The enum of the values.</typeparam>
public sealed class AzuraCastLenientEnumListConverter<TEnum> : JsonConverter<IReadOnlyList<TEnum>>
    where TEnum : struct, Enum
{
    /// <inheritdoc/>
    public override IReadOnlyList<TEnum>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (reader.TokenType is not JsonTokenType.StartArray)
            throw new JsonException("A list of enum values must be an array.");

        JsonTypeInfo<TEnum> info = options.GetTypeInfo<TEnum>();
        List<TEnum> values = [];
        while (reader.Read() && reader.TokenType is not JsonTokenType.EndArray)
        {
            if (EnumText.TryRead(ref reader, info, out TEnum known))
                values.Add(known);
        }

        return values;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, IReadOnlyList<TEnum> value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(options);

        JsonTypeInfo<TEnum> info = options.GetTypeInfo<TEnum>();
        writer.WriteStartArray();
        foreach (TEnum item in value)
        {
            JsonSerializer.Serialize(writer, item, info);
        }

        writer.WriteEndArray();
    }
}
