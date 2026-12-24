// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_SongStat</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportSongStat
{
    /// <summary>
    /// The <c language="text">song</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastSong Song { get; init; }

    /// <summary>
    /// The <c language="text">stat_start</c> property of the AzuraCast API.
    /// </summary>
    public required long StatStart { get; init; }

    /// <summary>
    /// The <c language="text">stat_end</c> property of the AzuraCast API.
    /// </summary>
    public required long StatEnd { get; init; }

    /// <summary>
    /// The <c language="text">stat_delta</c> property of the AzuraCast API.
    /// </summary>
    public required long StatDelta { get; init; }
}
