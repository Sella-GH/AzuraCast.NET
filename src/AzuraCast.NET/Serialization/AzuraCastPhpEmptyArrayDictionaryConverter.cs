using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads PHP's <c language="json">[]</c>, which PHP writes for an empty map, as an empty dictionary.
/// </summary>
/// <typeparam name="TValue">The type of the values of the dictionary.</typeparam>
/// <remarks>
/// Everything else is handed to the framework.
/// </remarks>
public sealed class AzuraCastPhpEmptyArrayDictionaryConverter<TValue> : JsonConverter<IReadOnlyDictionary<string, TValue>>
{
    /// <inheritdoc/>
    public override IReadOnlyDictionary<string, TValue>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        return (reader.TokenType is JsonTokenType.StartArray)
            ? ReadEmptyArray(ref reader)
            : JsonSerializer.Deserialize(ref reader, TypeInfo(options));
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, IReadOnlyDictionary<string, TValue> value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        JsonSerializer.Serialize(writer, value, TypeInfo(options));
    }

    private static Dictionary<string, TValue> ReadEmptyArray(ref Utf8JsonReader reader)
        => (reader.Read() && reader.TokenType is JsonTokenType.EndArray)
            ? [with(StringComparer.Ordinal)]
            : throw new JsonException("Only an empty array can be read as an empty dictionary.");

    private static JsonTypeInfo<IReadOnlyDictionary<string, TValue>> TypeInfo(JsonSerializerOptions options)
        => options.GetTypeInfo<IReadOnlyDictionary<string, TValue>>();
}
