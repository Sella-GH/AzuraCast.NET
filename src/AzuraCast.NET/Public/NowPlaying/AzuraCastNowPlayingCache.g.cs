// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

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
