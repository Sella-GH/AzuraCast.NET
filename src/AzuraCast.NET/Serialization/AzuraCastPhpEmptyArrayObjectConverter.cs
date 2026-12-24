using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads PHP's <c language="json">[]</c>, which PHP writes for an empty array that stands for an object, as <see langword="null"/>.
/// </summary>
/// <typeparam name="T">The record the object is read as.</typeparam>
/// <remarks>
/// Everything else is handed to the framework.
/// </remarks>
public sealed class AzuraCastPhpEmptyArrayObjectConverter<T> : JsonConverter<T>
    where T : class
{
    /// <inheritdoc/>
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        return (reader.TokenType is JsonTokenType.StartArray)
            ? ReadEmptyArray(ref reader)
            : JsonSerializer.Deserialize(ref reader, TypeInfo(options));
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        JsonSerializer.Serialize(writer, value, TypeInfo(options));
    }

    private static T? ReadEmptyArray(ref Utf8JsonReader reader)
        => (reader.Read() && reader.TokenType is JsonTokenType.EndArray)
            ? null
            : throw new JsonException("Only an empty array can be read as an empty object.");

    private static JsonTypeInfo<T> TypeInfo(JsonSerializerOptions options)
        => options.GetTypeInfo<T>();
}
