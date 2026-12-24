// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.RemoteRelays;

/// <summary>
/// The type of server that a remote relay connects to.
/// </summary>
public enum AzuraCastRemoteAdapter
{
    /// <summary>
    /// A Shoutcast 1 server.
    /// </summary>
    [JsonStringEnumMemberName("shoutcast1")]
    Shoutcast1,

    /// <summary>
    /// A Shoutcast 2 server.
    /// </summary>
    [JsonStringEnumMemberName("shoutcast2")]
    Shoutcast2,

    /// <summary>
    /// An Icecast server.
    /// </summary>
    [JsonStringEnumMemberName("icecast")]
    Icecast,

    /// <summary>
    /// An AzuraRelay server.
    /// </summary>
    [JsonStringEnumMemberName("azurarelay")]
    AzuraRelay
}
