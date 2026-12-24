// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_SeriesChart</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportSeriesChart
{
    /// <summary>
    /// The <c language="text">labels</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<string> Labels { get; init; }

    /// <summary>
    /// The <c language="text">metrics</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportValueSeries> Metrics { get; init; }

    /// <summary>
    /// The <c language="text">alt</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportAltSeries> Alt { get; init; }
}
