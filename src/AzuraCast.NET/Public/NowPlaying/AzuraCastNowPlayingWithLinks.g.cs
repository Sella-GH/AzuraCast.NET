// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The combination Api_NowPlaying and HasLinks of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNowPlayingWithLinks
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

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);
}
