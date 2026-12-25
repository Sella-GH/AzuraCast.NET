using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Reads an integer of Unix seconds as a <see cref="System.DateTimeOffset"/> and writes it back as Unix seconds.
/// </summary>
/// <remarks>
/// AzuraCast writes such values as integers, and the document's example of one of them as a string, so a string of digits is read too.
/// </remarks>
public sealed class AzuraCastUnixSecondsConverter : JsonConverter<DateTimeOffset>
{
    private static readonly long MinSeconds = DateTimeOffset.MinValue.ToUnixTimeSeconds();
    private static readonly long MaxSeconds = DateTimeOffset.MaxValue.ToUnixTimeSeconds();

    /// <inheritdoc/>
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        long seconds = ReadSeconds(ref reader);
        return (seconds >= MinSeconds && seconds <= MaxSeconds)
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : throw new JsonException("The number is outside the range of Unix seconds that a DateTimeOffset holds.");
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteNumberValue(value.ToUnixTimeSeconds());
    }

    private static long ReadSeconds(ref Utf8JsonReader reader)
    {
        if (reader.TokenType is JsonTokenType.Number)
        {
            if (reader.TryGetInt64(out long whole))
                return whole;

            try
            {
                return Convert.ToInt64(double.Truncate(reader.GetDouble()), CultureInfo.InvariantCulture);
            }
            catch (OverflowException exception)
            {
                throw new JsonException("The number is outside the range of Unix seconds.", exception);
            }
        }

        return (reader.TokenType is JsonTokenType.String && long.TryParse(reader.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long parsed))
            ? parsed
            : throw new JsonException($"A {reader.TokenType} cannot be read as Unix seconds.");
    }
}
