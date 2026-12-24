using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads a value of an enum, and reads a text that the enum does not have as the default of the enum.
/// </summary>
/// <remarks>
/// AzuraCast stores some settings as a client sent them and treats an unknown value like an empty one.
/// A value that is no text is still refused.
/// With options that write the enum as numbers, the value is read as the framework reads it, so a text is refused.
/// </remarks>
/// <typeparam name="TEnum">The enum of the value.</typeparam>
public sealed class AzuraCastLenientEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    /// <inheritdoc/>
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        bool isKnown = EnumText.TryRead(ref reader, options.GetTypeInfo<TEnum>(), out TEnum value);
        return (isKnown) ? value : default;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(options);

        JsonSerializer.Serialize(writer, value, options.GetTypeInfo<TEnum>());
    }
}
