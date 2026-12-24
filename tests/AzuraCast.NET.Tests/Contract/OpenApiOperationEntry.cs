using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

using Microsoft.OpenApi;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// One operation of an OpenAPI document with its path template and path item.
/// </summary>
/// <param name="template">The path template, for example <c language="text">/station/{station_id}</c>.</param>
/// <param name="method">The HTTP method.</param>
/// <param name="pathItem">The path item that holds the operation.</param>
/// <param name="operation">The operation.</param>
internal sealed class OpenApiOperationEntry(string template, HttpMethod method, IOpenApiPathItem pathItem, OpenApiOperation operation)
{
    public string Template { get; } = template;
    public HttpMethod Method { get; } = method;
    public IOpenApiPathItem PathItem { get; } = pathItem;
    public OpenApiOperation Operation { get; } = operation;

    /// <summary>
    /// Gets the parameters of the path item and of the operation.
    /// </summary>
    public IEnumerable<IOpenApiParameter> Parameters
        => (PathItem.Parameters ?? []).Concat(Operation.Parameters ?? []);

    /// <summary>
    /// Gets whether the document marks the operation with <c language="text">x-pagedAnswer</c>.
    /// </summary>
    public bool IsPaged
        => Operation.Extensions?.ContainsKey("x-pagedAnswer") is true;

    public override string ToString()
        => $"{Method} {Template}";
}
