// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The <c language="text">Api_StationStreamer</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationStreamerReference
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">streamer_username</c> property of the AzuraCast API.
    /// </summary>
    public required string StreamerUsername { get; init; }

    /// <summary>
    /// The <c language="text">display_name</c> property of the AzuraCast API.
    /// </summary>
    public required string DisplayName { get; init; }
}
