// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/Roles</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminRolesOperations
{
    /// <summary>
    /// Create a new role.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/roles</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAdminRoleCreateRequest, AzuraCastAdminRole> AddRole { get; } = new
    (
        operationId: "addRole",
        method: HttpMethod.Post,
        pathTemplate: "/admin/roles",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAdminRoleCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminRole
    );

    /// <summary>
    /// Delete a single role.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/role/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteRole { get; } = new
    (
        operationId: "deleteRole",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/role/{id}",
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
    /// Update details of a single role.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/role/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAdminRoleUpdateRequest, AzuraCastStatus> EditRole { get; } = new
    (
        operationId: "editRole",
        method: HttpMethod.Put,
        pathTemplate: "/admin/role/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAdminRoleUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Return a list of all available permissions.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/permissions</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminPermissions> GetPermissions { get; } = new
    (
        operationId: "getPermissions",
        method: HttpMethod.Get,
        pathTemplate: "/admin/permissions",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminPermissions
    );

    /// <summary>
    /// Retrieve details for a single current role.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/role/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminRole> GetRole { get; } = new
    (
        operationId: "getRole",
        method: HttpMethod.Get,
        pathTemplate: "/admin/role/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminRole
    );

    /// <summary>
    /// List all current roles in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/roles</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminRole>> GetRoles { get; } = new
    (
        operationId: "getRoles",
        method: HttpMethod.Get,
        pathTemplate: "/admin/roles",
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
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminRole
    );

    /// <summary>
    /// List all current roles in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/roles</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastAdminRole>> GetRolesPage { get; } = new
    (
        operationId: "getRoles",
        method: HttpMethod.Get,
        pathTemplate: "/admin/roles",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastAdminRole
    );
}
