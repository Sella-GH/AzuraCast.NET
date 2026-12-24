// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_StationScheduleGroupMember</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationScheduleGroupMember
{
    /// <summary>
    /// The unique identifier of the member playlist.
    /// </summary>
    /// <example>1</example>
    public required long Id { get; init; }

    /// <summary>
    /// The name of the member playlist.
    /// </summary>
    /// <example>Example Playlist</example>
    public required string Name { get; init; }

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastPlaylistSource Source { get; init; }

    /// <summary>
    /// The <c language="text">order</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastPlaylistOrder Order { get; init; }

    /// <summary>
    /// The weighting of this member within the group.
    /// </summary>
    /// <example>3</example>
    public required long Weight { get; init; }

    /// <summary>
    /// The number of songs or member playlists in this member, if applicable.
    /// </summary>
    /// <example>25</example>
    public long? Count { get; init; }

    /// <summary>
    /// The number of consecutive plays configured for this member.
    /// </summary>
    /// <example>1</example>
    public required long ConsecutivePlays { get; init; }

    /// <summary>
    /// Whether the member plays through its full cycle before advancing.
    /// </summary>
    /// <example>false</example>
    public required bool PlayFullCycle { get; init; }

    /// <summary>
    /// Whether the member playlist is enabled.
    /// </summary>
    /// <example>true</example>
    public required bool IsEnabled { get; init; }
}
