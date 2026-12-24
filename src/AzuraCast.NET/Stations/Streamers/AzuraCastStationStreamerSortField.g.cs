// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The field by which the streamers of a station are sorted.
/// </summary>
public enum AzuraCastStationStreamerSortField
{
    /// <summary>
    /// The display name of the streamer.
    /// </summary>
    [JsonStringEnumMemberName("display_name")]
    DisplayName,

    /// <summary>
    /// The user name of the streamer.
    /// </summary>
    [JsonStringEnumMemberName("streamer_username")]
    StreamerUsername
}
