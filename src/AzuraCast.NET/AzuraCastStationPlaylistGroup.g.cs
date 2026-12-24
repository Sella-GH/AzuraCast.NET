// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Stations.Playlists;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationPlaylistGroup</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistGroup
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The playlist name.
    /// </summary>
    /// <example>My Playlist</example>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">weight</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1</example>
    public long Weight { get; init; }

    /// <summary>
    /// The <c language="text">consecutive_plays</c> property of the AzuraCast API.
    /// </summary>
    /// <example>0</example>
    public long ConsecutivePlays { get; init; }

    /// <summary>
    /// The <c language="text">play_full_cycle</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool PlayFullCycle { get; init; }

    /// <summary>
    /// Keep the member's queue on a recursive queue reset of a parent playlist group, also keeps the queues of its nested members.
    /// </summary>
    /// <remarks>
    /// If the same playlist is added to a group more than once, all of its entries share this setting.
    /// </remarks>
    /// <example>false</example>
    public bool PreserveQueueOnRecursiveReset { get; init; }

    /// <summary>
    /// The <c language="text">allowed_requests</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistGroupAllowedRequests AllowedRequests { get; init; }
}
