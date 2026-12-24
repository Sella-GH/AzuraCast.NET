using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Builds the records: the response records of the component schemas, their request forms, the request bodies and the records of inline objects.
/// </summary>
internal sealed class RecordBuilder : IRecordSource
{
    private readonly ModelRegistry _registry;
    private readonly PropertyBuilder _properties;

    public RecordBuilder(ModelRegistry registry, EnumBuilder enums)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(enums);

        _registry = registry;
        Resolver = new TypeResolver(registry, enums, this);
        _properties = new PropertyBuilder(registry, Resolver, new SchemaFlattener(registry));
    }

    /// <summary>
    /// The resolver that asks this builder for records.
    /// </summary>
    public TypeResolver Resolver { get; }

    /// <inheritdoc/>
    public ObjectNode CompositeNode(IOpenApiSchema schema)
    {
        List<string> memberIds = [];
        List<(IOpenApiSchema Schema, string Origin)> sources = [];
        foreach (OpenApiSchemaReference member in (schema.AllOf ?? []).OfType<OpenApiSchemaReference>())
        {
            string id = ModelRegistry.IdOf(member);
            memberIds.Add(id);
            sources.Add((member, id));
        }

        string key = string.Join('+', memberIds);
        string typeName;
        if (GeneratorRules.CompositeNameOverrides.TryGetValue(key, out string? overridden))
        {
            typeName = overridden;
            _registry.Report.Add("Composite response types named by a rule", $"{key} -> {typeName}");
        }
        else
        {
            typeName = ModelRegistry.ResponseTypeName(memberIds[0]);
            _registry.Report.Add("Composite response types named after their first member", $"{key} -> {typeName}");
        }

        ObjectNode node = CreateNode(typeName, "composite:" + key, $"The combination {key.Replace("+", " and ", StringComparison.Ordinal)} of the AzuraCast API.", isRequest: false, baseTypeName: null, discriminator: null, out bool created);
        if (created)
            _properties.Fill(node, sources, key, typeName, forRequest: false, baseNode: null);

        return node;
    }

    /// <inheritdoc/>
    public ObjectNode ResponseNode(string id)
    {
        ModelRegistry.EnsureNotWebInterface(id);
        _registry.MarkTouched(id);
        IOpenApiSchema schema = _registry.Schemas[id];
        string typeName = ModelRegistry.ResponseTypeName(id);
        if (GeneratorRules.TypeNameOverrides.ContainsKey(id))
            _registry.Report.Add("Type names set by a rule", $"{id} -> {typeName}");

        // The base comes first, whatever asks for the record, because a record built on its own would not inherit.
        if (!_registry.Objects.ContainsKey(typeName) && BaseIdOf(id) is { } baseId)
            return DerivedNode(ResponseNode(baseId), id, typeName, "schema:" + id, forRequest: false);

        ObjectNode node = CreateNode(typeName, "schema:" + id, Describe(schema, id), isRequest: false, baseTypeName: null, schema.Discriminator?.PropertyName, out bool created);
        if (!created)
            return node;

        _properties.Fill(node, [(schema, id)], id, typeName, forRequest: false, baseNode: null);
        if (schema.Discriminator is not null)
        {
            List<DerivedType> derived = [];
            foreach ((string wire, string derivedId) in RequiredMappingOf(schema, id))
            {
                ObjectNode derivedNode = DerivedNode(node, derivedId, ModelRegistry.ResponseTypeName(derivedId), "schema:" + derivedId, forRequest: false);
                DerivedType derivedType = new() { WireValue = wire, TypeName = derivedNode.TypeName };
                derived.Add(derivedType);
            }

            node.DerivedTypes = derived;
            AddDependencies(node, derived);
        }

        return node;
    }

    /// <inheritdoc/>
    public ObjectNode RequestTwin(string id)
    {
        ModelRegistry.EnsureNotWebInterface(id);
        _registry.MarkTouched(id);
        IOpenApiSchema schema = _registry.Schemas[id];
        if (schema.Discriminator is not null)
            throw new InvalidOperationException($"The polymorphic schema {id} is used inside a request body. Only a whole request body can be polymorphic.");

        string responseTypeName = ModelRegistry.ResponseTypeName(id);
        string typeName = responseTypeName + "Request";
        ObjectNode node = CreateNode(typeName, "request-part:" + id, XmlDocText.WithFullStop(Describe(schema, id)) + " This is the request form.", isRequest: true, baseTypeName: null, discriminator: null, out bool created);
        if (created)
            _properties.Fill(node, [(schema, id)], id, responseTypeName, forRequest: true, baseNode: null);

        return node;
    }

    /// <inheritdoc/>
    public ObjectNode InlineObjectNode(IOpenApiSchema schema, TypeContext context, bool isItem)
    {
        string propertyName = NameConverter.ToPascalCase(context.PropertyName);
        string entryName = (isItem) ? NameConverter.ToSingular(propertyName) : propertyName;

        string requestSuffix = (context.ForRequest) ? "Request" : string.Empty;

        string typeName = context.OwnerTypeName + entryName + requestSuffix;
        string key = $"{context.OwnerKey}.{context.PropertyName}";
        ObjectNode node = CreateNode(typeName, $"inline:{key}:{context.ForRequest}", $"An entry of {XmlDocText.Code(context.PropertyName)} of the AzuraCast API.", context.ForRequest, baseTypeName: null, discriminator: null, out bool created);
        if (created)
        {
            _registry.Report.Add("Inline objects given a type", $"{key} -> {typeName}");
            _properties.Fill(node, [(schema, key)], key, context.OwnerTypeName, context.ForRequest, baseNode: null);
        }

        return node;
    }

    /// <summary>
    /// The request record of a whole request body that is a component schema.
    /// </summary>
    public ObjectNode BuildRequestRoot(string typeName, string schemaId, string verb)
    {
        ModelRegistry.EnsureNotWebInterface(schemaId);
        _registry.MarkTouched(schemaId);
        IOpenApiSchema schema = _registry.Schemas[schemaId];
        string phrase = (string.Equals(verb, "Create", StringComparison.Ordinal)) ? "creates" : "updates";

        ObjectNode node = CreateNode(typeName, $"request:{schemaId}:{verb}", $"The body of a request that {phrase} a {XmlDocText.Code(schemaId)} of the AzuraCast API.", isRequest: true, baseTypeName: null, schema.Discriminator?.PropertyName, out bool created);
        if (!created)
            return node;

        _properties.Fill(node, [(schema, schemaId)], schemaId, ModelRegistry.ResponseTypeName(schemaId), forRequest: true, baseNode: null);
        if (schema.Discriminator is not null)
        {
            List<DerivedType> derived = [];
            foreach ((string wire, string derivedId) in RequiredMappingOf(schema, schemaId))
            {
                string derivedName = $"{GeneratorRules.TypePrefix}{NameConverter.WithoutPrefix(ModelRegistry.ResponseTypeName(derivedId))}{verb}Request";
                ObjectNode derivedNode = DerivedNode(node, derivedId, derivedName, $"request:{derivedId}:{verb}", forRequest: true);
                DerivedType derivedType = new() { WireValue = wire, TypeName = derivedNode.TypeName };
                derived.Add(derivedType);
            }

            node.DerivedTypes = derived;
            AddDependencies(node, derived);
        }

        return node;
    }

    /// <summary>
    /// The request record of a whole request body that has no schema of its own.
    /// </summary>
    public ObjectNode BuildInlineRequestRoot(string typeName, string operationId, IOpenApiSchema schema)
    {
        ObjectNode node = CreateNode(typeName, "request-inline:" + operationId, $"The body of the request {XmlDocText.Code(operationId)} of the AzuraCast API.", isRequest: true, baseTypeName: null, discriminator: null, out bool created);
        if (created)
            _properties.Fill(node, [(schema, operationId)], operationId, typeName, forRequest: true, baseNode: null);

        return node;
    }

    /// <summary>
    /// The schema whose discriminator maps to this one, or <see langword="null"/> for a schema without a base.
    /// </summary>
    private string? BaseIdOf(string id)
    {
        return _registry.Schemas
            .Where(pair => !string.Equals(pair.Key, id, StringComparison.Ordinal) && DiscriminatorMapping(pair.Value).Exists(target => string.Equals(target.Value, id, StringComparison.Ordinal)))
            .Select(static pair => pair.Key)
            .Order(StringComparer.Ordinal)
            .FirstOrDefault();
    }

    private ObjectNode DerivedNode(ObjectNode baseNode, string derivedId, string typeName, string sourceKey, bool forRequest)
    {
        ModelRegistry.EnsureNotWebInterface(derivedId);
        _registry.MarkTouched(derivedId);
        IOpenApiSchema schema = _registry.Schemas[derivedId];
        ObjectNode node = CreateNode(typeName, sourceKey, Describe(schema, derivedId), forRequest, baseNode.TypeName, discriminator: null, out bool created);
        if (created)
            _properties.Fill(node, [(schema, derivedId)], derivedId, ModelRegistry.ResponseTypeName(derivedId), forRequest, baseNode);

        return node;
    }

    private ObjectNode CreateNode(string typeName, string sourceKey, string description, bool isRequest, string? baseTypeName, string? discriminator, out bool created)
    {
        if (_registry.Objects.TryGetValue(typeName, out ObjectNode? existing))
        {
            if (!string.Equals(existing.SourceKey, sourceKey, StringComparison.Ordinal))
                throw new InvalidOperationException($"The type name {typeName} is derived for both {existing.SourceKey} and {sourceKey}. Add a name to GeneratorRules.");

            created = false;
            return existing;
        }

        if (_registry.Enums.ContainsKey(typeName))
            throw new InvalidOperationException($"The type name {typeName} is used for an enum and for {sourceKey}. Add a name to GeneratorRules.");

        ObjectNode node = new()
        {
            TypeName = typeName,
            SourceKey = sourceKey,
            Description = description,
            IsRequest = isRequest,
            BaseTypeName = baseTypeName,
            DiscriminatorProperty = discriminator
        };
        _registry.AddObject(node);
        created = true;
        return node;
    }

    private static List<KeyValuePair<string, string>> DiscriminatorMapping(IOpenApiSchema schema)
    {
        List<KeyValuePair<string, string>> mapping = [];
        if (schema.Discriminator?.Mapping is not null)
        {
            foreach ((string wire, OpenApiSchemaReference target) in schema.Discriminator.Mapping)
            {
                mapping.Add(new KeyValuePair<string, string>(wire, ModelRegistry.IdOf(target)));
            }
        }

        mapping.Sort(static (left, right) => string.CompareOrdinal(left.Key, right.Key));
        return mapping;
    }

    /// <summary>
    /// The mapping of a polymorphic schema, without which the record would lose the discriminator property and get no derived type.
    /// </summary>
    private static List<KeyValuePair<string, string>> RequiredMappingOf(IOpenApiSchema schema, string id)
    {
        if (string.IsNullOrEmpty(schema.Discriminator?.PropertyName))
            throw new InvalidOperationException($"The discriminator of {id} has no propertyName. Add it with a patch.");

        List<KeyValuePair<string, string>> mapping = DiscriminatorMapping(schema);

        return (mapping.Count is 0)
            ? throw new InvalidOperationException($"The discriminator of {id} has no mapping, so the property {schema.Discriminator.PropertyName} would be dropped. Add the mapping with a patch.")
            : mapping;
    }

    private static void AddDependencies(ObjectNode node, IReadOnlyList<DerivedType> derived)
    {
        HashSet<string> dependencies = [with(StringComparer.Ordinal), .. node.Dependencies];
        foreach (DerivedType type in derived)
        {
            dependencies.Add(type.TypeName);
        }

        node.Dependencies = dependencies;
    }

    private static string Describe(IOpenApiSchema schema, string id)
        => (string.IsNullOrWhiteSpace(schema.Description))
            ? $"The {XmlDocText.Code(id)} schema of the AzuraCast API."
            : XmlDocText.ToXmlText(schema.Description);
}
