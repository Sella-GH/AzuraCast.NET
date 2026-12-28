// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.PublicApi.NowPlaying;

/// <summary>
/// Debugging information about where the now playing data comes from.
/// </summary>
public enum AzuraCastNowPlayingCache
{
    /// <summary>
    /// Data from the now-playing cache, a value that the document lists but the server does not send.
    /// </summary>
    [JsonStringEnumMemberName("hit")]
    Hit,

    /// <summary>
    /// Data from the database, a value that the document lists but the server does not send.
    /// </summary>
    [JsonStringEnumMemberName("database")]
    Database,

    /// <summary>
    /// Data built from the station, a value that the document lists but the server does not send.
    /// </summary>
    [JsonStringEnumMemberName("station")]
    Station,

    /// <summary>
    /// Data that a webhook sends, which the server marks before it dispatches the webhooks.
    /// </summary>
    [JsonStringEnumMemberName("event")]
    Event
}
