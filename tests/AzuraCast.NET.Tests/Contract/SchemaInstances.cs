using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

using Microsoft.OpenApi;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Builds a JSON value that fits a schema of the document, from the examples of the document where they fit and from the type of the schema otherwise.
/// </summary>
internal static class SchemaInstances
{
    private const int MaxDepth = 6;

    /// <summary>
    /// Builds an instance of a schema. With <paramref name="nullsWherePossible"/>, every property that may be null is null.
    /// </summary>
    public static JsonNode? Build(IOpenApiSchema schema, bool nullsWherePossible)
    {
        ArgumentNullException.ThrowIfNull(schema);

        return Build(schema, nullsWherePossible, 0);
    }

    /// <summary>
    /// The names of the properties of a schema, flattened through <c language="text">allOf</c>, <c language="text">oneOf</c>, <c language="text">anyOf</c> and the members of a discriminator.
    /// </summary>
    public static HashSet<string> PropertyNames(IOpenApiSchema schema)
    {
        ArgumentNullException.ThrowIfNull(schema);

        HashSet<string> names = [with(StringComparer.Ordinal)];
        Collect(schema, names, [with(ReferenceEqualityComparer.Instance)]);
        return names;
    }

    /// <summary>
    /// Whether the schema allows null.
    /// </summary>
    public static bool IsNullable(IOpenApiSchema schema)
        => (schema.Type is { } type && type.HasFlag(JsonSchemaType.Null))
            || Alternatives(schema).Any(static member => member.Type is JsonSchemaType.Null);

    /// <summary>
    /// Moves every property of one built object into another.
    /// </summary>
    public static void MergeInto(JsonObject target, JsonObject part)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(part);

        foreach ((string name, JsonNode? value) in part.ToList())
        {
            part.Remove(name);
            target[name] = value;
        }
    }

    private static IEnumerable<IOpenApiSchema> Alternatives(IOpenApiSchema schema)
        => (schema.OneOf ?? []).Concat(schema.AnyOf ?? []);

    private static void Collect(IOpenApiSchema schema, HashSet<string> names, HashSet<IOpenApiSchema> visited)
    {
        if (!visited.Add(schema))
            return;

        names.UnionWith(schema.Properties?.Keys ?? []);
        foreach (IOpenApiSchema member in schema.AllOf ?? [])
        {
            Collect(member, names, visited);
        }

        foreach (IOpenApiSchema member in Alternatives(schema))
        {
            Collect(member, names, visited);
        }

        if (schema.Discriminator is null)
            return;

        names.Add(schema.Discriminator.PropertyName!);
        foreach (IOpenApiSchema derived in schema.Discriminator.Mapping?.Values ?? [])
        {
            Collect(derived, names, visited);
        }
    }

    private static JsonNode? Build(IOpenApiSchema schema, bool nulls, int depth, bool isBaseOfDerived = false)
    {
        // Only a reference to a component counts as a level, so that a recursive schema ends and a deeply nested inline one does not.
        depth += (schema is OpenApiSchemaReference) ? 1 : 0;

        if (depth is > MaxDepth)
            return (IsNullable(schema)) ? null : new JsonObject();

        if (schema.Enum is { Count: > 0 })
            return schema.Enum[0]?.DeepClone();

        if (!isBaseOfDerived && schema.Discriminator?.Mapping is { Count: > 0 } mapping)
        {
            (string wire, OpenApiSchemaReference derived) = mapping.OrderBy(static entry => entry.Key, StringComparer.Ordinal).First();
            JsonObject result = Build(derived, nulls, depth) as JsonObject ?? [];
            result[schema.Discriminator.PropertyName!] = wire;
            return result;
        }

        // A reference to an enum that has a description of its own stands in an allOf of one member, which is no object to merge.
        if (schema.AllOf is [{ Enum.Count: > 0 } value])
            return Build(value, nulls, depth);

        if (schema.AllOf is { Count: > 0 } allOf)
        {
            JsonObject merged = [];
            foreach (JsonObject part in allOf.Select(member => Build(member, nulls, depth, isBaseOfDerived: true)).OfType<JsonObject>())
            {
                MergeInto(merged, part);
            }

            return Merge(merged, schema, nulls, depth);
        }

        IList<IOpenApiSchema> alternatives = [.. Alternatives(schema)];
        if (alternatives.Count is > 0)
        {
            IOpenApiSchema? first = alternatives.FirstOrDefault(static member => member.Type is not JsonSchemaType.Null);
            return (first is null) ? null : Build(first, nulls, depth);
        }

        JsonSchemaType type = (schema.Type ?? default) & ~JsonSchemaType.Null;
        bool isObject = schema.Properties is { Count: > 0 } || type is JsonSchemaType.Object;
        JsonNode? item = (type is JsonSchemaType.Array && schema.Items is not null)
            ? Build(schema.Items, nulls, depth)
            : null;

        return (isObject, type) switch
        {
            (true, _) => Merge([], schema, nulls, depth),
            (_, JsonSchemaType.Array) => new JsonArray(item),
            _ => Scalar(schema, type)
        };
    }

    private static JsonObject Merge(JsonObject target, IOpenApiSchema schema, bool nulls, int depth)
    {
        foreach ((string name, IOpenApiSchema property) in schema.Properties ?? new Dictionary<string, IOpenApiSchema>(StringComparer.Ordinal))
        {
            target[name] = (nulls && IsNullable(property)) ? null : Build(property, nulls, depth);
        }

        if (schema.AdditionalProperties is { } additional && (schema.Properties is not { Count: > 0 }))
            target["key"] = Build(additional, nulls, depth);

        return target;
    }

    private static JsonNode? Scalar(IOpenApiSchema schema, JsonSchemaType type)
    {
#pragma warning disable CS0618 // The document is OpenAPI 3.0, whose example keyword the reader keeps in Example (2026-12-11).
        JsonNode? example = schema.Example;
#pragma warning restore CS0618
        JsonNode? fitting = (example is JsonValue && new SchemaExample(string.Empty, schema.Type, example).Fits())
            ? example.DeepClone()
            : null;

        return fitting ?? ScalarOfType(schema, type);
    }

    private static JsonNode ScalarOfType(IOpenApiSchema schema, JsonSchemaType type)
    {
        return type switch
        {
            JsonSchemaType.Integer => 1,
            JsonSchemaType.Number => 1.5,
            JsonSchemaType.Boolean => true,
            JsonSchemaType.String => (string.Equals(schema.Format, "date-time", StringComparison.Ordinal))
                ? "2025-01-02T03:04:05+00:00"
                : "text",
            JsonSchemaType.Null or JsonSchemaType.Object or JsonSchemaType.Array => new JsonObject(),
            _ => new JsonObject()
        };
    }
}
