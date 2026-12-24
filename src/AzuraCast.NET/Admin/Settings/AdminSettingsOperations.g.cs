// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Settings;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/Settings</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminSettingsOperations
{
    /// <summary>
    /// Update settings to modify any settings provided.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/settings</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastSettingsUpdateRequest, AzuraCastStatus> EditSettings { get; } = new
    (
        operationId: "editSettings",
        method: HttpMethod.Put,
        pathTemplate: "/admin/settings",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastSettingsUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// List the current values of all editable system settings.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/settings</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastSettings> GetSettings { get; } = new
    (
        operationId: "getSettings",
        method: HttpMethod.Get,
        pathTemplate: "/admin/settings",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastSettings
    );
}
