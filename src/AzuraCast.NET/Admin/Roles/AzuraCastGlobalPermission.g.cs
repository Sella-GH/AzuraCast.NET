// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// A permission that a role grants for the whole AzuraCast installation.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is an enum, not a .NET Permission (2026-12-13).")]
public enum AzuraCastGlobalPermission
{
    /// <summary>
    /// Permission to do everything on the installation.
    /// </summary>
    [JsonStringEnumMemberName("administer all")]
    All,

    /// <summary>
    /// Permission to open the administration page.
    /// </summary>
    [JsonStringEnumMemberName("view administration")]
    View,

    /// <summary>
    /// Permission to view the system logs.
    /// </summary>
    [JsonStringEnumMemberName("view system logs")]
    Logs,

    /// <summary>
    /// Permission to change the system settings.
    /// </summary>
    [JsonStringEnumMemberName("administer settings")]
    Settings,

    /// <summary>
    /// Permission to view and delete the API keys of all users, but not enough to create one.
    /// </summary>
    [JsonStringEnumMemberName("administer api keys")]
    ApiKeys,

    /// <summary>
    /// Permission to manage all stations.
    /// </summary>
    [JsonStringEnumMemberName("administer stations")]
    Stations,

    /// <summary>
    /// Permission to manage custom fields.
    /// </summary>
    [JsonStringEnumMemberName("administer custom fields")]
    CustomFields,

    /// <summary>
    /// Permission to manage backups.
    /// </summary>
    [JsonStringEnumMemberName("administer backups")]
    Backups,

    /// <summary>
    /// Permission to manage storage locations.
    /// </summary>
    [JsonStringEnumMemberName("administer storage locations")]
    StorageLocations
}
