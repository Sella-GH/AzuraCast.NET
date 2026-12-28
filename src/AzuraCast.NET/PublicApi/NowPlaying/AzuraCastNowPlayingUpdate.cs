using System;
using System.Collections.Generic;

namespace AzuraCast.Api.PublicApi.NowPlaying;

/// <summary>
/// One update that the server pushed for a station: what it plays now and what caused the update.
/// </summary>
public sealed record class AzuraCastNowPlayingUpdate
{
    /// <summary>
    /// Gets the station as the caller named it when it started the watch.
    /// </summary>
    public required AzuraCastStationRef Station { get; init; }

    /// <summary>
    /// Gets what the station is playing.
    /// </summary>
    public required AzuraCastNowPlaying NowPlaying { get; init; }

    /// <summary>
    /// Gets the webhook triggers that caused the update, such as <c language="text">song_changed</c> or <c language="text">station_offline</c>, or an empty list for a routine update.
    /// </summary>
    public required IReadOnlyList<string> Triggers { get; init; }

    /// <summary>
    /// Gets the time of the server when it published the update, or the time of the client's clock when the publication names none.
    /// </summary>
    public required DateTimeOffset ServerTime { get; init; }
}
