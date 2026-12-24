// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// An event of the station that fires a webhook.
/// </summary>
public enum AzuraCastWebhookTrigger
{
    /// <summary>
    /// When the currently playing song changes.
    /// </summary>
    [JsonStringEnumMemberName("song_changed")]
    SongChanged,

    /// <summary>
    /// When the song changes and a live streamer or DJ is connected.
    /// </summary>
    [JsonStringEnumMemberName("song_changed_live")]
    SongChangedLive,

    /// <summary>
    /// When the listener count increases.
    /// </summary>
    [JsonStringEnumMemberName("listener_gained")]
    ListenerGained,

    /// <summary>
    /// When the listener count decreases.
    /// </summary>
    [JsonStringEnumMemberName("listener_lost")]
    ListenerLost,

    /// <summary>
    /// When a live streamer or DJ connects to the stream.
    /// </summary>
    [JsonStringEnumMemberName("live_connect")]
    LiveConnect,

    /// <summary>
    /// When a live streamer or DJ disconnects from the stream.
    /// </summary>
    [JsonStringEnumMemberName("live_disconnect")]
    LiveDisconnect,

    /// <summary>
    /// When the station broadcast goes offline.
    /// </summary>
    [JsonStringEnumMemberName("station_offline")]
    StationOffline,

    /// <summary>
    /// When the station broadcast comes online.
    /// </summary>
    [JsonStringEnumMemberName("station_online")]
    StationOnline
}
