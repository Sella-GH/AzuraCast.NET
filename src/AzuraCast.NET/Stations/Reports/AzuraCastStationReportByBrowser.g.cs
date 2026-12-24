// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_ByBrowser</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportByBrowser
{
    /// <summary>
    /// The <c language="text">all</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportBrowserRow> All { get; init; }

    /// <summary>
    /// The <c language="text">top_listeners</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportChart TopListeners { get; init; }

    /// <summary>
    /// The <c language="text">top_connected_time</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportChart TopConnectedTime { get; init; }
}
