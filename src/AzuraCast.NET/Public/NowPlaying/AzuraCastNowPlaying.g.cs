// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_NowPlaying</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNowPlaying
{
    /// <summary>
    /// The <c language="text">station</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastNowPlayingStation Station { get; init; }

    /// <summary>
    /// The <c language="text">listeners</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastNowPlayingListeners Listeners { get; init; }

    /// <summary>
    /// The <c language="text">live</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastNowPlayingLive Live { get; init; }

    /// <summary>
    /// The <c language="text">now_playing</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastNowPlayingCurrentSong? NowPlaying { get; init; }

    /// <summary>
    /// The <c language="text">playing_next</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastNowPlayingStationQueue? PlayingNext { get; init; }

    /// <summary>
    /// The <c language="text">song_history</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastNowPlayingSongHistory> SongHistory { get; init; }

    /// <summary>
    /// Whether the stream is currently online.
    /// </summary>
    /// <example>true</example>
    public required bool IsOnline { get; init; }

    /// <summary>
    /// Debugging information about where the now playing data comes from.
    /// </summary>
    public AzuraCastNowPlayingCache? Cache { get; init; }
}
