// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Stations;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/Stations</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminStationsOperations
{
    /// <summary>
    /// Create a new station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/stations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationCreateRequest, AzuraCastStation> AdminAddStation { get; } = new
    (
        operationId: "adminAddStation",
        method: HttpMethod.Post,
        pathTemplate: "/admin/stations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStation
    );

    /// <summary>
    /// Delete a single station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/station/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> AdminDeleteStation { get; } = new
    (
        operationId: "adminDeleteStation",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/station/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update details of a single station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/station/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationUpdateRequest, AzuraCastStatus> AdminEditStation { get; } = new
    (
        operationId: "adminEditStation",
        method: HttpMethod.Put,
        pathTemplate: "/admin/station/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/station/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStation> AdminGetStation { get; } = new
    (
        operationId: "adminGetStation",
        method: HttpMethod.Get,
        pathTemplate: "/admin/station/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStation
    );

    /// <summary>
    /// List all current stations in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/stations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStation>> AdminGetStations { get; } = new
    (
        operationId: "adminGetStations",
        method: HttpMethod.Get,
        pathTemplate: "/admin/stations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStation
    );

    /// <summary>
    /// List all current stations in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/stations</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStation>> AdminGetStationsPage { get; } = new
    (
        operationId: "adminGetStations",
        method: HttpMethod.Get,
        pathTemplate: "/admin/stations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStation
    );

    /// <summary>
    /// List storage locations available for assignment to a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/stations/storage-locations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyDictionary<string, IReadOnlyList<AzuraCastFormOption>>> GetAdminStationStorageLocations { get; } = new
    (
        operationId: "getAdminStationStorageLocations",
        method: HttpMethod.Get,
        pathTemplate: "/admin/stations/storage-locations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyDictionaryStringIReadOnlyListAzuraCastFormOption
    );

    /// <summary>
    /// Clone a station, preserving certain settings.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/station/{id}/clone</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationCloneRequest, AzuraCastStatus> PostAdminStationsClone { get; } = new
    (
        operationId: "postAdminStationsClone",
        method: HttpMethod.Post,
        pathTemplate: "/admin/station/{id}/clone",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationCloneRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
