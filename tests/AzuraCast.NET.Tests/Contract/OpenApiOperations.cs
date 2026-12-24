using System.Collections.Generic;
using System.Net.Http;

using Microsoft.OpenApi;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Lists the operations of an OpenAPI document with the path template they belong to.
/// </summary>
internal static class OpenApiOperations
{
    /// <summary>
    /// The number of operations that the patched document of the pinned AzuraCast version holds.
    /// </summary>
    internal const int OperationCount = 270;

    public static List<OpenApiOperationEntry> List(OpenApiDocument document)
    {
        List<OpenApiOperationEntry> operations = [];
        foreach ((string template, IOpenApiPathItem pathItem) in document.Paths)
        {
            if (pathItem.Operations is null)
                continue;

            foreach ((HttpMethod method, OpenApiOperation operation) in pathItem.Operations)
            {
                operations.Add(new OpenApiOperationEntry(template, method, pathItem, operation));
            }
        }

        return operations;
    }
}
