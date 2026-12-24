// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.SftpUsers;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/SftpUsers</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsSftpUsersOperations
{
    /// <summary>
    /// Create a new SFTP user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/sftp-users</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastSftpUserCreateRequest, AzuraCastSftpUser> AddSftpUser { get; } = new
    (
        operationId: "addSftpUser",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/sftp-users",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastSftpUserCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastSftpUser
    );

    /// <summary>
    /// Delete a single SFTP user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/sftp-user/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteSftpUser { get; } = new
    (
        operationId: "deleteSftpUser",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/sftp-user/{id}",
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
    /// Update details of a single SFTP user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/sftp-user/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastSftpUserUpdateRequest, AzuraCastStatus> EditSftpUser { get; } = new
    (
        operationId: "editSftpUser",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/sftp-user/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastSftpUserUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single SFTP user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/sftp-user/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastSftpUser> GetSftpUser { get; } = new
    (
        operationId: "getSftpUser",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/sftp-user/{id}",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastSftpUser
    );

    /// <summary>
    /// List all current SFTP users.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/sftp-users</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastSftpUser>> GetSftpUsers { get; } = new
    (
        operationId: "getSftpUsers",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/sftp-users",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastSftpUser
    );

    /// <summary>
    /// List all current SFTP users.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/sftp-users</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastSftpUser>> GetSftpUsersPage { get; } = new
    (
        operationId: "getSftpUsers",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/sftp-users",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastSftpUser
    );
}
