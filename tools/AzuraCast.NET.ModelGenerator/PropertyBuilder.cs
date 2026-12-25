using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Builds the properties of a record from the schemas it is built from.
/// </summary>
internal sealed class PropertyBuilder
{
    private readonly ModelRegistry _registry;
    private readonly TypeResolver _resolver;
    private readonly SchemaFlattener _flattener;

    public PropertyBuilder(ModelRegistry registry, TypeResolver resolver, SchemaFlattener flattener)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(resolver);
        ArgumentNullException.ThrowIfNull(flattener);

        _registry = registry;
        _resolver = resolver;
        _flattener = flattener;
    }

    /// <summary>
    /// Sets the properties and the dependencies of a record.
    /// </summary>
    /// <param name="node">The record.</param>
    /// <param name="sources">The schemas the record is built from, each with the key of its origin.</param>
    /// <param name="ownerKey">The key of the owner in the tables of the rules.</param>
    /// <param name="namingOwner">The type name that inline types are named after.</param>
    /// <param name="forRequest">Whether the record is a request.</param>
    /// <param name="baseNode">The record this one derives from, or <see langword="null"/>.</param>
    public void Fill(ObjectNode node, IReadOnlyList<(IOpenApiSchema Schema, string Origin)> sources, string ownerKey, string namingOwner, bool forRequest, ObjectNode? baseNode)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(sources);

        IReadOnlyList<FlatProperty> flat = _flattener.Flatten(sources);
        _registry.SetFlatProperties(node.TypeName, flat);
        IReadOnlyList<FlatProperty> baseFlat = (baseNode is null) ? [] : _registry.FlatPropertiesOf(baseNode.TypeName);

        string? discriminator = node.DiscriminatorProperty ?? baseNode?.DiscriminatorProperty;

        HashSet<string> dependencies = [with(StringComparer.Ordinal)];
        if (baseNode is not null)
            dependencies.Add(baseNode.TypeName);

        List<PropertyNode> properties = [];
        HashSet<string> names = [with(StringComparer.Ordinal)];
        foreach (FlatProperty property in flat)
        {
            if (string.Equals(property.WireName, discriminator, StringComparison.Ordinal)
                || IsOfTheOtherSide(property, forRequest))
            {
                continue;
            }

            bool hides = false;
            FlatProperty? inherited = FindByWireName(baseFlat, property.WireName);
            if (inherited is not null)
            {
                if (ReferenceEquals(inherited.Schema, property.Schema))
                    continue;

                hides = true;
            }

            string name = (GeneratorRules.PropertyNameOverrides.TryGetValue(property.WireName, out string? renamed))
                ? renamed
                : NameConverter.ToPascalCase(property.WireName);

            if (!names.Add(name))
                throw new InvalidOperationException($"The properties of {node.TypeName} give the C# name {name} twice.");

            properties.Add(BuildProperty(property, name, hides, ownerKey, namingOwner, forRequest, dependencies));
        }

        node.Properties = properties;
        node.Dependencies = dependencies;
    }

    private PropertyNode BuildProperty(FlatProperty property, string name, bool hides, string ownerKey, string namingOwner, bool forRequest, HashSet<string> dependencies)
    {
        bool fromSchema = _registry.Schemas.ContainsKey(property.Origin);
        TypeContext context = new()
        {
            OwnerKey = (fromSchema) ? property.Origin : ownerKey,
            OwnerTypeName = (fromSchema) ? ModelRegistry.ResponseTypeName(property.Origin) : namingOwner,
            PropertyName = property.WireName,
            ForRequest = forRequest,
            AddDependency = name => dependencies.Add(name)
        };

        ResolvedType type = _resolver.Resolve(property.Schema, context, SchemaPosition.Property);
        string? converter = type.Converter ?? ObjectConverterFor(property.WireName, type.Name) ?? LenientConverterFor(property, type.Name, forRequest);
        string description = DescriptionOf(property, forRequest);
        // A response property is nullable only when the document allows null. A request property that is not required stays nullable, because it may be left out or sent as null to clear a value.
        // A property read with the AzuraCastPhpEmptyArrayObjectConverter is null when PHP writes [] for it.
        bool required = property.IsRequired || (!forRequest && property.IsRequiredInResponse);
        bool nullable = type.IsNullable || (forRequest && !property.IsRequired) || (converter?.StartsWith(TypeResolver.PhpEmptyArrayObjectConverterName + "<", StringComparison.Ordinal) is true);
        // A record that is neither required nor nullable has no default that is true, so it is nullable until a patch lists it in x-responseRequired with evidence.
        nullable |= !forRequest && !required && !type.IsNullable && _registry.Objects.ContainsKey(type.Name);
        return new()
        {
            WireName = property.WireName,
            Name = name,
            TypeName = type.Name,
            IsNullable = nullable,
            IsSecret = IsSecret(property, type.Name),
            IsRequiredMember = required && !nullable,
            Converter = converter,
            HidesBase = hides,
            Description = description,
            Example = ExampleOf(property.Schema),
            Initializer = InitializerOf(type.Name, nullable, required)
        };
    }

    /// <summary>
    /// Whether the text of the record leaves the property out, as <see cref="SecretProperties"/> says or the format <c language="text">password</c> of the schema.
    /// A property that has neither and looks like a secret, or is only written, is noted as undecided.
    /// </summary>
    private bool IsSecret(FlatProperty property, string typeName)
    {
        // A record writes its own text, so its own properties decide what that shows.
        if (_registry.Objects.ContainsKey(typeName))
            return false;

        if (SecretProperties.Decide(property.Origin, property.WireName) is { } decided)
            return decided;

        if (string.Equals(property.Schema.Format, "password", StringComparison.Ordinal))
            return true;

        if (property.Schema.WriteOnly || SecretProperties.LooksSecret(property.WireName))
            _registry.AddUndecidedSecret($"{property.Origin}.{property.WireName}");

        return false;
    }

    /// <summary>
    /// The description of a property as XML text, with the sentence of <c language="text">x-responseRemark</c> after it in an answer type.
    /// </summary>
    private static string DescriptionOf(FlatProperty property, bool forRequest)
    {
        string description = (string.IsNullOrWhiteSpace(property.Schema.Description))
            ? $"The {XmlDocText.Code(property.WireName)} property of the AzuraCast API."
            : XmlDocText.ToXmlText(property.Schema.Description);

        string? responseRemark = (forRequest) ? null : ResponseRemarkOf(property.Schema);

        return (responseRemark is null)
            ? description
            : XmlDocText.WithFullStop(description) + " " + XmlDocText.ToXmlText(responseRemark);
    }

    /// <summary>
    /// The sentence of <c language="text">x-responseRemark</c>, the patches' way to say something about the answer of the server that a request record must not carry, or <see langword="null"/> when the schema has none.
    /// </summary>
    private static string? ResponseRemarkOf(IOpenApiSchema schema)
    {
        return (schema.Extensions is not null && schema.Extensions.TryGetValue("x-responseRemark", out IOpenApiExtension? extension) && extension is JsonNodeExtension { Node: JsonValue value } && value.TryGetValue(out string? remark))
            ? remark
            : null;
    }

    /// <summary>
    /// The sample value of a schema as XML text, or <see langword="null"/> when there is none or the schema is an object or an array (the examples of a list in the document are comma-separated texts).
    /// The real host name of a URL or an e-mail address in the sample is replaced by <c language="text">example.com</c>.
    /// </summary>
#pragma warning disable CS0618 // The document is OpenAPI 3.0, whose example keyword the reader keeps in Example (2026-12-11).
    private static string? ExampleOf(IOpenApiSchema schema)
    {
        if (schema.Example is not JsonValue value || (schema.Type is { } type && (type.HasFlag(JsonSchemaType.Array) || type.HasFlag(JsonSchemaType.Object))))
            return null;

        string text = (value.TryGetValue(out string? stringValue)) ? stringValue : value.ToJsonString();

        string escaped = XmlDocText.ToXmlText(ExampleHosts.Anonymise(text));
        return (escaped.Length is 0) ? null : escaped;
    }
#pragma warning restore CS0618

    /// <summary>
    /// The initial value of a response property that is neither nullable nor required, so that a property the server leaves out is never null: empty for a string, a list and a dictionary, and no initial value for a value type or a record (a record that is neither required nor nullable is written nullable).
    /// </summary>
    private static string? InitializerOf(string typeName, bool nullable, bool required)
    {
        return typeName switch
        {
            _ when nullable || required => null,
            "string" => "string.Empty",
            _ when typeName.StartsWith(TypeResolver.ListPrefix, StringComparison.Ordinal) => "[]",
            _ when typeName.StartsWith(TypeResolver.DictionaryPrefix + "string,", StringComparison.Ordinal) => "new Dictionary<" + typeName[TypeResolver.DictionaryPrefix.Length..] + "(StringComparer.Ordinal)",
            _ when typeName.StartsWith(TypeResolver.DictionaryPrefix, StringComparison.Ordinal) => "new Dictionary<" + typeName[TypeResolver.DictionaryPrefix.Length..] + "()",
            _ => null
        };
    }

    private string? ObjectConverterFor(string wireName, string typeName)
    {
        if (GeneratorRules.PhpEmptyArrayObjectProperties.Contains(wireName) && _registry.Objects.ContainsKey(typeName))
            return $"{TypeResolver.PhpEmptyArrayObjectConverterName}<{typeName}>";

        if (!GeneratorRules.LenientEnumListProperties.Contains(wireName) || !typeName.StartsWith(TypeResolver.ListPrefix, StringComparison.Ordinal))
            return null;

        string item = typeName[TypeResolver.ListPrefix.Length..^1];
        return (_registry.Enums.ContainsKey(item)) ? $"{TypeResolver.LenientEnumListConverterName}<{item}>" : null;
    }

    private string? LenientConverterFor(FlatProperty property, string typeName, bool forRequest)
    {
        if (forRequest)
            return null;

        if (GeneratorRules.LenientEnumProperties.Contains($"{property.Origin}.{property.WireName}") && _registry.Enums.ContainsKey(typeName))
            return $"{TypeResolver.LenientEnumConverterName}<{typeName}>";

        bool isStoredAsSent = property.Origin.StartsWith(GeneratorRules.StoredAsSentSchemaPrefix, StringComparison.Ordinal);
        bool isArrayKey = GeneratorRules.PhpArrayKeyProperties.Contains($"{property.Origin}.{property.WireName}");
        return typeName switch
        {
            "string" when isStoredAsSent || isArrayKey => TypeResolver.LenientStringConverterName,
            "bool" when isStoredAsSent => TypeResolver.LenientBooleanConverterName,
            TypeResolver.ListPrefix + "string>" when isArrayKey => TypeResolver.LenientStringListConverterName,
            _ => null
        };
    }

    private static FlatProperty? FindByWireName(IReadOnlyList<FlatProperty> properties, string wireName)
        => properties.FirstOrDefault(property => string.Equals(property.WireName, wireName, StringComparison.Ordinal));

    /// <summary>
    /// Tells whether a property belongs only to the other direction: a request carries no field that the server owns, and an answer no field that is only written.
    /// </summary>
    private static bool IsOfTheOtherSide(FlatProperty property, bool forRequest)
        => (forRequest) ? IsServerOwned(property) : property.Schema.WriteOnly;

    private static bool IsServerOwned(FlatProperty property)
    {
        return property.Schema.ReadOnly
            || GeneratorRules.ServerOwnedMixins.Contains(property.Origin)
            || (GeneratorRules.ServerOwnedProperties.TryGetValue(property.Origin, out IReadOnlyList<string>? owned) && owned.Contains(property.WireName, StringComparer.Ordinal));
    }
}
