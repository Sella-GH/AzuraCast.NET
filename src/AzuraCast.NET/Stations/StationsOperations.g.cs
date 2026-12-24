// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsOperations
{
    /// <summary>
    /// Removes the custom asset of the specified type.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/custom_assets/{type}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStationCustomAsset { get; } = new
    (
        operationId: "deleteStationCustomAsset",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/custom_assets/{type}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "type", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the custom fallback track for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/fallback</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStationFallback { get; } = new
    (
        operationId: "deleteStationFallback",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/fallback",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Get the current usage and quota for a given station storage location.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/quota</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationQuota> GetQuota { get; } = new
    (
        operationId: "getQuota",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/quota",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationQuota
    );

    /// <summary>
    /// Get the current usage and quota for a given station storage location.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/quota/{type}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationQuota> GetQuotaOfType { get; } = new
    (
        operationId: "getQuotaOfType",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/quota/{type}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "type", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationQuota
    );

    /// <summary>
    /// Get the details of the custom asset of the specified type.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/custom_assets/{type}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastUploadedRecordStatus> GetStationCustomAsset { get; } = new
    (
        operationId: "getStationCustomAsset",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/custom_assets/{type}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "type", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastUploadedRecordStatus
    );

    /// <summary>
    /// Get the custom fallback track for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/fallback</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastUploadedRecordStatus> GetStationFallback { get; } = new
    (
        operationId: "getStationFallback",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/fallback",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastUploadedRecordStatus
    );

    /// <summary>
    /// View a specific log contents for the given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/log/{key}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastLogContents> GetStationLog { get; } = new
    (
        operationId: "getStationLog",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/log/{key}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "key", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "position", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastLogContents
    );

    /// <summary>
    /// Return a list of available logs for the given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/logs</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastLogType>> GetStationLogs { get; } = new
    (
        operationId: "getStationLogs",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/logs",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastLogType
    );

    /// <summary>
    /// Retrieve the profile of the given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/profile</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationProfile> GetStationProfile { get; } = new
    (
        operationId: "getStationProfile",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/profile",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationProfile
    );

    /// <summary>
    /// Get the editable profile for the current station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/profile/edit</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStation> GetStationProfileEdit { get; } = new
    (
        operationId: "getStationProfileEdit",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/profile/edit",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStation
    );

    /// <summary>
    /// Upload a new custom asset of the specified type.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/custom_assets/{type}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostStationCustomAsset { get; } = new
    (
        operationId: "postStationCustomAsset",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/custom_assets/{type}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "type", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update the custom fallback track for the station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/fallback</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostStationFallback { get; } = new
    (
        operationId: "postStationFallback",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/fallback",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Manually update the Now Playing metadata for the station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/nowplaying/update</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<IReadOnlyDictionary<string, string>, AzuraCastStatus> PostStationNowPlayingUpdate { get; } = new
    (
        operationId: "postStationNowPlayingUpdate",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/nowplaying/update",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.Default.IReadOnlyDictionaryStringString,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Save the station profile for the current station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/profile/edit</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationUpdateRequest, AzuraCastStatus> PutStationProfileEdit { get; } = new
    (
        operationId: "putStationProfileEdit",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/profile/edit",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
