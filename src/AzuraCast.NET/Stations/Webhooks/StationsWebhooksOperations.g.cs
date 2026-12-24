// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/Webhooks</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsWebhooksOperations
{
    /// <summary>
    /// Create a new web hook.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/webhooks</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationWebhookCreateRequest, AzuraCastStationWebhook> AddWebhook { get; } = new
    (
        operationId: "addWebhook",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/webhooks",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationWebhookCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationWebhook
    );

    /// <summary>
    /// Duplicate a single web hook.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/webhook/{id}/clone</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationWebhook> CloneWebhook { get; } = new
    (
        operationId: "cloneWebhook",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/webhook/{id}/clone",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationWebhook
    );

    /// <summary>
    /// Delete a single web hook.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/webhook/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteWebhook { get; } = new
    (
        operationId: "deleteWebhook",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/webhook/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update details of a single web hook.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/webhook/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationWebhookUpdateRequest, AzuraCastStatus> EditWebhook { get; } = new
    (
        operationId: "editWebhook",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/webhook/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationWebhookUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single web hook.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/webhook/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationWebhook> GetWebhook { get; } = new
    (
        operationId: "getWebhook",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/webhook/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationWebhook
    );

    /// <summary>
    /// View a specific webhook test dispatch log contents.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/webhook/{id}/test-log/{path}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastLogContents> GetWebhookTestLog { get; } = new
    (
        operationId: "getWebhookTestLog",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/webhook/{id}/test-log/{path}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer),
            new(name: "path", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "position", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastLogContents
    );

    /// <summary>
    /// List all current web hooks.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/webhooks</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationWebhook>> GetWebhooks { get; } = new
    (
        operationId: "getWebhooks",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/webhooks",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationWebhook
    );

    /// <summary>
    /// List all current web hooks.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/webhooks</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationWebhook>> GetWebhooksPage { get; } = new
    (
        operationId: "getWebhooks",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/webhooks",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationWebhook
    );

    /// <summary>
    /// Send a test dispatch of a webhook with the current Now Playing data for the station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/webhook/{id}/test</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastTaskWithLog> PutStationWebhookTest { get; } = new
    (
        operationId: "putStationWebhookTest",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/webhook/{id}/test",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastTaskWithLog
    );

    /// <summary>
    /// Toggle the enabled/disabled status of a webhook.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/webhook/{id}/toggle</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> PutStationWebhookToggle { get; } = new
    (
        operationId: "putStationWebhookToggle",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/webhook/{id}/toggle",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
