using System.Net.Http;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api.Operations;

namespace AzuraCast.NET.Tests;

/// <summary>
/// The request descriptions that the tests send in place of generated ones.
/// </summary>
internal static class HttpTestDescriptions
{
    /// <summary>
    /// Describes a public operation without a body or a parameter.
    /// </summary>
    /// <typeparam name="TResponse">The type that the answer is read into.</typeparam>
    /// <param name="operationId">The identifier of the operation.</param>
    /// <param name="method">The HTTP method of the operation.</param>
    /// <param name="pathTemplate">The path of the operation.</param>
    /// <param name="responseKind">The kind of answer that the operation gets.</param>
    /// <param name="responseTypeInfo">The JSON type information of the answer, or <see langword="null"/> for an answer that is no JSON.</param>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, TResponse> Describe<TResponse>(string operationId, HttpMethod method, string pathTemplate, AzuraCastResponseKind responseKind, JsonTypeInfo<TResponse>? responseTypeInfo = null)
        => new
        (
            operationId: operationId,
            method: method,
            pathTemplate: pathTemplate,
            scope: AzuraCastOperationScope.Public,
            sendsApiKey: false,
            parameters: [],
            bodyKind: AzuraCastBodyKind.None,
            formParts: [],
            bodyTypeInfo: null,
            responseKind: responseKind,
            responseTypeInfo: responseTypeInfo
        );
}
