// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.CustomFields;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Admin/CustomFields</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class AdminCustomFieldsOperations
{
    /// <summary>
    /// Create a new custom field.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /admin/custom_fields</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastCustomFieldCreateRequest, AzuraCastCustomField> AddCustomField { get; } = new
    (
        operationId: "addCustomField",
        method: HttpMethod.Post,
        pathTemplate: "/admin/custom_fields",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastCustomFieldCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastCustomField
    );

    /// <summary>
    /// Delete a single custom field.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /admin/custom_field/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteCustomField { get; } = new
    (
        operationId: "deleteCustomField",
        method: HttpMethod.Delete,
        pathTemplate: "/admin/custom_field/{id}",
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
    /// Update details of a single custom field.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /admin/custom_field/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastCustomFieldUpdateRequest, AzuraCastStatus> EditCustomField { get; } = new
    (
        operationId: "editCustomField",
        method: HttpMethod.Put,
        pathTemplate: "/admin/custom_field/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastCustomFieldUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single custom field.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/custom_field/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastCustomField> GetCustomField { get; } = new
    (
        operationId: "getCustomField",
        method: HttpMethod.Get,
        pathTemplate: "/admin/custom_field/{id}",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastCustomField
    );

    /// <summary>
    /// List all current custom fields in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/custom_fields</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastCustomField>> GetCustomFields { get; } = new
    (
        operationId: "getCustomFields",
        method: HttpMethod.Get,
        pathTemplate: "/admin/custom_fields",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastCustomField
    );

    /// <summary>
    /// List all current custom fields in the system.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /admin/custom_fields</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastCustomField>> GetCustomFieldsPage { get; } = new
    (
        operationId: "getCustomFields",
        method: HttpMethod.Get,
        pathTemplate: "/admin/custom_fields",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastCustomField
    );
}
