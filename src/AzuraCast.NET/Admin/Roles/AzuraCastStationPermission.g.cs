// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// A permission that a role grants for one station.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is an enum, not a .NET Permission (2026-12-13).")]
public enum AzuraCastStationPermission
{
    /// <summary>
    /// Permission to do everything on the station.
    /// </summary>
    [JsonStringEnumMemberName("administer all")]
    All,

    /// <summary>
    /// Permission to open the management page of the station.
    /// </summary>
    [JsonStringEnumMemberName("view station management")]
    View,

    /// <summary>
    /// Permission to view the reports of the station.
    /// </summary>
    [JsonStringEnumMemberName("view station reports")]
    Reports,

    /// <summary>
    /// Permission to view the logs of the station.
    /// </summary>
    [JsonStringEnumMemberName("view station logs")]
    Logs,

    /// <summary>
    /// Permission to change the profile of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station profile")]
    Profile,

    /// <summary>
    /// Permission to manage the broadcasting of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station broadcasting")]
    Broadcasting,

    /// <summary>
    /// Permission to manage the streamers of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station streamers")]
    Streamers,

    /// <summary>
    /// Permission to manage the mount points of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station mounts")]
    MountPoints,

    /// <summary>
    /// Permission to manage the remote relays of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station remotes")]
    RemoteRelays,

    /// <summary>
    /// Permission to manage the media of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station media")]
    Media,

    /// <summary>
    /// Permission to delete media of the station.
    /// </summary>
    [JsonStringEnumMemberName("delete station media")]
    DeleteMedia,

    /// <summary>
    /// Permission to manage the SFTP users of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station sftp users")]
    Sftp,

    /// <summary>
    /// Permission for the automation of the station, which AzuraCast still lists but checks nowhere.
    /// </summary>
    [JsonStringEnumMemberName("manage station automation")]
    Automation,

    /// <summary>
    /// Permission to manage the webhooks of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station web hooks")]
    WebHooks,

    /// <summary>
    /// Permission to manage the podcasts of the station.
    /// </summary>
    [JsonStringEnumMemberName("manage station podcasts")]
    Podcasts
}
