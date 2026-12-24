// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.MountPoints;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/MountPoints</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsMountPointsOperations
{
    /// <summary>
    /// Create a new mount point.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/mounts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationMountCreateRequest, AzuraCastStationMount> AddMount { get; } = new
    (
        operationId: "addMount",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/mounts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationMountCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationMount
    );

    /// <summary>
    /// Delete a single mount point.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/mount/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteMount { get; } = new
    (
        operationId: "deleteMount",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/mount/{id}",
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
    /// Removes the intro track for a mount point.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/mount/{id}/intro</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteMountIntro { get; } = new
    (
        operationId: "deleteMountIntro",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/mount/{id}/intro",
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
    /// Update details of a single mount point.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/mount/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationMountUpdateRequest, AzuraCastStatus> EditMount { get; } = new
    (
        operationId: "editMount",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/mount/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationMountUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single mount point.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/mount/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationMount> GetMount { get; } = new
    (
        operationId: "getMount",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/mount/{id}",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationMount
    );

    /// <summary>
    /// Get the intro track for a mount point.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/mount/{id}/intro</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> GetMountIntro { get; } = new
    (
        operationId: "getMountIntro",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/mount/{id}/intro",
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
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// List all current mount points.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/mounts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationMount>> GetStationMounts { get; } = new
    (
        operationId: "getStationMounts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/mounts",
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
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationMount
    );

    /// <summary>
    /// List all current mount points.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/mounts</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationMount>> GetStationMountsPage { get; } = new
    (
        operationId: "getStationMounts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/mounts",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationMount
    );

    /// <summary>
    /// Update the intro track for a mount point.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/mount/{id}/intro</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostMountIntro { get; } = new
    (
        operationId: "postMountIntro",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/mount/{id}/intro",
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
