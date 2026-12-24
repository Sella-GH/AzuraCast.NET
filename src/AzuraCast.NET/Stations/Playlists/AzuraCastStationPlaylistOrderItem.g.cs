// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_Station_PlaylistOrderItem</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistOrderItem
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">weight</c> property of the AzuraCast API.
    /// </summary>
    public required long Weight { get; init; }

    /// <summary>
    /// The <c language="text">is_queued</c> property of the AzuraCast API.
    /// </summary>
    public required bool IsQueued { get; init; }

    /// <summary>
    /// The <c language="text">last_played</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset LastPlayed { get; init; }

    /// <summary>
    /// The <c language="text">media</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastStationMediaRecord Media { get; init; }
}
