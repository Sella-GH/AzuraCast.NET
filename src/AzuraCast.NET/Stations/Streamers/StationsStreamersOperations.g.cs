// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/Streamers</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsStreamersOperations
{
    /// <summary>
    /// Create a new Streamer/DJ account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/streamers</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationStreamerCreateRequest, AzuraCastStationStreamer> AddStreamer { get; } = new
    (
        operationId: "addStreamer",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/streamers",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationStreamerCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationStreamer
    );

    /// <summary>
    /// Delete a single Streamer/DJ account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/streamer/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStreamer { get; } = new
    (
        operationId: "deleteStreamer",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/streamer/{id}",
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
    /// Removes the default album art for a streamer.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/streamer/{id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStreamerArt { get; } = new
    (
        operationId: "deleteStreamerArt",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/streamer/{id}/art",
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
    /// Update details of a single Streamer/DJ account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/streamer/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationStreamerUpdateRequest, AzuraCastStatus> EditStreamer { get; } = new
    (
        operationId: "editStreamer",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/streamer/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationStreamerUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// List all broadcasts associated with the station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamers/broadcasts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationStreamerBroadcast>> GetStationAllBroadcasts { get; } = new
    (
        operationId: "getStationAllBroadcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamers/broadcasts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationStreamerBroadcast
    );

    /// <summary>
    /// List all broadcasts associated with the station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamers/broadcasts</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationStreamerBroadcast>> GetStationAllBroadcastsPage { get; } = new
    (
        operationId: "getStationAllBroadcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamers/broadcasts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationStreamerBroadcast
    );

    /// <summary>
    /// List all broadcasts associated with the specified streamer.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamer/{id}/broadcasts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationStreamerBroadcast>> GetStationStreamerBroadcasts { get; } = new
    (
        operationId: "getStationStreamerBroadcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamer/{id}/broadcasts",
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
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationStreamerBroadcast
    );

    /// <summary>
    /// List all broadcasts associated with the specified streamer.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamer/{id}/broadcasts</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationStreamerBroadcast>> GetStationStreamerBroadcastsPage { get; } = new
    (
        operationId: "getStationStreamerBroadcasts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamer/{id}/broadcasts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationStreamerBroadcast
    );

    /// <summary>
    /// Remove a single broadcast from a streamer.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/streamer/{id}/broadcast/{broadcast_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> GetStationStreamerDeleteBroadcast { get; } = new
    (
        operationId: "getStationStreamerDeleteBroadcast",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/streamer/{id}/broadcast/{broadcast_id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer),
            new(name: "broadcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Download a single broadcast from a streamer.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamer/{id}/broadcast/{broadcast_id}/download</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetStationStreamerDownloadBroadcast { get; } = new
    (
        operationId: "getStationStreamerDownloadBroadcast",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamer/{id}/broadcast/{broadcast_id}/download",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer),
            new(name: "broadcast_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Return calendar events for the station's streamer/DJ schedule.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamers/schedule</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleStreamerEvent>> GetStationStreamersSchedule { get; } = new
    (
        operationId: "getStationStreamersSchedule",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamers/schedule",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationScheduleStreamerEvent
    );

    /// <summary>
    /// Retrieve details for a single Streamer/DJ account.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamer/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationStreamer> GetStreamer { get; } = new
    (
        operationId: "getStreamer",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamer/{id}",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationStreamer
    );

    /// <summary>
    /// List all current Streamer/DJ accounts for the specified station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamers</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationStreamer>> GetStreamers { get; } = new
    (
        operationId: "getStreamers",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamers",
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
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationStreamer
    );

    /// <summary>
    /// List all current Streamer/DJ accounts for the specified station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/streamers</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationStreamer>> GetStreamersPage { get; } = new
    (
        operationId: "getStreamers",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/streamers",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationStreamer
    );

    /// <summary>
    /// Perform batch actions on the specified broadcasts.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/streamer/{id}/broadcasts/batch</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStreamerBroadcastBatchRequest, AzuraCastGenericBatchResult> PostStationStreamerBroadcastsBatch { get; } = new
    (
        operationId: "postStationStreamerBroadcastsBatch",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/streamer/{id}/broadcasts/batch",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStreamerBroadcastBatchRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastGenericBatchResult
    );

    /// <summary>
    /// Sets the default album art for a streamer.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/streamer/{id}/art</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostStreamerArt { get; } = new
    (
        operationId: "postStreamerArt",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/streamer/{id}/art",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
