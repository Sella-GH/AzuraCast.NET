// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The request descriptions of the operations of the <c language="text">Stations/Reports</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class StationsReportsOperations
{
    /// <summary>
    /// Delete an individual station request.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">DELETE /station/{station_id}/reports/requests/{request_id}</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> DeleteStationRequest { get; } = new
    (
        operationId: "deleteStationRequest",
        method: HttpMethod.Delete,
        pathTemplate: "/station/{station_id}/reports/requests/{request_id}",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "request_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.Integer)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Status,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStatus
    );

    /// <summary>
    /// Return song playback history items for a given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/history</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastDetailedSongHistory>> GetStationHistory { get; } = new
    (
        operationId: "getStationHistory",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/history",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastDetailedSongHistory
    );

    /// <summary>
    /// Return song playback history items for a given station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/history</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastDetailedSongHistory>> GetStationHistoryPage { get; } = new
    (
        operationId: "getStationHistory",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/history",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastDetailedSongHistory
    );

    /// <summary>
    /// Return detailed information about current listeners.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/listeners</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastListener>> GetStationListeners { get; } = new
    (
        operationId: "getStationListeners",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/listeners",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "unique", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Boolean)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastListener
    );

    /// <summary>
    /// Get the "Best and Worst Performing Songs" report for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/overview/best-and-worst</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationReportBestAndWorst> GetStationReportBestAndWorst { get; } = new
    (
        operationId: "getStationReportBestAndWorst",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/overview/best-and-worst",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationReportBestAndWorst
    );

    /// <summary>
    /// Get the "Listeners by Browser" report for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/overview/by-browser</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationReportByBrowser> GetStationReportByBrowser { get; } = new
    (
        operationId: "getStationReportByBrowser",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/overview/by-browser",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationReportByBrowser
    );

    /// <summary>
    /// Get the "Listeners by Client" report for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/overview/by-client</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationReportByClient> GetStationReportByClient { get; } = new
    (
        operationId: "getStationReportByClient",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/overview/by-client",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationReportByClient
    );

    /// <summary>
    /// Get the "Listeners by Country" report for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/overview/by-country</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationReportByCountry> GetStationReportByCountry { get; } = new
    (
        operationId: "getStationReportByCountry",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/overview/by-country",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationReportByCountry
    );

    /// <summary>
    /// Get the "Listeners by Listening Time" report for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/overview/by-listening-time</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationReportByListeningTime> GetStationReportByListeningTime { get; } = new
    (
        operationId: "getStationReportByListeningTime",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/overview/by-listening-time",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationReportByListeningTime
    );

    /// <summary>
    /// Get the "Listeners by Stream" report for a station.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/overview/by-stream</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationReportByStream> GetStationReportByStream { get; } = new
    (
        operationId: "getStationReportByStream",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/overview/by-stream",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationReportByStream
    );

    /// <summary>
    /// Get chart data for the station reports.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/overview/charts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStationReportCharts> GetStationReportCharts { get; } = new
    (
        operationId: "getStationReportCharts",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/overview/charts",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "end", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime),
            new(name: "type", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastStationReportCharts
    );

    /// <summary>
    /// List station requests.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/requests</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastStationReportSongRequest>> GetStationRequestsReport { get; } = new
    (
        operationId: "getStationRequestsReport",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/requests",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "type", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastStationReportSongRequest
    );

    /// <summary>
    /// List station requests.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/requests</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastStationReportSongRequest>> GetStationRequestsReportPage { get; } = new
    (
        operationId: "getStationRequestsReport",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/requests",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "per_page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "page", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Integer),
            new(name: "type", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "searchPhrase", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sort", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String),
            new(name: "sortOrder", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.String)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastStationReportSongRequest
    );

    /// <summary>
    /// Generate a SoundExchange royalty report.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /station/{station_id}/reports/soundexchange</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, string> GetStationSoundExchangeReport { get; } = new
    (
        operationId: "getStationSoundExchangeReport",
        method: HttpMethod.Get,
        pathTemplate: "/station/{station_id}/reports/soundexchange",
        scope: AzuraCastOperationScope.Station,
        sendsApiKey: true,
        parameters:
        [
            new(name: "station_id", location: AzuraCastParameterLocation.Path, isRequired: true, type: AzuraCastParameterType.String),
            new(name: "start_date", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Date),
            new(name: "end_date", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Date),
            new(name: "fetch_isrc", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.Boolean)
        ],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Text,
        responseTypeInfo: null
    );

    /// <summary>
    /// Clear all unplayed station requests.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">POST /station/{station_id}/reports/requests/clear</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastStatus> PostStationRequestsClear { get; } = new
    (
        operationId: "postStationRequestsClear",
        method: HttpMethod.Post,
        pathTemplate: "/station/{station_id}/reports/requests/clear",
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
