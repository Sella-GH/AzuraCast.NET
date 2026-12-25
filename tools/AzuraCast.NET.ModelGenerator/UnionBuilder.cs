using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Builds the C# 15 unions of the schemas that allow several kinds of value (<c language="text">oneOf</c> or <c language="text">anyOf</c> with more than one member that is not null).
/// System.Text.Json reads a union by the kind of the JSON token, so a union is built only when each case has a kind of its own and every case is one that the serialiser supports.
/// Otherwise the property stays a <c language="text">JsonElement</c>.
/// </summary>
internal sealed class UnionBuilder
{
    private const string NullCaseReason = "a case allows null";

    /// <summary>
    /// The kind of JSON token of each type of a schema, where the first type that a schema has decides.
    /// </summary>
    private static readonly (JsonSchemaType Type, JsonTokenKind Kind)[] TokenKinds =
    [
        (JsonSchemaType.Boolean, JsonTokenKind.Boolean),
        (JsonSchemaType.Integer, JsonTokenKind.Number),
        (JsonSchemaType.Number, JsonTokenKind.Number),
        (JsonSchemaType.String, JsonTokenKind.String),
        (JsonSchemaType.Array, JsonTokenKind.Array),
        (JsonSchemaType.Object, JsonTokenKind.Object)
    ];

    private readonly ModelRegistry _registry;
    private readonly Func<IOpenApiSchema, TypeContext, ResolvedType> _resolveCase;

    /// <summary>
    /// Creates a builder that adds the unions it finds to a registry.
    /// </summary>
    /// <param name="registry">The registry the unions are added to.</param>
    /// <param name="resolveCase">Resolves the schema of one case to its C# type, without building a union of its own.</param>
    public UnionBuilder(ModelRegistry registry, Func<IOpenApiSchema, TypeContext, ResolvedType> resolveCase)
    {
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(resolveCase);

        _registry = registry;
        _resolveCase = resolveCase;
    }

    /// <summary>
    /// The type of a property whose schema allows several kinds of value: the union, or <see langword="null"/> when the cases do not allow a union (the reason goes into the report).
    /// </summary>
    /// <param name="members">The members of the composition that are not null.</param>
    /// <param name="nullable">Whether the composition also allows null.</param>
    /// <param name="context">Where the schema is resolved.</param>
    public ResolvedType? TryBuild(IReadOnlyList<IOpenApiSchema> members, bool nullable, TypeContext context)
    {
        ArgumentNullException.ThrowIfNull(members);
        ArgumentNullException.ThrowIfNull(context);

        string where = $"{context.OwnerKey}.{context.PropertyName}";
        string label = (context.ForRequest) ? where + " (request)" : where;

        List<JsonTokenKind>? kinds = KindsOf(members, label);
        if (kinds is null)
            return null;

        HashSet<string> dependencies = [with(StringComparer.Ordinal)];
        TypeContext caseContext = context with { AddDependency = name => dependencies.Add(name) };
        List<UnionCase> cases = [];
        for (int index = 0; index < members.Count; index++)
        {
            IOpenApiSchema member = members[index];
            ResolvedType type = _resolveCase(member, caseContext);
            if (type.IsNullable || type.Converter is not null || string.Equals(type.Name, TypeResolver.JsonElementName, StringComparison.Ordinal))
                throw new InvalidOperationException($"The case {index.ToString(CultureInfo.InvariantCulture)} of {label} is read as {type.Name}, which a union case cannot be. Teach UnionBuilder.KindOf to refuse it.");

            UnionCase unionCase = new() { TypeName = type.Name, Kind = kinds[index], Description = DescriptionOf(member), Direction = DirectionOf(member) };
            cases.Add(unionCase);
        }

        string typeName = GeneratorRules.TypePrefix + string.Join("Or", cases.Select(static unionCase => CaseWord(unionCase.TypeName)));
        UnionNode? node = _registry.Unions.Values.FirstOrDefault(existing => HaveSameCases(existing.Cases, cases));
        if (node is null)
        {
            if (_registry.Objects.ContainsKey(typeName) || _registry.Enums.ContainsKey(typeName))
                throw new InvalidOperationException($"The type name {typeName} is used for a union and for another type. Add a name to GeneratorRules.");

            string alternatives = string.Join(" or ", cases.Select(static unionCase => XmlDocText.SeeCref(unionCase.TypeName)));
            node = new()
            {
                TypeName = typeName,
                Description = $"A value of the AzuraCast API that is {alternatives}, first used by {XmlDocText.Code(where)}.",
                Cases = cases,
                Dependencies = dependencies
            };
            _registry.AddUnion(node);
        }

        node.IsAccepted |= context.ForRequest;
        node.IsSent |= !context.ForRequest;

        _registry.Report.Add("Unions", $"{label} -> {node.TypeName}");

        context.AddDependency(node.TypeName);
        return new ResolvedType() { Name = node.TypeName, IsNullable = nullable };
    }

    /// <summary>
    /// The kind of JSON token of each member, or <see langword="null"/> with the reason in the report when a member has none or two members share one.
    /// </summary>
    private List<JsonTokenKind>? KindsOf(IReadOnlyList<IOpenApiSchema> members, string label)
    {
        List<JsonTokenKind> kinds = [];
        foreach (IOpenApiSchema member in members)
        {
            JsonTokenKind? kind = KindOf(member, out string reason);
            if (kind is null)
            {
                _registry.Report.Add(TypeResolver.UnreadCompositionsTopic, $"{label}: {reason}");
                return null;
            }

            if (kinds.Contains(kind.Value))
            {
                _registry.Report.Add(TypeResolver.UnreadCompositionsTopic, $"{label}: two cases are read from the same kind of JSON token ({kind.Value}), which System.Text.Json cannot tell apart");
                return null;
            }

            kinds.Add(kind.Value);
        }

        return kinds;
    }

    /// <summary>
    /// Whether two unions have the same case types, in whatever order: the properties that allow the same kinds of value then share one union.
    /// </summary>
    private static bool HaveSameCases(IEnumerable<UnionCase> left, IEnumerable<UnionCase> right)
        => left.Select(static unionCase => unionCase.TypeName).Order(StringComparer.Ordinal).SequenceEqual(right.Select(static unionCase => unionCase.TypeName).Order(StringComparer.Ordinal), StringComparer.Ordinal);

    /// <summary>
    /// The kind of JSON token a member is read from, or <see langword="null"/> with the reason when no union case can be made of it.
    /// The checks follow the types that <see cref="TypeResolver"/> builds from a schema.
    /// </summary>
    private JsonTokenKind? KindOf(IOpenApiSchema member, out string reason)
    {
        reason = string.Empty;
        IOpenApiSchema current = member;
        if (current is OpenApiSchemaReference reference)
        {
            string id = ModelRegistry.IdOf(reference);
            IOpenApiSchema target = _registry.Schemas[id];
            if (target.Type.GetValueOrDefault().HasFlag(JsonSchemaType.Null) || EnumBuilder.AllowsNull(target))
            {
                reason = NullCaseReason;
                return null;
            }

            if (target.Enum is { Count: > 0 })
                return (GeneratorRules.OpenSetEnums.Contains(id)) ? JsonTokenKind.String : KindOfEnum(target);

            if (ModelRegistry.IsObjectSchema(target))
            {
                if (target.Discriminator is null)
                    return JsonTokenKind.Object;

                reason = $"the case {id} is polymorphic, which a union does not support";
                return null;
            }

            current = target;
        }

        JsonSchemaType type = current.Type.GetValueOrDefault();
        if (current.OneOf is { Count: > 0 } || current.AnyOf is { Count: > 0 } || (current.AllOf is { Count: > 0 } && current.Properties is not { Count: > 0 }) || (current.Enum is not { Count: > 0 } && SplitByType(current, type) is { Count: > 1 }))
        {
            reason = "a case is itself a combination of schemas, which a union does not support";
            return null;
        }

        if (type.HasFlag(JsonSchemaType.Null) || EnumBuilder.AllowsNull(current))
        {
            reason = NullCaseReason;
            return null;
        }

        if (current.Enum is { Count: > 0 })
            return KindOfEnum(current);

        JsonTokenKind? kind = KindOfType(type);
        reason = (kind is null) ? "a case has no type" : string.Empty;

        return kind;
    }

    /// <summary>
    /// The members of a schema whose <c language="text">type</c> lists several types.
    /// The reader of the document turns a <c language="text">oneOf</c> or <c language="text">anyOf</c> of members that hold nothing but a type into such a schema, so it is the same composition.
    /// </summary>
    public static IReadOnlyList<IOpenApiSchema> SplitByType(IOpenApiSchema schema, JsonSchemaType type)
    {
        List<IOpenApiSchema> members = [];
        foreach (JsonSchemaType single in new[] { JsonSchemaType.String, JsonSchemaType.Integer, JsonSchemaType.Number, JsonSchemaType.Boolean, JsonSchemaType.Array, JsonSchemaType.Object }.Where(single => type.HasFlag(single)))
        {
            OpenApiSchema member = new() { Type = single };
            if (single is JsonSchemaType.String)
                member.Format = schema.Format;

            if (single is JsonSchemaType.Array)
                member.Items = schema.Items;

            if (single is JsonSchemaType.Object)
            {
                member.Properties = schema.Properties;
                member.AdditionalProperties = schema.AdditionalProperties;
            }

            members.Add(member);
        }

        return members;
    }

    /// <summary>
    /// The kind of JSON token of a schema of one type, or <see langword="null"/> when it has none.
    /// </summary>
    private static JsonTokenKind? KindOfType(JsonSchemaType type)
    {
        foreach ((JsonSchemaType flag, JsonTokenKind kind) in TokenKinds)
        {
            if (type.HasFlag(flag))
                return kind;
        }

        return null;
    }

    private static JsonTokenKind KindOfEnum(IOpenApiSchema schema)
    {
        JsonNode? first = schema.Enum!.FirstOrDefault();

        return (first?.GetValueKind() is JsonValueKind.Number) ? JsonTokenKind.Number : JsonTokenKind.String;
    }

    /// <summary>
    /// The description of a member that is written in the composition itself, as XML text, or <see langword="null"/> for none.
    /// </summary>
    private static string? DescriptionOf(IOpenApiSchema member)
    {
        return (member is not OpenApiSchemaReference && !string.IsNullOrWhiteSpace(member.Description))
            ? XmlDocText.WithFullStop(XmlDocText.ToXmlText(member.Description))
            : null;
    }

    /// <summary>
    /// The text of the <c language="text">readOnly</c> or <c language="text">writeOnly</c> mark of a member, or <see langword="null"/> without a mark.
    /// </summary>
    private static string? DirectionOf(IOpenApiSchema member)
    {
        return member switch
        {
            { WriteOnly: true } => "AzuraCast accepts this case in a request and never sends it.",
            { ReadOnly: true } => "AzuraCast sends this case in a response and never accepts it.",
            _ => null
        };
    }

    /// <summary>
    /// The word that stands for a case in the name of a union: <see langword="long"/> is <c language="text">Int64</c>, an item that can be null starts with <c language="text">Nullable</c>, a list ends in <c language="text">List</c> and a dictionary in <c language="text">Map</c>.
    /// </summary>
    private static string CaseWord(string typeName)
    {
        return typeName switch
        {
            _ when typeName.StartsWith(TypeResolver.ListPrefix, StringComparison.Ordinal) => CaseWord(typeName[TypeResolver.ListPrefix.Length..^1]) + "List",
            _ when typeName.StartsWith(TypeResolver.MapPrefix, StringComparison.Ordinal) => CaseWord(typeName[TypeResolver.MapPrefix.Length..^1]) + "Map",
            _ when typeName is [.., '?'] => "Nullable" + CaseWord(typeName[..^1]),
            _ => NameConverter.WithoutPrefix(NameConverter.ToClrName(typeName))
        };
    }
}
