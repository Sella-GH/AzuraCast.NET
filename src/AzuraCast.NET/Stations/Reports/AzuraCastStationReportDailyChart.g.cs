// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_DailyChart</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportDailyChart
{
    /// <summary>
    /// The <c language="text">metrics</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportLineSeries> Metrics { get; init; }

    /// <summary>
    /// The <c language="text">alt</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportAltSeries> Alt { get; init; }
}
