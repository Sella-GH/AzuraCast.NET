// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/Users</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminUsersOperations
{
    /// <summary>
    /// Create a new login token.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/login_tokens</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastLoginTokenCreateRequest, AzuraCastAdminNewLoginTokenResponse> AddLoginToken { get; } = new
    (
        operationId: "addLoginToken",
        method: HttpMethod.Post,
        pathTemplate: "/admin/login_tokens",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastLoginTokenCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminNewLoginTokenResponse
    );

    /// <summary>
    /// Create a new user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/users</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastUserCreateRequest, AzuraCastAdminUserWithDetails> AddUser { get; } = new
    (
        operationId: "addUser",
        method: HttpMethod.Post,
        pathTemplate: "/admin/users",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastUserCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminUserWithDetails
    );

    /// <summary>
    /// Delete a single login token.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/login_token/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteLoginToken { get; } = new
    (
        operationId: "deleteLoginToken",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/login_token/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Delete a single user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/user/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteUser { get; } = new
    (
        operationId: "deleteUser",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/user/{id}",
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
    /// Update details of a single user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/user/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastUserUpdateRequest, AzuraCastStatus> EditUser { get; } = new
    (
        operationId: "editUser",
        method: HttpMethod.Put,
        pathTemplate: "/admin/user/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastUserUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single login token.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/login_token/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastUserLoginTokenWithLinks> GetLoginToken { get; } = new
    (
        operationId: "getLoginToken",
        method: HttpMethod.Get,
        pathTemplate: "/admin/login_token/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastUserLoginTokenWithLinks
    );

    /// <summary>
    /// List all current unexpired login tokens in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/login_tokens</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastUserLoginTokenWithLinks>> GetLoginTokens { get; } = new
    (
        operationId: "getLoginTokens",
        method: HttpMethod.Get,
        pathTemplate: "/admin/login_tokens",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastUserLoginTokenWithLinks
    );

    /// <summary>
    /// List all current unexpired login tokens in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/login_tokens</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastUserLoginTokenWithLinks>> GetLoginTokensPage { get; } = new
    (
        operationId: "getLoginTokens",
        method: HttpMethod.Get,
        pathTemplate: "/admin/login_tokens",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastUserLoginTokenWithLinks
    );

    /// <summary>
    /// Retrieve details for a single current user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/user/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminUserWithDetails> GetUser { get; } = new
    (
        operationId: "getUser",
        method: HttpMethod.Get,
        pathTemplate: "/admin/user/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminUserWithDetails
    );

    /// <summary>
    /// List all current users in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/users</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminUserWithDetails>> GetUsers { get; } = new
    (
        operationId: "getUsers",
        method: HttpMethod.Get,
        pathTemplate: "/admin/users",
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
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminUserWithDetails
    );

    /// <summary>
    /// List all current users in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/users</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastAdminUserWithDetails>> GetUsersPage { get; } = new
    (
        operationId: "getUsers",
        method: HttpMethod.Get,
        pathTemplate: "/admin/users",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastAdminUserWithDetails
    );
}
