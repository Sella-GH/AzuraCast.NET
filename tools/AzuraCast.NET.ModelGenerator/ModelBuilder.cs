using System;
using System.Collections.Generic;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Builds the records and enums from the component schemas, lazily from the operations that use them, so every type is known with the types it uses.
/// </summary>
internal sealed class ModelBuilder
{
    private readonly ModelRegistry _registry;
    private readonly EnumBuilder _enums;
    private readonly RecordBuilder _records;

    public ModelBuilder(OpenApiDocument document, GeneratorReport report)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(report);

        _registry = new ModelRegistry(document, report);
        _enums = new EnumBuilder(_registry);
        _records = new RecordBuilder(_registry, _enums);
    }

    /// <summary>
    /// Every record built so far, by type name.
    /// </summary>
    public IReadOnlyDictionary<string, ObjectNode> Objects
        => _registry.Objects;

    /// <summary>
    /// Every enum built so far, by type name.
    /// </summary>
    public IReadOnlyDictionary<string, EnumNode> Enums
        => _registry.Enums;

    /// <summary>
    /// Every union built so far, by type name.
    /// </summary>
    public IReadOnlyDictionary<string, UnionNode> Unions
        => _registry.Unions;

    /// <summary>
    /// Types the JSON context registers beyond the generated ones: collections, pages and built-in types that are the root of a response, maps of free keys that are a request body, and dictionaries that a converter delegates to.
    /// </summary>
    public IReadOnlySet<string> ExtraContextTypes
        => _registry.ExtraContextTypes;

    /// <inheritdoc cref="ModelRegistry.UndecidedSecrets"/>
    public IReadOnlySet<string> UndecidedSecrets
        => _registry.UndecidedSecrets;

    /// <inheritdoc cref="ModelRegistry.ContextTypeOf"/>
    public string ContextTypeOf(string typeName)
        => _registry.ContextTypeOf(typeName);

    /// <summary>
    /// The type of the JSON body of a response, with the generated types it uses.
    /// </summary>
    /// <param name="schema">The schema of the body.</param>
    /// <param name="operationId">The operation that answers with the body.</param>
    public RootType ResolveResponseRoot(IOpenApiSchema schema, string operationId)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(operationId);

        HashSet<string> dependencies = [with(StringComparer.Ordinal)];
        TypeContext context = new()
        {
            OwnerKey = operationId,
            OwnerTypeName = string.Empty,
            PropertyName = string.Empty,
            ForRequest = false,
            AddDependency = name => dependencies.Add(name)
        };
        string typeName = _records.Resolver.ResolveRootSchema(schema, context);
        if (typeName.Contains('<', StringComparison.Ordinal))
            _registry.AddContextType(typeName);

        return new RootType() { TypeName = typeName, Dependencies = dependencies };
    }

    /// <summary>
    /// Builds the request type of a write operation whose body has a schema.
    /// Returns <see langword="null"/> when the operation is not a write.
    /// </summary>
    public RootType? BuildRequestRoot(string operationId, string method, IOpenApiSchema body)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operationId);
        ArgumentNullException.ThrowIfNull(body);

        string? verb = method.ToUpperInvariant() switch
        {
            "POST" => "Create",
            "PUT" or "PATCH" => "Update",
            _ => null
        };
        if (verb is null)
            return null;

        RootType? mapRoot = BuildMapRoot(operationId, body);
        if (mapRoot is not null)
            return mapRoot;

        GeneratorRules.RequestNameOverrides.TryGetValue(operationId, out string? nameOverride);
        string? schemaId = (body is OpenApiSchemaReference bodyReference) ? ModelRegistry.IdOf(bodyReference) : null;

        ObjectNode node;
        if (schemaId is not null)
        {
            string typeName = nameOverride ?? $"{GeneratorRules.TypePrefix}{NameConverter.WithoutPrefix(ModelRegistry.ResponseTypeName(schemaId))}{verb}Request";
            node = _records.BuildRequestRoot(typeName, schemaId, verb);
        }
        else
        {
            string typeName = nameOverride ?? throw new InvalidOperationException($"The request body of {operationId} has no schema of its own. Add a name to GeneratorRules.RequestNameOverrides.");
            node = _records.BuildInlineRequestRoot(typeName, operationId, body);
        }

        if (node.Properties.Count is 0 && node.DerivedTypes.Count is 0)
            throw new InvalidOperationException($"The request body of {operationId} gives {node.TypeName}, which has no property to send. Correct the schema of the body with a patch. A map of free keys needs additionalProperties: {{}}, because true is not read as one.");

        if (nameOverride is not null)
            _registry.Report.Add("Request type names by operation", $"{operationId} -> {nameOverride}");

        HashSet<string> dependencies = [with(StringComparer.Ordinal), node.TypeName];
        return new RootType() { TypeName = node.TypeName, Dependencies = dependencies };
    }

    /// <summary>
    /// A body that is only a map of free keys (no named property) is sent as a dictionary, because a record could not hold its keys.
    /// </summary>
    private RootType? BuildMapRoot(string operationId, IOpenApiSchema body)
    {
        IOpenApiSchema target = (body is OpenApiSchemaReference mapReference)
            ? _registry.Schemas[ModelRegistry.IdOf(mapReference)]
            : body;

        if (target.Type is not { } targetType || !targetType.HasFlag(JsonSchemaType.Object) || target.AdditionalProperties is null || target.Properties is { Count: > 0 })
            return null;

        if (body is OpenApiSchemaReference touched)
            _registry.MarkTouched(ModelRegistry.IdOf(touched));

        HashSet<string> mapDependencies = [with(StringComparer.Ordinal)];
        TypeContext mapContext = new()
        {
            OwnerKey = operationId,
            OwnerTypeName = string.Empty,
            PropertyName = string.Empty,
            ForRequest = true,
            AddDependency = name => mapDependencies.Add(name)
        };
        string map = $"{TypeResolver.MapPrefix}{_records.Resolver.ResolveRootElement(target.AdditionalProperties, mapContext)}>";
        _registry.AddContextType(map);
        _registry.Report.Add("Request bodies sent as a map of free keys", $"{operationId} -> {map}");
        return new RootType() { TypeName = map, Dependencies = mapDependencies };
    }

    /// <summary>
    /// Registers the type of a whole JSON answer in the JSON context when no generated type stands for it: a collection, a dictionary or a built-in type.
    /// </summary>
    public void RegisterContextType(string typeName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);

        if (typeName.StartsWith(GeneratorRules.TypePrefix, StringComparison.Ordinal))
            return;

        _registry.AddContextType(typeName);
    }

    /// <summary>
    /// Registers the page of a list in the JSON context, which <see cref="RegisterContextType"/> leaves out because its name has the prefix of the generated types.
    /// </summary>
    /// <param name="itemType">The type of a row.</param>
    /// <returns>The type of the page.</returns>
    public string RegisterPageType(string itemType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(itemType);

        string typeName = $"{GeneratorRules.TypePrefix}Page<{itemType}>";
        _registry.AddContextType(typeName);
        return typeName;
    }

    /// <summary>
    /// Builds the enum of a parameter whose schema is a reference to an enum schema, so that a client method can take the enum instead of a text.
    /// </summary>
    /// <param name="schema">The schema of the parameter.</param>
    /// <returns>The type of the enum, or <see langword="null"/> for a parameter of any other schema, an open set among them.</returns>
    public string? ResolveParameterEnum(IOpenApiSchema? schema)
    {
        return (schema is OpenApiSchemaReference { Reference.Id: { } id, Enum.Count: > 0 } && !GeneratorRules.OpenSetEnums.Contains(id))
            ? _enums.ForSchema(id).TypeName
            : null;
    }

    /// <summary>
    /// Builds the schemas that no operation uses, and records what is skipped and why.
    /// </summary>
    public void BuildLeftovers()
    {
        List<string> ids = [.. _registry.Schemas.Keys];
        ids.Sort(StringComparer.Ordinal);
        foreach (string id in ids)
        {
            IOpenApiSchema schema = _registry.Schemas[id];
            if (GeneratorRules.IsWebInterfaceSchema(id))
            {
                _registry.Report.Add("Schemas skipped (web interface page properties)", id);
            }
            else if (IsMixin(id))
            {
                _registry.Report.Add("Schemas without a type (mixins, flattened into the schemas that use them)", id);
            }
            else if (_registry.IsTouched(id))
            {
                continue;
            }
            else if (schema.Enum is { Count: > 0 })
            {
                if (!GeneratorRules.OpenSetEnums.Contains(id))
                {
                    _registry.Report.Add("Schemas that no operation uses (generated in the root folder)", id);
                    _enums.ForSchema(id);
                }
            }
            else if (ModelRegistry.IsObjectSchema(schema))
            {
                _registry.Report.Add("Schemas that no operation uses (generated in the root folder)", id);
                _records.ResponseNode(id);
            }
            else
            {
                _registry.Report.Add("Schemas without a type (aliases, resolved where they are used)", id);
            }
        }

        foreach (string id in GeneratorRules.OpenSetEnums)
        {
            _registry.Report.Add("Open sets read as strings (no enum)", id);
        }
    }

    private static bool IsMixin(string id)
        => IsMixinName(id, "Has") || IsMixinName(id, "Api_Has");

    private static bool IsMixinName(string id, string prefix)
        => id.Length > prefix.Length && id.StartsWith(prefix, StringComparison.Ordinal) && char.IsUpper(id[prefix.Length]);
}
