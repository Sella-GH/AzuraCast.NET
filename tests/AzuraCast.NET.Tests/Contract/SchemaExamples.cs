using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Microsoft.OpenApi;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Finds every example of every inline schema, component schema and parameter of an OpenAPI document.
/// </summary>
internal static class SchemaExamples
{
    public static List<SchemaExample> Collect(OpenApiDocument document)
    {
        List<SchemaExample> examples = [];
        HashSet<IOpenApiSchema> visited = [with(ReferenceEqualityComparer.Instance)];

        foreach ((string name, IOpenApiSchema schema) in Entries(document.Components?.Schemas))
        {
            Visit(schema, "#/components/schemas/" + name, examples, visited);
        }

        foreach ((string name, IOpenApiParameter parameter) in Entries(document.Components?.Parameters))
        {
            VisitParameter(parameter, "#/components/parameters/" + name, examples, visited);
        }

        foreach (OpenApiOperationEntry entry in OpenApiOperations.List(document))
        {
            string location = $"{entry} ({entry.Operation.OperationId})";
            foreach (IOpenApiParameter parameter in entry.Operation.Parameters ?? [])
            {
                VisitParameter(parameter, location + " parameter", examples, visited);
            }

            foreach (IOpenApiMediaType mediaType in entry.Operation.RequestBody?.Content?.Values ?? [])
            {
                Visit(mediaType.Schema, location + " request body", examples, visited);
            }

            foreach ((string status, IOpenApiResponse response) in entry.Operation.Responses ?? [])
            {
                foreach (IOpenApiMediaType mediaType in response.Content?.Values ?? [])
                {
                    Visit(mediaType.Schema, $"{location} response {status}", examples, visited);
                }
            }
        }

        return examples;
    }

    private static IEnumerable<KeyValuePair<string, T>> Entries<T>(IDictionary<string, T>? dictionary)
        => dictionary ?? Enumerable.Empty<KeyValuePair<string, T>>();

    private static void VisitParameter(IOpenApiParameter parameter, string location, List<SchemaExample> examples, HashSet<IOpenApiSchema> visited)
    {
        if (parameter is OpenApiParameterReference)
            return;

        if (parameter.Example is not null)
            examples.Add(new SchemaExample(location + " " + parameter.Name, parameter.Schema?.Type, parameter.Example));

        Visit(parameter.Schema, location + " " + parameter.Name, examples, visited);
    }

    private static void Visit(IOpenApiSchema? schema, string location, List<SchemaExample> examples, HashSet<IOpenApiSchema> visited)
    {
        // A reference points at a component schema, which is visited under its own name.
        if (schema is null || schema is OpenApiSchemaReference || !visited.Add(schema))
            return;

#pragma warning disable CS0618 // The document is OpenAPI 3.0, whose example keyword the reader keeps in Example, while Examples holds the 3.1 keyword and stays empty (2026-12-10).
        if (schema.Example is not null)
            examples.Add(new SchemaExample(location, schema.Type, schema.Example));
#pragma warning restore CS0618

        foreach ((string name, IOpenApiSchema property) in Entries(schema.Properties))
        {
            Visit(property, $"{location}.{name}", examples, visited);
        }

        Visit(schema.Items, location + "[]", examples, visited);
        Visit(schema.AdditionalProperties, location + "{}", examples, visited);
        VisitAll(schema.AllOf, location + " allOf", examples, visited);
        VisitAll(schema.OneOf, location + " oneOf", examples, visited);
        VisitAll(schema.AnyOf, location + " anyOf", examples, visited);
    }

    private static void VisitAll(IList<IOpenApiSchema>? schemas, string location, List<SchemaExample> examples, HashSet<IOpenApiSchema> visited)
    {
        if (schemas is null)
            return;

        for (int index = 0; index < schemas.Count; index++)
        {
            Visit(schemas[index], location + "[" + index.ToString(CultureInfo.InvariantCulture) + "]", examples, visited);
        }
    }
}
