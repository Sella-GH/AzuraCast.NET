using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

using Microsoft.OpenApi;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// One example value with the type of the schema it belongs to.
/// </summary>
internal sealed class SchemaExample(string location, JsonSchemaType? schemaType, JsonNode value)
{
    public string Location { get; } = location;
    public JsonSchemaType? SchemaType { get; } = schemaType;
    public JsonNode Value { get; } = value;

    /// <summary>
    /// Returns whether the JSON kind of the value fits the type of the schema. A schema without a known type accepts every value.
    /// </summary>
    public bool Fits()
    {
        JsonSchemaType allowed = (SchemaType ?? JsonSchemaType.Null) & ~JsonSchemaType.Null;
        return allowed == default
            || Value switch
            {
                JsonObject => allowed.HasFlag(JsonSchemaType.Object),
                JsonArray => allowed.HasFlag(JsonSchemaType.Array),
                JsonValue scalar => FitsScalar(allowed, scalar, SchemaType!.Value.HasFlag(JsonSchemaType.Null)),
                _ => false
            };
    }

    public override string ToString()
        => $"{Location}: {Value.ToJsonString()} for {SchemaType}";

    private static bool FitsScalar(JsonSchemaType allowed, JsonValue scalar, bool nullable)
        => scalar.GetValueKind() switch
        {
            JsonValueKind.String => allowed.HasFlag(JsonSchemaType.String),
            JsonValueKind.True or JsonValueKind.False => allowed.HasFlag(JsonSchemaType.Boolean),
            JsonValueKind.Number => allowed.HasFlag(JsonSchemaType.Number) || (allowed.HasFlag(JsonSchemaType.Integer) && IsWhole(scalar)),
            JsonValueKind.Null => nullable,
            JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array => false,
            _ => false
        };

    private static bool IsWhole(JsonValue number)
        => double.TryParse(number.ToJsonString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed) && Math.Abs(parsed - Math.Floor(parsed)) is < double.Epsilon;
}
