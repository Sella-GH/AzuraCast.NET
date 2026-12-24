// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_StationMediaPlaylist</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMediaPlaylist
{
    /// <summary>
    /// The playlist identifier.
    /// </summary>
    /// <example>1</example>
    public long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">short_name</c> property of the AzuraCast API.
    /// </summary>
    public string ShortName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">folder</c> property of the AzuraCast API.
    /// </summary>
    public string? Folder { get; init; }

    /// <summary>
    /// The <c language="text">count</c> property of the AzuraCast API.
    /// </summary>
    public long Count { get; init; }
}
