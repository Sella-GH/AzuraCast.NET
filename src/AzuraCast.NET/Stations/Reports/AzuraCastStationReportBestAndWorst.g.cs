// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_BestAndWorst</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportBestAndWorst
{
    /// <summary>
    /// The <c language="text">bestAndWorst</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("bestAndWorst")]
    public required AzuraCastStationReportBestAndWorstSongs BestAndWorst { get; init; }

    /// <summary>
    /// The <c language="text">mostPlayed</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("mostPlayed")]
    public required IReadOnlyList<AzuraCastStationReportMostPlayed> MostPlayed { get; init; }
}
