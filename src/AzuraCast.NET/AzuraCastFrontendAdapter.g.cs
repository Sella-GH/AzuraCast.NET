// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The broadcasting software that delivers the stream of a station to its listeners.
/// </summary>
public enum AzuraCastFrontendAdapter
{
    /// <summary>
    /// Broadcasting with Icecast 2.4.
    /// </summary>
    [JsonStringEnumMemberName("icecast")]
    Icecast,

    /// <summary>
    /// Broadcasting with Shoutcast DNAS 2.
    /// </summary>
    [JsonStringEnumMemberName("shoutcast2")]
    Shoutcast,

    /// <summary>
    /// Broadcasting with the Rocket Streaming Audio Server (RSAS).
    /// </summary>
    [JsonStringEnumMemberName("rsas")]
    Rsas,

    /// <summary>
    /// No local broadcasting service, so the station broadcasts through an external server.
    /// </summary>
    [JsonStringEnumMemberName("remote")]
    Remote
}
