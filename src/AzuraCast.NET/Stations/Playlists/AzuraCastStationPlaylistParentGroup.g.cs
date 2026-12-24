// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_StationPlaylistParentGroup</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistParentGroup
{
    /// <summary>
    /// The unique identifier of the parent group.
    /// </summary>
    /// <example>1</example>
    public required long Id { get; init; }

    /// <summary>
    /// The name of the parent group.
    /// </summary>
    /// <example>My Group</example>
    public required string Name { get; init; }

    /// <summary>
    /// Whether this group or any group it is nested in has "Avoid Duplicate Artists/Titles" enabled.
    /// </summary>
    /// <example>true</example>
    public required bool AvoidsDuplicates { get; init; }
}
