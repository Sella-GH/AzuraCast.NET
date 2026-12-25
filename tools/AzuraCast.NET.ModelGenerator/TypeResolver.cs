using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Resolves a schema to the C# type that stands for it, asking for a record or an enum where the schema is a named one.
/// </summary>
internal sealed class TypeResolver
{
    private const string NullSentinelPrefix = "openapi-json-null-sentinel-value";

    /// <summary>
    /// The C# type that stands for a value of any kind.
    /// </summary>
    internal const string JsonElementName = "JsonElement";
    internal const string ListPrefix = "IReadOnlyList<";
    internal const string DictionaryPrefix = "IReadOnlyDictionary<";

    /// <summary>
    /// The start of a dictionary with keys of text, the only kind that a model holds.
    /// </summary>
    internal const string MapPrefix = DictionaryPrefix + "string, ";
    internal const string DateTimeOffsetName = "DateTimeOffset";
    internal const string DateTimeFormat = "date-time";
    internal const string UnixSecondsConverterName = "AzuraCastUnixSecondsConverter";
    internal const string PhpEmptyArrayObjectConverterName = "AzuraCastPhpEmptyArrayObjectConverter";
    internal const string PhpEmptyArrayDictionaryConverterName = "AzuraCastPhpEmptyArrayDictionaryConverter";
    internal const string LenientEnumConverterName = "AzuraCastLenientEnumConverter";
    internal const string LenientEnumListConverterName = "AzuraCastLenientEnumListConverter";
    internal const string LenientStringConverterName = "AzuraCastLenientStringConverter";
    internal const string LenientStringListConverterName = "AzuraCastLenientStringListConverter";
    internal const string LenientBooleanConverterName = "AzuraCastLenientBooleanConverter";

    /// <summary>
    /// The heading of the report under which the unions that cannot be written stand.
    /// </summary>
    internal const string UnreadCompositionsTopic = "Compositions read as JsonElement";

    private readonly ModelRegistry _registry;
    private readonly EnumBuilder _enums;
    private readonly IRecordSource _records;
    private readonly UnionBuilder _unions;

    public TypeResolver(ModelRegistry registry, EnumBuilder enums, IRecordSource records)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(enums);
        ArgumentNullException.ThrowIfNull(records);

        _registry = registry;
        _enums = enums;
        _records = records;
        _unions = new UnionBuilder(registry, (member, caseContext) => Resolve(member, caseContext, SchemaPosition.Element, allowUnion: false));
    }

    /// <summary>
    /// The type of a whole body: a combination of schemas is a record, a list and a map of free keys keep their collection, and anything else resolves like a property.
    /// </summary>
    public string ResolveRootSchema(IOpenApiSchema schema, TypeContext context)
        => ResolveRoot(schema, context).Name;

    /// <summary>
    /// The type of an item of a whole body that is a list, or of a value of one that is a map, marked nullable when the schema allows null.
    /// </summary>
    public string ResolveRootElement(IOpenApiSchema schema, TypeContext context)
        => ElementName(ResolveRoot(schema, context));

    private ResolvedType ResolveRoot(IOpenApiSchema schema, TypeContext context)
    {
        ArgumentNullException.ThrowIfNull(schema);
        ArgumentNullException.ThrowIfNull(context);

        if (schema is not OpenApiSchemaReference)
        {
            if (IsComposite(schema))
            {
                ObjectNode composite = _records.CompositeNode(schema);
                context.AddDependency(composite.TypeName);
                return new ResolvedType() { Name = composite.TypeName, IsNullable = schema.Type.GetValueOrDefault().HasFlag(JsonSchemaType.Null) };
            }

            if (schema.Type is { } type && type.HasFlag(JsonSchemaType.Array) && schema.Items is not null)
                return new ResolvedType() { Name = $"{ListPrefix}{ResolveRootElement(schema.Items, context)}>", IsNullable = type.HasFlag(JsonSchemaType.Null) };

            if (schema.Type is { } objectType && objectType.HasFlag(JsonSchemaType.Object) && schema.AdditionalProperties is not null && schema.Properties is not { Count: > 0 })
                return new ResolvedType() { Name = $"{MapPrefix}{ResolveRootElement(schema.AdditionalProperties, context)}>", IsNullable = objectType.HasFlag(JsonSchemaType.Null) };
        }

        return Resolve(schema, context, SchemaPosition.Body, allowUnion: false);
    }

    /// <summary>
    /// The type of a schema.
    /// </summary>
    /// <param name="schema">The schema.</param>
    /// <param name="context">Where the schema is resolved.</param>
    /// <param name="position">Where the schema stands in the model.</param>
    public ResolvedType Resolve(IOpenApiSchema schema, TypeContext context, SchemaPosition position)
        => Resolve(schema, context, position, allowUnion: true);

    /// <summary>
    /// Refuses <c language="text">DateTime</c> as the type of a schema, because a point in time of the models is a <see cref="DateTimeOffset"/>, which keeps its offset.
    /// </summary>
    /// <param name="type">The type that a schema resolved to.</param>
    /// <param name="context">Where the schema was resolved.</param>
    /// <returns>The same type.</returns>
    /// <exception cref="InvalidOperationException">The type is <c language="text">DateTime</c>.</exception>
    internal static ResolvedType RefuseDateTime(ResolvedType type, TypeContext context)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(context);

        return (string.Equals(type.Name, "DateTime", StringComparison.Ordinal))
            ? throw new InvalidOperationException($"The schema of {context.OwnerKey}.{context.PropertyName} resolves to DateTime. Map a point in time to DateTimeOffset.")
            : type;
    }

    /// <summary>
    /// Refuses an inline type that is a whole body, or a part of one that is no record, because such a type takes its name from a property.
    /// </summary>
    /// <param name="context">Where the schema is resolved.</param>
    /// <exception cref="InvalidOperationException">The context has no property.</exception>
    internal static void EnsureInProperty(TypeContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.PropertyName.Length is 0)
            throw new InvalidOperationException($"The body of {context.OwnerKey} holds an inline object or enum, which has no property to take its name from. Add a component schema for it with a patch.");
    }

    private ResolvedType Resolve(IOpenApiSchema schema, TypeContext context, SchemaPosition position, bool allowUnion)
        => RefuseDateTime(ResolveUnchecked(schema, context, position, allowUnion), context);

    private ResolvedType ResolveUnchecked(IOpenApiSchema schema, TypeContext context, SchemaPosition position, bool allowUnion)
    {
        bool nullable = false;
        IOpenApiSchema current = schema;
        while (true)
        {
            if (current is OpenApiSchemaReference reference)
                return ResolveReference(ModelRegistry.IdOf(reference), nullable, context, position, allowUnion);

            IList<IOpenApiSchema>? members = CompositionMembers(current);
            if (members is null)
                break;

            nullable |= current.Type.GetValueOrDefault().HasFlag(JsonSchemaType.Null);

            List<IOpenApiSchema> real = [];
            foreach (IOpenApiSchema member in members)
            {
                if (IsNullMember(member))
                {
                    nullable = true;
                }
                else
                {
                    real.Add(member);
                }
            }

            if (real.Count is not 1)
            {
                return (real.Count is > 1)
                    ? ResolveSeveralMembers(real, nullable, context, allowUnion)
                    : new ResolvedType() { Name = JsonElementName, IsNullable = true };
            }

            current = real[0];
        }

        return ResolveLeaf(current, nullable, context, position, allowUnion);
    }

    private ResolvedType ResolveSeveralMembers(IReadOnlyList<IOpenApiSchema> members, bool nullable, TypeContext context, bool allowUnion)
    {
        ResolvedType? union = (allowUnion) ? _unions.TryBuild(members, nullable, context) : null;

        if (union is null && !allowUnion)
            _registry.Report.Add(UnreadCompositionsTopic, $"{context.OwnerKey}.{context.PropertyName}: the schema is the root of a body or the value of a dictionary, where a union is not written");

        return union ?? new ResolvedType() { Name = JsonElementName, IsNullable = true };
    }

    private static bool IsComposite(IOpenApiSchema schema)
        => schema.AllOf is { Count: > 1 } && schema.Properties is not { Count: > 0 } && schema.AllOf.All(static member => member is OpenApiSchemaReference);

    private ResolvedType ResolveLeaf(IOpenApiSchema current, bool nullable, TypeContext context, SchemaPosition position, bool allowUnion)
    {
        JsonSchemaType type = current.Type.GetValueOrDefault();
        if (type.HasFlag(JsonSchemaType.Null))
        {
            nullable = true;
            type &= ~JsonSchemaType.Null;
        }

        if (current.Enum is not { Count: > 0 } && UnionBuilder.SplitByType(current, type) is { Count: > 1 } several)
            return ResolveSeveralMembers(several, nullable, context, allowUnion);

        if (current.Enum is { Count: > 0 })
            return _enums.ResolveInline(current, context, nullable);

        if (type.HasFlag(JsonSchemaType.Boolean))
            return new ResolvedType() { Name = "bool", IsNullable = nullable };

        if (type.HasFlag(JsonSchemaType.Integer))
        {
            if (position is not SchemaPosition.Element && IsUnixSeconds(current, context))
            {
                _registry.Report.Add("Unix-second integers read as DateTimeOffset", $"{context.OwnerKey}.{context.PropertyName}");
                return new ResolvedType() { Name = DateTimeOffsetName, IsNullable = nullable, Converter = UnixSecondsConverterName };
            }

            return new ResolvedType() { Name = "long", IsNullable = nullable };
        }

        if (type.HasFlag(JsonSchemaType.Number))
            return new ResolvedType() { Name = "double", IsNullable = nullable };

        if (type.HasFlag(JsonSchemaType.String))
            return ResolveString(current, nullable);

        if (type.HasFlag(JsonSchemaType.Array))
        {
            ResolvedType item = (current.Items is null)
                ? new ResolvedType() { Name = JsonElementName, IsNullable = false }
                : Resolve(current.Items, context, SchemaPosition.Element, allowUnion);

            return new ResolvedType() { Name = $"{ListPrefix}{ElementName(item)}>", IsNullable = nullable };
        }

        return (type.HasFlag(JsonSchemaType.Object))
            ? ResolveObject(current, context, nullable, position)
            : ResolveUntyped(current, context);
    }

    /// <summary>
    /// The type of a schema that names no type: any value, unless the schema has a shape, for which a patch has to add the type.
    /// </summary>
    private static ResolvedType ResolveUntyped(IOpenApiSchema current, TypeContext context)
    {
        return (current.Properties is { Count: > 0 } || current.Items is not null || current.AdditionalProperties is not null)
            ? throw new InvalidOperationException($"The schema of {PlaceOf(context)} has properties, items or additionalProperties but no type. Add the type with a patch.")
            : new ResolvedType() { Name = JsonElementName, IsNullable = true };
    }

    /// <summary>
    /// The place of a schema for a message, with the component that a reference led to, because a patch corrects that one.
    /// </summary>
    private static string PlaceOf(TypeContext context)
    {
        string place = $"{context.OwnerKey}.{context.PropertyName}".TrimEnd('.');

        return (context.Aliases.Count is 0) ? place : $"{place}, through the component {context.Aliases[^1]},";
    }

    /// <summary>
    /// Gets the type name of a list item or a dictionary value, marked nullable when the item schema allows null.
    /// <see cref="System.Text.Json.JsonElement"/> already holds a JSON null, so it is never marked.
    /// </summary>
    /// <param name="item">The type of the item.</param>
    private static string ElementName(ResolvedType item)
    {
        return (item.IsNullable && !string.Equals(item.Name, JsonElementName, StringComparison.Ordinal))
            ? $"{item.Name}?"
            : item.Name;
    }

    private ResolvedType ResolveObject(IOpenApiSchema schema, TypeContext context, bool nullable, SchemaPosition position)
    {
        if (schema.Properties is { Count: > 0 })
        {
            EnsureInProperty(context);
            ObjectNode node = _records.InlineObjectNode(schema, context, position is SchemaPosition.Element);
            context.AddDependency(node.TypeName);
            return new ResolvedType() { Name = node.TypeName, IsNullable = nullable };
        }

        string valueType = (schema.AdditionalProperties is null)
            ? JsonElementName
            : ElementName(Resolve(schema.AdditionalProperties, context, SchemaPosition.Element, allowUnion: false));

        string dictionary = $"{MapPrefix}{valueType}>";
        if (position is not SchemaPosition.Property)
            return new ResolvedType() { Name = dictionary, IsNullable = nullable };

        _registry.AddContextType(dictionary);
        return new ResolvedType() { Name = dictionary, IsNullable = nullable, Converter = $"{PhpEmptyArrayDictionaryConverterName}<{valueType}>" };
    }

    private ResolvedType ResolveReference(string id, bool nullable, TypeContext context, SchemaPosition position, bool allowUnion)
    {
        ModelRegistry.EnsureNotWebInterface(id);
        _registry.MarkTouched(id);
        IOpenApiSchema target = _registry.Schemas[id];
        nullable |= target.Type.GetValueOrDefault().HasFlag(JsonSchemaType.Null);
        if (target.Enum is { Count: > 0 })
        {
            if (GeneratorRules.OpenSetEnums.Contains(id))
                return new ResolvedType() { Name = "string", IsNullable = nullable || EnumBuilder.AllowsNull(target) };

            EnumNode enumNode = _enums.ForSchema(id);
            context.AddDependency(enumNode.TypeName);
            return new ResolvedType() { Name = enumNode.TypeName, IsNullable = nullable || EnumBuilder.AllowsNull(target) };
        }

        if (ModelRegistry.IsObjectSchema(target))
        {
            ObjectNode node = (context.ForRequest) ? _records.RequestTwin(id) : _records.ResponseNode(id);

            context.AddDependency(node.TypeName);
            return new ResolvedType() { Name = node.TypeName, IsNullable = nullable };
        }

        if (context.Aliases.Contains(id, StringComparer.Ordinal))
            throw new InvalidOperationException($"The schema {id} refers to itself through lists, maps or compositions without a record in between, which no C# type can express. Correct it with a patch.");

        ResolvedType resolved = Resolve(target, context with { Aliases = [.. context.Aliases, id] }, position, allowUnion);
        return resolved with { IsNullable = resolved.IsNullable || nullable };
    }

    private static IList<IOpenApiSchema>? CompositionMembers(IOpenApiSchema schema)
    {
        return schema switch
        {
            { OneOf: { Count: > 0 } oneOf } => oneOf,
            { AnyOf: { Count: > 0 } anyOf } => anyOf,
            { AllOf: { Count: > 0 } allOf, Properties: not { Count: > 0 } } => allOf,
            _ => null
        };
    }

    /// <summary>
    /// Whether a member of a composition stands for null alone.
    /// </summary>
    internal static bool IsNullMember(IOpenApiSchema member)
    {
        return member is not OpenApiSchemaReference
            && (member.Type is JsonSchemaType.Null
                || (member.Enum is { Count: 1 } && IsNullValue(member.Enum[0])));
    }

    /// <summary>
    /// Whether a value of an enum is null, for which the OpenAPI reader puts a marker text.
    /// </summary>
    internal static bool IsNullValue(JsonNode? value)
        => value is null || (value is JsonValue marker && marker.TryGetValue(out string? text) && text.StartsWith(NullSentinelPrefix, StringComparison.Ordinal));

    private static ResolvedType ResolveString(IOpenApiSchema current, bool nullable)
    {
        string stringName = (string.Equals(current.Format, DateTimeFormat, StringComparison.Ordinal))
            ? DateTimeOffsetName
            : "string";

        return new ResolvedType() { Name = stringName, IsNullable = nullable };
    }

    private static bool IsUnixSeconds(IOpenApiSchema schema, TypeContext context)
    {
        string name = context.PropertyName;
        string description = schema.Description ?? string.Empty;
        return GeneratorRules.UnixSecondNames.Contains(name)
            || GeneratorRules.UnixSecondSuffixes.Any(suffix => name.EndsWith(suffix, StringComparison.Ordinal))
            || GeneratorRules.UnixSecondPhrases.Any(phrase => description.Contains(phrase, StringComparison.OrdinalIgnoreCase));
    }
}
