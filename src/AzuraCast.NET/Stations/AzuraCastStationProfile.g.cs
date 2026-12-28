// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.PublicApi.NowPlaying;

namespace AzuraCast.Api.Stations;

/// <summary>
/// The <c language="text">Api_StationProfile</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationProfile
{
    /// <summary>
    /// The <c language="text">station</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastNowPlayingStation Station { get; init; }

    /// <summary>
    /// The <c language="text">services</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationServiceStatus Services { get; init; }

    /// <summary>
    /// The <c language="text">schedule</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastStationScheduleEntry> Schedule { get; init; }
}
