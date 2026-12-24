// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_BestAndWorstSongs</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportBestAndWorstSongs
{
    /// <summary>
    /// The <c language="text">best</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportSongStat> Best { get; init; }

    /// <summary>
    /// The <c language="text">worst</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationReportSongStat> Worst { get; init; }
}
