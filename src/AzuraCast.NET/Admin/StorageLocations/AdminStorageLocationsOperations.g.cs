// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.StorageLocations;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/StorageLocations</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminStorageLocationsOperations
{
    /// <summary>
    /// Create a new storage location.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/storage_locations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStorageLocationCreateRequest, AzuraCastStorageLocation> AddStorageLocation { get; } = new
    (
        operationId: "addStorageLocation",
        method: HttpMethod.Post,
        pathTemplate: "/admin/storage_locations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStorageLocationCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStorageLocation
    );

    /// <summary>
    /// Delete a single storage location.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/storage_location/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStorageLocation { get; } = new
    (
        operationId: "deleteStorageLocation",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/storage_location/{id}",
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
    /// Update details of a single storage location.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/storage_location/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStorageLocationUpdateRequest, AzuraCastStatus> EditStorageLocation { get; } = new
    (
        operationId: "editStorageLocation",
        method: HttpMethod.Put,
        pathTemplate: "/admin/storage_location/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStorageLocationUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single storage location.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/storage_location/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStorageLocation> GetStorageLocation { get; } = new
    (
        operationId: "getStorageLocation",
        method: HttpMethod.Get,
        pathTemplate: "/admin/storage_location/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStorageLocation
    );

    /// <summary>
    /// List all current storage locations in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/storage_locations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStorageLocation>> GetStorageLocations { get; } = new
    (
        operationId: "getStorageLocations",
        method: HttpMethod.Get,
        pathTemplate: "/admin/storage_locations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "type", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStorageLocation
    );

    /// <summary>
    /// List all current storage locations in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/storage_locations</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStorageLocation>> GetStorageLocationsPage { get; } = new
    (
        operationId: "getStorageLocations",
        method: HttpMethod.Get,
        pathTemplate: "/admin/storage_locations",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "type", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStorageLocation
    );
}
