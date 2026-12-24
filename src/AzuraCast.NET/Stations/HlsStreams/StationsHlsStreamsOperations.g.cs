// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.HlsStreams;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/HlsStreams</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsHlsStreamsOperations
{
    /// <summary>
    /// Create a new HLS stream.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/hls_streams</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationHlsStreamCreateRequest, AzuraCastStationHlsStream> AddHlsStream { get; } = new
    (
        operationId: "addHlsStream",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/hls_streams",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationHlsStreamCreateRequest,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationHlsStream
    );

    /// <summary>
    /// Delete a single HLS stream.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/hls_stream/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteHlsStream { get; } = new
    (
        operationId: "deleteHlsStream",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/hls_stream/{id}",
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
    /// Update details of a single HLS stream.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">PUT /station/{station_id}/hls_stream/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastStationHlsStreamUpdateRequest, AzuraCastStatus> EditHlsStream { get; } = new
    (
        operationId: "editHlsStream",
        method: HttpMethod.Put,
        pathTemplate: "/station/{station_id}/hls_stream/{id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.Json,
        formParts: [],
        bodyTypeInfo: AzuraCastJsonContext.AzuraCastStationHlsStreamUpdateRequest,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Retrieve details for a single HLS stream.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/hls_stream/{id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationHlsStream> GetHlsStream { get; } = new
    (
        operationId: "getHlsStream",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/hls_stream/{id}",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationHlsStream
    );

    /// <summary>
    /// List all current HLS streams.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/hls_streams</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationHlsStream>> GetHlsStreams { get; } = new
    (
        operationId: "getHlsStreams",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/hls_streams",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters: [new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String)],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationHlsStream
    );

    /// <summary>
    /// List all current HLS streams.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/hls_streams</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationHlsStream>> GetHlsStreamsPage { get; } = new
    (
        operationId: "getHlsStreams",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/hls_streams",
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationHlsStream
    );
}
