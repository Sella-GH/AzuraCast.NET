// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Broadcasting;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/Broadcasting</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsBroadcastingOperations
{
    /// <summary>
    /// Removes the Stereo Tool configuration file for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/stereo_tool_config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStereoToolConfiguration { get; } = new
    (
        operationId: "deleteStereoToolConfiguration",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/stereo_tool_config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Perform service control actions on the radio backend (Liquidsoap).
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/backend/{action}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DoBackendServiceAction { get; } = new
    (
        operationId: "doBackendServiceAction",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/backend/{action}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "action", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Perform service control actions on the radio frontend (Icecast, Shoutcast, etc.).
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/frontend/{action}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DoFrontendServiceAction { get; } = new
    (
        operationId: "doFrontendServiceAction",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/frontend/{action}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "action", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Generate an archive of all Liquidsoap configuration on your station, including custom config.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/liquidsoap-config/export</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> ExportStationLiquidsoapConfig { get; } = new
    (
        operationId: "exportStationLiquidsoapConfig",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/liquidsoap-config/export",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Binary,
        responseTypeInfo: null
    );

    /// <summary>
    /// Retrieve the current status of all services associated with the radio broadcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/status</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationServiceStatus> GetServiceStatus { get; } = new
    (
        operationId: "getServiceStatus",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/status",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationServiceStatus
    );

    /// <summary>
    /// Get the generated and editable sections of the station Liquidsoap configuration.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/liquidsoap-config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationLiquidsoapConfig> GetStationLiquidsoapConfig { get; } = new
    (
        operationId: "getStationLiquidsoapConfig",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/liquidsoap-config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationLiquidsoapConfig
    );

    /// <summary>
    /// Get the Stereo Tool configuration file for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/stereo_tool_config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastUploadedRecordStatus> GetStereoToolConfiguration { get; } = new
    (
        operationId: "getStereoToolConfiguration",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/stereo_tool_config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastUploadedRecordStatus
    );

    /// <summary>
    /// Import a previously exported Liquidsoap configuration archive and replace custom config sections.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/liquidsoap-config/import</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> ImportStationLiquidsoapConfig { get; } = new
    (
        operationId: "importStationLiquidsoapConfig",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/liquidsoap-config/import",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Update the Stereo Tool configuration file for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/stereo_tool_config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastMultipartContent, AzuraCastStatus> PostStereoToolConfiguration { get; } = new
    (
        operationId: "postStereoToolConfiguration",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/stereo_tool_config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Multipart,
        formParts: [new(name: "file", isFile: true, isRequired: false)],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Save the editable sections of the station Liquidsoap configuration.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/liquidsoap-config</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationLiquidsoapConfigUpdateRequest, AzuraCastStatus> PutStationLiquidsoapConfig { get; } = new
    (
        operationId: "putStationLiquidsoapConfig",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/liquidsoap-config",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationLiquidsoapConfigUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Restart all services associated with the radio broadcast.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/restart</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> RestartServices { get; } = new
    (
        operationId: "restartServices",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/restart",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );
}
