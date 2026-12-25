using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// What the builders of the models share: the schemas of the document, the types built so far and the schemas that a type was built from.
/// </summary>
internal sealed partial class ModelRegistry
{
    private readonly SortedDictionary<string, ObjectNode> _objects = [with(StringComparer.Ordinal)];
    private readonly SortedDictionary<string, EnumNode> _enums = [with(StringComparer.Ordinal)];
    private readonly SortedDictionary<string, UnionNode> _unions = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _extraContextTypes = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, IReadOnlyList<FlatProperty>> _flatProperties = [with(StringComparer.Ordinal)];
    private readonly HashSet<string> _touched = [with(StringComparer.Ordinal)];
    private readonly SortedSet<string> _undecidedSecrets = [with(StringComparer.Ordinal)];

    public ModelRegistry(OpenApiDocument document, GeneratorReport report)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(report);

        Report = report;
        IDictionary<string, IOpenApiSchema> schemas = document.Components?.Schemas ?? throw new InvalidOperationException("The document has no component schemas.");
        Schemas = schemas.AsReadOnly();
    }

    public IReadOnlyDictionary<string, IOpenApiSchema> Schemas { get; }
    public GeneratorReport Report { get; }

    /// <summary>
    /// Every record built so far, by type name.
    /// </summary>
    public IReadOnlyDictionary<string, ObjectNode> Objects
        => _objects;

    /// <summary>
    /// Every enum built so far, by type name.
    /// </summary>
    public IReadOnlyDictionary<string, EnumNode> Enums
        => _enums;

    /// <summary>
    /// Every union built so far, by type name.
    /// </summary>
    public IReadOnlyDictionary<string, UnionNode> Unions
        => _unions;

    /// <summary>
    /// Types the JSON context registers beyond the generated ones: collections, pages and built-in types that are the root of a response, maps of free keys that are a request body, and dictionaries that a converter delegates to.
    /// </summary>
    public IReadOnlySet<string> ExtraContextTypes
        => _extraContextTypes;

    /// <summary>
    /// The properties that look like a secret and have no decision, each as the schema and the wire name with a dot between them.
    /// </summary>
    public IReadOnlySet<string> UndecidedSecrets
        => _undecidedSecrets;

    public void AddUndecidedSecret(string schemaAndName)
        => _undecidedSecrets.Add(schemaAndName);

    public static string IdOf(OpenApiSchemaReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);

        return reference.Reference.Id ?? throw new InvalidOperationException("A schema reference has no ID.");
    }

    public static string ResponseTypeName(string schemaId)
        => (GeneratorRules.TypeNameOverrides.TryGetValue(schemaId, out string? overridden))
            ? overridden
            : NameConverter.ToTypeName(schemaId);

    public static bool IsObjectSchema(IOpenApiSchema schema)
    {
        ArgumentNullException.ThrowIfNull(schema);

        return schema.Properties is { Count: > 0 } || schema.AllOf is { Count: > 0 } || schema.Discriminator is not null;
    }

    public static void EnsureNotWebInterface(string id)
    {
        if (!GeneratorRules.IsWebInterfaceSchema(id))
            return;

        throw new InvalidOperationException($"The schema {id} describes a page of the web interface and is skipped, but another schema uses it.");
    }

    public void AddObject(ObjectNode node)
        => _objects.Add(node.TypeName, node);

    public void AddEnum(EnumNode node)
        => _enums.Add(node.TypeName, node);

    public void AddUnion(UnionNode node)
        => _unions.Add(node.TypeName, node);

    public void AddContextType(string typeName)
        => _extraContextTypes.Add(ContextTypeOf(typeName));

    /// <summary>
    /// The type under which the JSON context registers a type: without the mark of a reference type that can be null, because the source generator writes one property for <c language="text">string</c> and <c language="text">string?</c>, under the name of the first registration.
    /// </summary>
    public string ContextTypeOf(string typeName)
        => NullableMark.Replace(typeName, WithoutMarkOfReferenceType);

    private string WithoutMarkOfReferenceType(Match match)
    {
        string end = match.Groups["type"].Value;

        return (IsReferenceType(end)) ? end : match.Value;
    }

    /// <summary>
    /// Whether the end of a type name belongs to a reference type: the bracket of a collection, a page or a dictionary, a string or a record. An enum, a union and the other built-in types are value types.
    /// </summary>
    private bool IsReferenceType(string end)
        => string.Equals(end, ">", StringComparison.Ordinal) || string.Equals(end, "string", StringComparison.Ordinal) || _objects.ContainsKey(end);

    /// <summary>
    /// Notes that a type was built from the schema.
    /// </summary>
    public void MarkTouched(string schemaId)
        => _touched.Add(schemaId);

    public bool IsTouched(string schemaId)
        => _touched.Contains(schemaId);

    public void SetFlatProperties(string typeName, IReadOnlyList<FlatProperty> properties)
        => _flatProperties[typeName] = properties;

    public IReadOnlyList<FlatProperty> FlatPropertiesOf(string typeName)
        => _flatProperties[typeName];

    [GeneratedRegex(@"(?<type>\w+|>)\?", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NullableMark { get; }
}
