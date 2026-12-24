using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Gives the type resolver the records that a schema stands for, building each on first use: the response record of a component schema, its request form, the record of an object schema without a name of its own, and the record that combines the schemas of an <c language="text">allOf</c> list.
/// </summary>
internal interface IRecordSource
{
    ObjectNode ResponseNode(string id);
    ObjectNode RequestTwin(string id);
    ObjectNode InlineObjectNode(IOpenApiSchema schema, TypeContext context, bool isItem);
    ObjectNode CompositeNode(IOpenApiSchema schema);
}
