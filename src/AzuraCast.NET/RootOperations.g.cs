// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Net.Http;

using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The request descriptions of the operations of the <c language="text">root</c> area.
/// </summary>
/// <remarks>
/// Each is data for the HTTP core and builds no request.
/// </remarks>
internal static class RootOperations
{
    /// <summary>
    /// Get the measurements for the dashboard charts.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/dashboard/charts</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastDashboardCharts> GetDashboardCharts { get; } = new
    (
        operationId: "getDashboardCharts",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/dashboard/charts",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastDashboardCharts
    );

    /// <summary>
    /// List stations that can be managed by the current user account on the dashboard.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/dashboard/stations</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastNowPlayingWithLinks>> GetDashboardStations { get; } = new
    (
        operationId: "getDashboardStations",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/dashboard/stations",
        scope: AzuraCastOperationScope.Account,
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
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastNowPlayingWithLinks
    );

    /// <summary>
    /// List stations that can be managed by the current user account on the dashboard.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/dashboard/stations</c>.
    /// The answer is one page of the list.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastNowPlayingWithLinks>> GetDashboardStationsPage { get; } = new
    (
        operationId: "getDashboardStations",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/dashboard/stations",
        scope: AzuraCastOperationScope.Account,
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
        responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastNowPlayingWithLinks
    );

    /// <summary>
    /// Show all notifications your current account should see.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /frontend/dashboard/notifications</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, IReadOnlyList<AzuraCastNotification>> GetNotifications { get; } = new
    (
        operationId: "getNotifications",
        method: HttpMethod.Get,
        pathTemplate: "/frontend/dashboard/notifications",
        scope: AzuraCastOperationScope.Account,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Json,
        responseTypeInfo: AzuraCastJsonContext.Default.IReadOnlyListAzuraCastNotification
    );

    /// <summary>
    /// Returns the Prometheus measurements for this installation.
    /// </summary>
    /// <remarks>
    /// The request is <c language="text">GET /prometheus</c>.
    /// </remarks>
    public static AzuraCastTypedRequestDescription<AzuraCastNoContent, string> GetPrometheus { get; } = new
    (
        operationId: "getPrometheus",
        method: HttpMethod.Get,
        pathTemplate: "/prometheus",
        scope: AzuraCastOperationScope.Admin,
        sendsApiKey: true,
        parameters: [],
        bodyKind: AzuraCastBodyKind.None,
        formParts: [],
        bodyTypeInfo: null,
        responseKind: AzuraCastResponseKind.Text,
        responseTypeInfo: null
    );
}
