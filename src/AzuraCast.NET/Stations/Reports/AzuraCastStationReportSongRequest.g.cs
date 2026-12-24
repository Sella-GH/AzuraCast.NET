// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The <c language="text">Api_Station_Report_SongRequest</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportSongRequest
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">timestamp</c> property of the AzuraCast API.
    /// </summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The <c language="text">skip_delay</c> property of the AzuraCast API.
    /// </summary>
    public required bool SkipDelay { get; init; }

    /// <summary>
    /// The <c language="text">ip</c> property of the AzuraCast API.
    /// </summary>
    public required string Ip { get; init; }

    /// <summary>
    /// The <c language="text">played_at</c> property of the AzuraCast API.
    /// </summary>
    public DateTimeOffset? PlayedAt { get; init; }

    /// <summary>
    /// The <c language="text">track</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationMediaRecord Track { get; init; }
}
