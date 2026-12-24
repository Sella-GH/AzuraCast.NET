// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_ByListeningTime</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportByListeningTime
{
    /// <summary>
    /// The <c language="text">all</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportListeningTimeRow> All { get; init; }

    /// <summary>
    /// The <c language="text">chart</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationReportChart Chart { get; init; }
}
