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
/// Builds the enums: one for each enum schema of the document and one for each inline enum of a property.
/// </summary>
internal sealed class EnumBuilder
{
    private readonly ModelRegistry _registry;

    public EnumBuilder(ModelRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);

        _registry = registry;
    }

    /// <summary>
    /// The enum of an enum schema, built on first use.
    /// </summary>
    public EnumNode ForSchema(string id)
    {
        string typeName = NameConverter.ToEnumTypeName(id);
        IOpenApiSchema schema = _registry.Schemas[id];
        List<JsonNode> values = ValuesOf(schema, id);
        if (_registry.Enums.TryGetValue(typeName, out EnumNode? existing))
        {
            EnsureSameValues(existing, values, id);
            return existing;
        }

        _registry.MarkTouched(id);
        List<string> names = [];
        if (schema.Extensions is not null && schema.Extensions.TryGetValue("x-enumNames", out IOpenApiExtension? extension) && extension is JsonNodeExtension { Node: JsonArray array })
        {
            // The names stand at the indices of the listed values, so the name of a null goes with it
            for (int index = 0; index < array.Count; index++)
            {
                if (index < schema.Enum!.Count && TypeResolver.IsNullValue(schema.Enum[index]))
                    continue;

                names.Add(array[index]?.GetValue<string>() ?? throw new InvalidOperationException($"The enum {id} has a null name."));
            }
        }

        bool isInteger = IsInteger(values);
        return Add(typeName, DescriptionOf(schema), isInteger, MembersOf(values, isInteger, names, id));
    }

    /// <summary>
    /// The type of an inline enum of a property: a string for an enum with one value, otherwise an enum built on first use.
    /// </summary>
    public ResolvedType ResolveInline(IOpenApiSchema schema, TypeContext context, bool nullable)
    {
        string key = $"{context.OwnerKey}.{context.PropertyName}";
        List<JsonNode> values = ValuesOf(schema, key);
        nullable |= AllowsNull(schema);
        if (values.Count is 1 && values[0] is JsonValue single && single.TryGetValue(out string? only))
        {
            _registry.Report.Add("Single-value inline enums read as strings", $"{key} = {only}");
            return new ResolvedType() { Name = "string", IsNullable = nullable };
        }

        TypeResolver.EnsureInProperty(context);
        string typeName = (GeneratorRules.InlineEnumNames.TryGetValue(key, out string? named))
            ? named
            : GeneratorRules.TypePrefix + NameConverter.WithoutPrefix(context.OwnerTypeName) + NameConverter.ToPascalCase(context.PropertyName);

        if (_registry.Enums.TryGetValue(typeName, out EnumNode? existing))
        {
            EnsureSameValues(existing, values, key);
        }
        else
        {
            _registry.Report.Add("Inline enums given a type", $"{key} -> {typeName}");
            bool isInteger = IsInteger(values);
            IReadOnlyList<string> names = [];
            if (isInteger)
            {
                if (!GeneratorRules.IntegerEnumMemberNames.TryGetValue(key, out IReadOnlyList<string>? listed) || listed.Count != values.Count)
                    throw new InvalidOperationException(string.Create(CultureInfo.InvariantCulture, $"The inline integer enum {key} has no member names for each of its {values.Count} values. Add them to GeneratorRules.IntegerEnumMemberNames."));

                names = listed;
            }

            Add(typeName, DescriptionOf(schema), isInteger, MembersOf(values, isInteger, names, key));
        }

        context.Dependencies.Add(typeName);
        return new ResolvedType() { Name = typeName, IsNullable = nullable };
    }

    /// <summary>
    /// Whether the values of an enum schema hold <see langword="null"/>, which makes the type nullable and is no member.
    /// </summary>
    public static bool AllowsNull(IOpenApiSchema schema)
    {
        ArgumentNullException.ThrowIfNull(schema);

        return schema.Enum?.Any(TypeResolver.IsNullValue) is true;
    }

    private static List<JsonNode> ValuesOf(IOpenApiSchema schema, string owner)
    {
        List<JsonNode> values = [.. schema.Enum!.Where(static value => !TypeResolver.IsNullValue(value))];
        return (values.Count is 0)
            ? throw new InvalidOperationException($"The enum {owner} lists no value but null. Correct it with a patch.")
            : values;
    }

    /// <summary>
    /// Stops the generator when a second enum with other values gets the name of a built one, because one of the two would silently take the members of the other.
    /// </summary>
    private static void EnsureSameValues(EnumNode existing, List<JsonNode> values, string owner)
    {
        if (existing.Members.Select(static member => member.WireValue).SequenceEqual(values.Select(static value => value.ToString()), StringComparer.Ordinal))
            return;

        throw new InvalidOperationException($"The type name {existing.TypeName} is derived for two enums with different values, the second one of {owner}. Add a name to GeneratorRules.");
    }

    private static bool IsInteger(List<JsonNode> values)
        => values[0]?.GetValueKind() is JsonValueKind.Number;

    private static string? DescriptionOf(IOpenApiSchema schema)
        => (string.IsNullOrWhiteSpace(schema.Description)) ? null : XmlDocText.ToXmlText(schema.Description);

    /// <summary>
    /// The members of an enum: a member takes the name at its index when there is one, otherwise <c language="text">Value</c> and the number for an integer and the PascalCase of the wire value for a string.
    /// </summary>
    private static List<EnumMember> MembersOf(List<JsonNode> values, bool isInteger, IReadOnlyList<string> names, string owner)
    {
        List<EnumMember> members = [with(values.Count)];
        for (int index = 0; index < values.Count; index++)
        {
            JsonNode value = values[index] ?? throw new InvalidOperationException($"The enum {owner} has a null value.");
            string? name = (index < names.Count) ? names[index] : null;

            if (isInteger)
            {
                if (!long.TryParse(value.ToJsonString(), CultureInfo.InvariantCulture, out long number))
                    throw new InvalidOperationException($"The enum {owner} lists the value {value.ToJsonString()}, which is no whole number. Correct it with a patch.");

                string text = number.ToString(CultureInfo.InvariantCulture);
                EnumMember member = new() { Name = name ?? "Value" + text, WireValue = text, IntegerValue = number };
                members.Add(member);
            }
            else
            {
                if (value is not JsonValue single || !single.TryGetValue(out string? wire))
                    throw new InvalidOperationException($"The enum {owner} lists the value {value.ToJsonString()}, which is no string. Correct it with a patch.");

                if (name is null && !wire.Any(char.IsAsciiLetterOrDigit))
                    throw new InvalidOperationException($"The enum {owner} lists the value {value.ToJsonString()}, which gives no member name. Name it in the x-enumNames of a component schema or correct it with a patch.");

                EnumMember member = new() { Name = name ?? NameConverter.ToPascalCase(wire), WireValue = wire, IntegerValue = null };
                members.Add(member);
            }
        }

        return members;
    }

    private EnumNode Add(string typeName, string? description, bool isInteger, List<EnumMember> members)
    {
        if (_registry.Objects.ContainsKey(typeName))
            throw new InvalidOperationException($"The type name {typeName} is used for an enum and for a record. Add a name to GeneratorRules.");

        string? duplicate = members.GroupBy(static member => member.Name, StringComparer.Ordinal).Where(static group => group.Skip(1).Any()).Select(static group => group.Key).FirstOrDefault();
        if (duplicate is not null)
            throw new InvalidOperationException($"The enum {typeName} has the member name {duplicate} twice.");

        EnumNode node = new() { TypeName = typeName, Description = description, IsInteger = isInteger, Members = members };
        _registry.AddEnum(node);
        return node;
    }
}
