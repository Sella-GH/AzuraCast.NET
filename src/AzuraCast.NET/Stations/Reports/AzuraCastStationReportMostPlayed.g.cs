// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_MostPlayed</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportMostPlayed
{
    /// <summary>
    /// The <c language="text">song</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastSong Song { get; init; }

    /// <summary>
    /// The <c language="text">num_plays</c> property of the AzuraCast API.
    /// </summary>
    public required long NumPlays { get; init; }
}
