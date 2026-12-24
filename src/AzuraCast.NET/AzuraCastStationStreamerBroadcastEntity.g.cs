// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api;

/// <summary>
/// Each individual broadcast associated with a streamer.
/// </summary>
public sealed record class AzuraCastStationStreamerBroadcastEntity
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }
}
