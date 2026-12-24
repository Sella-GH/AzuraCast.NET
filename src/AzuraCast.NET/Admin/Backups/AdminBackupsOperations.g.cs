// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Backups;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/Backups</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminBackupsOperations
{
    /// <summary>
    /// View a specific backup log contents.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/backups/log/{path}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastLogContents> AdminBackupsViewLog { get; } = new
    (
        operationId: "adminBackupsViewLog",
        method: HttpMethod.Get,
        pathTemplate: "/admin/backups/log/{path}",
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
    /// Delete a given backup.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/backups/delete/{path}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteBackup { get; } = new
    (
        operationId: "deleteBackup",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/backups/delete/{path}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "path", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Download a given backup.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/backups/download/{path}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> DownloadBackup { get; } = new
    (
        operationId: "downloadBackup",
        method: HttpMethod.Get,
        pathTemplate: "/admin/backups/download/{path}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "path", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Return a list of all current backups.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/backups</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminBackup>> GetBackups { get; } = new
    (
        operationId: "getBackups",
        method: HttpMethod.Get,
        pathTemplate: "/admin/backups",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastAdminBackup
    );

    /// <summary>
    /// Return a list of all current backups.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/backups</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastAdminBackup>> GetBackupsPage { get; } = new
    (
        operationId: "getBackups",
        method: HttpMethod.Get,
        pathTemplate: "/admin/backups",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastAdminBackup
    );

    /// <summary>
    /// Initialize a manual backup.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/backups/run</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastAdminBackupRunCreateRequest, AzuraCastTaskWithLog> PostAdminDoBackup { get; } = new
    (
        operationId: "postAdminDoBackup",
        method: HttpMethod.Post,
        pathTemplate: "/admin/backups/run",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastAdminBackupRunCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastTaskWithLog
    );
}
