using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

using Microsoft.OpenApi;

using Xunit;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// The models against the document: every response model reads what the document describes, and every request model writes only what its schema has.
/// </summary>
public sealed class ModelContractTests
{
    private const string SchemaPrefix = "schema:";
    private const string CompositePrefix = "composite:";
    private const string RequestPrefix = "request:";
    private const string RequestPartPrefix = "request-part:";
    private const string RequestInlinePrefix = "request-inline:";
    private const string InlinePrefix = "inline:";
    private const string InlineRequestSuffix = ":True";

    public static TheoryData<string> ResponseKeys()
        => [.. SchemaTypes.Records.Keys.Where(IsResponseKey).Order(StringComparer.Ordinal)];

    public static TheoryData<string> RequestKeys()
        => [.. SchemaTypes.Records.Keys.Where(IsRequestKey).Order(StringComparer.Ordinal)];

    [Fact]
    public void EveryKeyOfTheContractMapIsReadByATheory()
    {
        string[] unread = [.. SchemaTypes.Records.Keys.Where(static key => IsResponseKey(key) == IsRequestKey(key)).Order(StringComparer.Ordinal)];

        Assert.Empty(unread);
    }

    [Theory]
    [MemberData(nameof(ResponseKeys))]
    public async Task AResponseModelReadsAnInstanceBuiltFromTheExamplesAsync(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        JsonNode? instance = await InstanceOfAsync(key, nullsWherePossible: false);

        Assert.NotNull(JsonSerializer.Deserialize(instance!.ToJsonString(), SchemaTypes.Records[key]));
    }

    [Theory]
    [MemberData(nameof(ResponseKeys))]
    public async Task AResponseModelReadsAnInstanceWhoseNullableValuesAreNullAsync(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        JsonNode? instance = await InstanceOfAsync(key, nullsWherePossible: true);

        Assert.NotNull(JsonSerializer.Deserialize(instance!.ToJsonString(), SchemaTypes.Records[key]));
    }

    [Theory]
    [MemberData(nameof(RequestKeys))]
    public async Task ARequestModelWritesOnlyPropertiesOfItsSchemaAsync(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        IOpenApiSchema schema = SchemaOf(document, key);
        JsonTypeInfo info = SchemaTypes.Records[key];

        object? request = JsonSerializer.Deserialize(SchemaInstances.Build(schema, nullsWherePossible: false)!.ToJsonString(), info);
        JsonObject written = JsonNode.Parse(JsonSerializer.Serialize(request, info))!.AsObject();

        string[] unknown = [.. written.Select(static entry => entry.Key).Except(SchemaInstances.PropertyNames(schema), StringComparer.Ordinal)];
        Assert.Empty(unknown);
        Assert.NotEmpty(written);
    }

    private static async Task<JsonNode?> InstanceOfAsync(string key, bool nullsWherePossible)
    {
        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        IDictionary<string, IOpenApiSchema> schemas = document.Components!.Schemas!;
        if (key.StartsWith(SchemaPrefix, StringComparison.Ordinal))
            return SchemaInstances.Build(schemas[key[SchemaPrefix.Length..]], nullsWherePossible);

        if (key.StartsWith(InlinePrefix, StringComparison.Ordinal))
            return SchemaInstances.Build(SchemaOf(document, key), nullsWherePossible);

        JsonObject merged = [];
        foreach (JsonObject part in key[CompositePrefix.Length..].Split('+').Select(member => SchemaInstances.Build(schemas[member], nullsWherePossible)).OfType<JsonObject>())
        {
            SchemaInstances.MergeInto(merged, part);
        }

        return merged;
    }

    private static bool IsResponseKey(string key)
        => key.StartsWith(SchemaPrefix, StringComparison.Ordinal)
            || key.StartsWith(CompositePrefix, StringComparison.Ordinal)
            || (key.StartsWith(InlinePrefix, StringComparison.Ordinal) && !key.EndsWith(InlineRequestSuffix, StringComparison.Ordinal));

    private static bool IsRequestKey(string key)
        => key.StartsWith(RequestPrefix, StringComparison.Ordinal)
            || key.StartsWith(RequestPartPrefix, StringComparison.Ordinal)
            || key.StartsWith(RequestInlinePrefix, StringComparison.Ordinal)
            || (key.StartsWith(InlinePrefix, StringComparison.Ordinal) && key.EndsWith(InlineRequestSuffix, StringComparison.Ordinal));

    private static IOpenApiSchema SchemaOf(OpenApiDocument document, string key)
    {
        IDictionary<string, IOpenApiSchema> schemas = document.Components!.Schemas!;
        if (key.StartsWith(RequestInlinePrefix, StringComparison.Ordinal))
        {
            string operationId = key[RequestInlinePrefix.Length..];
            OpenApiOperation operation = OpenApiOperations.List(document).Single(entry => string.Equals(entry.Operation.OperationId, operationId, StringComparison.Ordinal)).Operation;
            return operation.RequestBody!.Content!.First(static media => media.Key.Contains("json", StringComparison.OrdinalIgnoreCase) && media.Value.Schema is not null).Value.Schema!;
        }

        if (!key.StartsWith(InlinePrefix, StringComparison.Ordinal))
            return schemas[key.Split(':')[1]];

        // The key is inline:<schema>.<property>[.<property>...]:<is request>, and an array property stands for its entries.
        string[] path = key.Split(':')[1].Split('.');
        IOpenApiSchema current = schemas[path[0]];
        foreach (string property in path.Skip(1))
        {
            current = PropertyOf(current, property);
            if (current.Items is { } items)
                current = items;
        }

        return current;
    }

    private static IOpenApiSchema PropertyOf(IOpenApiSchema schema, string name)
        => FindProperty(schema, name) ?? throw new KeyNotFoundException($"The schema has no property {name}.");

    private static IOpenApiSchema? FindProperty(IOpenApiSchema schema, string name)
        => (schema.Properties is { } properties && properties.TryGetValue(name, out IOpenApiSchema? property))
            ? property
            : (schema.AllOf ?? []).Concat(schema.OneOf ?? []).Concat(schema.AnyOf ?? []).Select(member => FindProperty(member, name)).FirstOrDefault(static found => found is not null);
}
