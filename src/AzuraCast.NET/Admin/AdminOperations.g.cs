// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminOperations
{
    /// <summary>
    /// View the logs of a manually run ACME certificate renewal.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/acme-log/{path}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastLogContents> AdminAcmeViewLog { get; } = new
    (
        operationId: "adminAcmeViewLog",
        method: HttpMethod.Get,
        pathTemplate: "/admin/acme-log/{path}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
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
    /// Create a new API key for a specified user.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/api-keys</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAdminApiKeyCreateRequest, AzuraCastAccountNewApiKey> AdminCreateApiKey { get; } = new
    (
        operationId: "adminCreateApiKey",
        method: HttpMethod.Post,
        pathTemplate: "/admin/api-keys",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAdminApiKeyCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAccountNewApiKey
    );

    /// <summary>
    /// Delete a single API key.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/api-key/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> AdminDeleteApiKey { get; } = new
    (
        operationId: "adminDeleteApiKey",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/api-key/{id}",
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
    /// Return a list of all currently active AzuraRelay instances.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/relays/list</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastRelay>> AdminGetRelays { get; } = new
    (
        operationId: "adminGetRelays",
        method: HttpMethod.Get,
        pathTemplate: "/admin/relays/list",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastRelay
    );

    /// <summary>
    /// Return a list of all currently active AzuraRelay instances.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/relays/list</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastRelay>> AdminGetRelaysPage { get; } = new
    (
        operationId: "adminGetRelays",
        method: HttpMethod.Get,
        pathTemplate: "/admin/relays/list",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastRelay
    );

    /// <summary>
    /// List all current API keys across the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/api-keys</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastApiKey>> AdminListApiKeys { get; } = new
    (
        operationId: "adminListApiKeys",
        method: HttpMethod.Get,
        pathTemplate: "/admin/api-keys",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastApiKey
    );

    /// <summary>
    /// List all current API keys across the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/api-keys</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastApiKey>> AdminListApiKeysPage { get; } = new
    (
        operationId: "adminListApiKeys",
        method: HttpMethod.Get,
        pathTemplate: "/admin/api-keys",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastApiKey
    );

    /// <summary>
    /// List all available log types for viewing.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/logs</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminLogList> AdminListLogs { get; } = new
    (
        operationId: "adminListLogs",
        method: HttpMethod.Get,
        pathTemplate: "/admin/logs",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminLogList
    );

    /// <summary>
    /// Send a test e-mail to confirm mail delivery settings.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/send-test-message</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAdminTestMessageCreateRequest, AzuraCastStatus> AdminSendTestEmail { get; } = new
    (
        operationId: "adminSendTestEmail",
        method: HttpMethod.Post,
        pathTemplate: "/admin/send-test-message",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAdminTestMessageCreateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// View a specific log contents.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/log/{key}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastLogContents> AdminViewLog { get; } = new
    (
        operationId: "adminViewLog",
        method: HttpMethod.Get,
        pathTemplate: "/admin/log/{key}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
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
    /// Removes the custom asset of the specified type.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/custom_assets/{type}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteAdminCustomAsset { get; } = new
    (
        operationId: "deleteAdminCustomAsset",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/custom_assets/{type}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "type", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the Rocket Streaming Audio Server (RSAS) installation.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/rsas</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteRsas { get; } = new
    (
        operationId: "deleteRsas",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/rsas",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the Rocket Streaming Audio Server (RSAS) license.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/rsas/license</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteRsasLicense { get; } = new
    (
        operationId: "deleteRsasLicense",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/rsas/license",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the installed Shoutcast binary.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/shoutcast</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteShoutcast { get; } = new
    (
        operationId: "deleteShoutcast",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/shoutcast",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Removes the installed Stereo Tool binary.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/stereo_tool</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStereoTool { get; } = new
    (
        operationId: "deleteStereoTool",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/stereo_tool",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Get the details of the custom asset of the specified type.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/custom_assets/{type}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastUploadedRecordStatus> GetAdminCustomAsset { get; } = new
    (
        operationId: "getAdminCustomAsset",
        method: HttpMethod.Get,
        pathTemplate: "/admin/custom_assets/{type}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "type", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastUploadedRecordStatus
    );

    /// <summary>
    /// List all Audit Log actions that have taken place on the installation.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/auditlog</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAuditLog>> GetAuditlog { get; } = new
    (
        operationId: "getAuditlog",
        method: HttpMethod.Get,
        pathTemplate: "/admin/auditlog",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAuditLog
    );

    /// <summary>
    /// List all Audit Log actions that have taken place on the installation.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/auditlog</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastAuditLog>> GetAuditlogPage { get; } = new
    (
        operationId: "getAuditlog",
        method: HttpMethod.Get,
        pathTemplate: "/admin/auditlog",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters:
        [
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastAuditLog
    );

    /// <summary>
    /// Get the current MaxMindDB GeoLite Database status.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/geolite</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminGeoLiteStatus> GetGeoLite { get; } = new
    (
        operationId: "getGeoLite",
        method: HttpMethod.Get,
        pathTemplate: "/admin/geolite",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminGeoLiteStatus
    );

    /// <summary>
    /// Get the current Rocket Streaming Audio Server (RSAS) status.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/rsas</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminRsasStatus> GetRsas { get; } = new
    (
        operationId: "getRsas",
        method: HttpMethod.Get,
        pathTemplate: "/admin/rsas",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminRsasStatus
    );

    /// <summary>
    /// Return a list of all CPU usage stats.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/server/stats</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminServerStats> GetServerStats { get; } = new
    (
        operationId: "getServerStats",
        method: HttpMethod.Get,
        pathTemplate: "/admin/server/stats",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminServerStats
    );

    /// <summary>
    /// List the status of essential system services.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/services</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminServiceData>> GetServiceDetails { get; } = new
    (
        operationId: "getServiceDetails",
        method: HttpMethod.Get,
        pathTemplate: "/admin/services",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminServiceData
    );

    /// <summary>
    /// Get details about the Shoutcast installation.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/shoutcast</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminShoutcastStatus> GetShoutcast { get; } = new
    (
        operationId: "getShoutcast",
        method: HttpMethod.Get,
        pathTemplate: "/admin/shoutcast",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminShoutcastStatus
    );

    /// <summary>
    /// Get information about the Stereo Tool installation.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/stereo_tool</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminStereoToolStatus> GetStereoTool { get; } = new
    (
        operationId: "getStereoTool",
        method: HttpMethod.Get,
        pathTemplate: "/admin/stereo_tool",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminStereoToolStatus
    );

    /// <summary>
    /// Show information about this installation and its update status.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/updates</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastAdminUpdateDetails> GetUpdateStatus { get; } = new
    (
        operationId: "getUpdateStatus",
        method: HttpMethod.Get,
        pathTemplate: "/admin/updates",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminUpdateDetails
    );

    /// <summary>
    /// The <c language="text">internalGetRelayDetails</c> operation of the AzuraCast API.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /internal/relays</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminRelay>> InternalGetRelayDetails { get; } = new
    (
        operationId: "internalGetRelayDetails",
        method: HttpMethod.Get,
        pathTemplate: "/internal/relays",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminRelay
    );

    /// <summary>
    /// Upload a new custom asset of the specified type.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/custom_assets/{type}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostAdminCustomAsset { get; } = new
    (
        operationId: "postAdminCustomAsset",
        method: HttpMethod.Post,
        pathTemplate: "/admin/custom_assets/{type}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "type", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Set the GeoLite MaxMindDB Database license key.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/geolite</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastGeoLiteUpdateRequest, AzuraCastAdminGeoLiteStatus> PostGeoLite { get; } = new
    (
        operationId: "postGeoLite",
        method: HttpMethod.Post,
        pathTemplate: "/admin/geolite",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastGeoLiteUpdateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastAdminGeoLiteStatus
    );

    /// <summary>
    /// Upload a new Rocket Streaming Audio Server (RSAS) binary.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/rsas</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostRsas { get; } = new
    (
        operationId: "postRsas",
        method: HttpMethod.Post,
        pathTemplate: "/admin/rsas",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Upload a new Rocket Streaming Audio Server (RSAS) license key.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/rsas/license</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostRsasLicense { get; } = new
    (
        operationId: "postRsasLicense",
        method: HttpMethod.Post,
        pathTemplate: "/admin/rsas/license",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Upload a new Shoutcast binary.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/shoutcast</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostShoutcast { get; } = new
    (
        operationId: "postShoutcast",
        method: HttpMethod.Post,
        pathTemplate: "/admin/shoutcast",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Upload a new Stereo Tool binary.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/stereo_tool</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostStereoTool { get; } = new
    (
        operationId: "postStereoTool",
        method: HttpMethod.Post,
        pathTemplate: "/admin/stereo_tool",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Generate or renew ACME certificate.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/acme</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastTaskWithLog> PutAdminGenerateAcmeCert { get; } = new
    (
        operationId: "putAdminGenerateAcmeCert",
        method: HttpMethod.Put,
        pathTemplate: "/admin/acme",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastTaskWithLog
    );

    /// <summary>
    /// Attempts to trigger a web-based update.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/updates</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> PutWebUpdate { get; } = new
    (
        operationId: "putWebUpdate",
        method: HttpMethod.Put,
        pathTemplate: "/admin/updates",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Restart the specified service.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/services/restart/{service}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> RestartService { get; } = new
    (
        operationId: "restartService",
        method: HttpMethod.Post,
        pathTemplate: "/admin/services/restart/{service}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "service", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
