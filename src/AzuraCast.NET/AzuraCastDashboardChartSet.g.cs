// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Dashboard_ChartSet</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastDashboardChartSet
{
    /// <summary>
    /// The <c language="text">metrics</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastDashboardChartSeries> Metrics { get; init; }

    /// <summary>
    /// The <c language="text">alt</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportAltSeries> Alt { get; init; }
}
