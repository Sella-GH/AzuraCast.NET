// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public;
#pragma warning restore CA1716

/// <summary>
/// The request descriptions of the operations of the <c language="text">Public</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class PublicOperations
{
    /// <summary>
    /// Returns the OpenAPI specification document for this installation.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /openapi.yml</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, string> GetOpenApiSpec { get; } = new
    (
        operationId: "getOpenApiSpec",
        method: HttpMethod.Get,
        pathTemplate: "/openapi.yml",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Text,
        responseTypeInfo: null
    );

    /// <summary>
    /// Returns an affirmative response if the API is active.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /status</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastSystemStatus> GetStatus { get; } = new
    (
        operationId: "getStatus",
        method: HttpMethod.Get,
        pathTemplate: "/status",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastSystemStatus
    );

    /// <summary>
    /// The <c language="text">getTime</c> operation of the AzuraCast API.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /time</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastTime> GetTime { get; } = new
    (
        operationId: "getTime",
        method: HttpMethod.Get,
        pathTemplate: "/time",
        scope: AzuraCastOperationScope.Public,
        sendsApiKey: false,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastTime
    );
}
