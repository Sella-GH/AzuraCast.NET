using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Turns the description of an operation that the document marks with <c language="text">x-pagedAnswer</c> into one for the whole list and one for a page of it.
/// </summary>
internal static class PagedOperations
{
    private const string ExtensionName = "x-pagedAnswer";
    private const string MemberSuffix = "Page";

    private static readonly string[] PagingParameters = ["per_page", "page"];

    /// <summary>
    /// The descriptions of one operation.
    /// </summary>
    /// <param name="operation">The operation of the document.</param>
    /// <param name="node">The description of the operation with all its parameters.</param>
    /// <param name="builder">The builder that registers the page type in the JSON context.</param>
    /// <returns>The description alone for an operation without the mark. Otherwise the description without the paging parameters and the description of a page.</returns>
    /// <exception cref="InvalidOperationException">The mark has an unknown value, a paging parameter is missing or the answer is no JSON list.</exception>
    public static IReadOnlyList<OperationNode> Expand(OpenApiOperation operation, OperationNode node, ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(builder);

        if (operation.Extensions is null || !operation.Extensions.TryGetValue(ExtensionName, out IOpenApiExtension? extension))
            return [node];

        if (extension is not JsonNodeExtension { Node: JsonValue value } || !value.TryGetValue(out bool isPaged) || !isPaged)
            throw new InvalidOperationException($"{node.OperationId}: {ExtensionName} has an unknown value. It takes only true.");

        string[] missing = [.. PagingParameters.Where(name => !node.Parameters.Any(parameter => parameter.Location is RequestParameterLocation.Query && string.Equals(parameter.Name, name, StringComparison.Ordinal)))];
        if (missing.Length is > 0)
            throw new InvalidOperationException($"{node.OperationId}: the operation has {ExtensionName} without the query parameter {string.Join(" and ", missing)}.");

        if (node.ResponseKind is not ResponseKind.Json || node.ResponseTypeName?.StartsWith(TypeResolver.ListPrefix, StringComparison.Ordinal) is not true)
            throw new InvalidOperationException($"{node.OperationId}: the operation has {ExtensionName}, but its answer is no JSON list.");

        string itemType = node.ResponseTypeName[TypeResolver.ListPrefix.Length..^1];
        OperationNode whole = node with { Parameters = [.. node.Parameters.Where(static parameter => !IsPaging(parameter))] };
        OperationNode page = node with { MemberName = node.MemberName + MemberSuffix, ResponseTypeName = builder.RegisterPageType(itemType), IsPage = true };
        return [whole, page];
    }

    private static bool IsPaging(ParameterNode parameter)
        => parameter.Location is RequestParameterLocation.Query && PagingParameters.Contains(parameter.Name, StringComparer.Ordinal);
}
