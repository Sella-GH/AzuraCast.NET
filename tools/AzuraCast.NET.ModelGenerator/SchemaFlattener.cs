using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Flattens the schemas of a record, with every schema that they combine, into one list of properties.
/// </summary>
internal sealed class SchemaFlattener
{
    private readonly ModelRegistry _registry;

    public SchemaFlattener(ModelRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);

        _registry = registry;
    }

    /// <summary>
    /// The properties of the schemas in declaration order, in which a later schema replaces a property of an earlier one.
    /// </summary>
    public IReadOnlyList<FlatProperty> Flatten(IReadOnlyList<(IOpenApiSchema Schema, string Origin)> sources)
    {
        ArgumentNullException.ThrowIfNull(sources);

        List<string> order = [];
        Dictionary<string, (IOpenApiSchema Schema, string Origin)> properties = [with(StringComparer.Ordinal)];
        HashSet<string> required = [with(StringComparer.Ordinal)];
        HashSet<string> responseRequired = [with(StringComparer.Ordinal)];
        foreach ((IOpenApiSchema schema, string origin) in sources)
        {
            FlattenInto(schema, origin, properties, order, required, responseRequired);
        }

        // A name that matches no property would be a silent no-op, and the property would stay nullable although a patch claims evidence for it.
        string[] unmatched = [.. responseRequired.Where(name => !properties.ContainsKey(name)).Order(StringComparer.Ordinal)];
        if (unmatched.Length is > 0)
            throw new InvalidOperationException($"x-responseRequired of {string.Join(" + ", sources.Select(static source => source.Origin))} lists {string.Join(", ", unmatched.Select(static name => $"'{name}'"))}, which match no property of the flattened schema.");

        List<FlatProperty> result = [with(order.Count)];
        foreach (string name in order)
        {
            (IOpenApiSchema schema, string origin) = properties[name];
            FlatProperty flat = new() { WireName = name, Schema = schema, Origin = origin, IsRequired = required.Contains(name), IsRequiredInResponse = responseRequired.Contains(name) };
            result.Add(flat);
        }

        return result;
    }

    private void FlattenInto(IOpenApiSchema schema, string origin, Dictionary<string, (IOpenApiSchema Schema, string Origin)> properties, List<string> order, HashSet<string> required, HashSet<string> responseRequired)
    {
        if (schema is OpenApiSchemaReference reference)
        {
            string id = ModelRegistry.IdOf(reference);
            ModelRegistry.EnsureNotWebInterface(id);
            _registry.MarkTouched(id);
            FlattenInto(_registry.Schemas[id], id, properties, order, required, responseRequired);
            return;
        }

        if (schema.Required is not null)
        {
            foreach (string name in schema.Required)
            {
                required.Add(name);
            }
        }

        if (schema.Extensions is not null && schema.Extensions.TryGetValue("x-responseRequired", out IOpenApiExtension? extension) && extension is JsonNodeExtension { Node: JsonArray names })
        {
            foreach (JsonNode? name in names)
            {
                responseRequired.Add(name?.GetValue<string>() ?? throw new InvalidOperationException("An x-responseRequired list has a null name."));
            }
        }

        if (schema.AllOf is not null)
        {
            foreach (IOpenApiSchema member in schema.AllOf)
            {
                FlattenInto(member, origin, properties, order, required, responseRequired);
            }
        }

        if (schema.Properties is not null)
        {
            foreach ((string name, IOpenApiSchema property) in schema.Properties)
            {
                if (!properties.ContainsKey(name))
                    order.Add(name);

                properties[name] = (property, origin);
            }
        }
    }
}
