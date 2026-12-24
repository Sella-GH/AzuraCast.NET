// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations;

/// <summary>
/// The field by which the mount points or the remote relays of a station are sorted.
/// </summary>
public enum AzuraCastStationMountSortField
{
    /// <summary>
    /// The display name as it is stored, which is empty for a mount point or a relay that shows a generated name.
    /// </summary>
    [JsonStringEnumMemberName("display_name")]
    DisplayName,

    /// <summary>
    /// Whether the AutoDJ streams to the mount point or the relay.
    /// </summary>
    [JsonStringEnumMemberName("enable_autodj")]
    EnableAutodj
}
