// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServerStats</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServerStats
{
    /// <summary>
    /// The <c language="text">cpu</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminServerStatsCpuStats Cpu { get; init; }

    /// <summary>
    /// The <c language="text">memory</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminServerStatsMemoryStats Memory { get; init; }

    /// <summary>
    /// The <c language="text">swap</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminServerStatsStorageStats Swap { get; init; }

    /// <summary>
    /// The <c language="text">disk</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminServerStatsStorageStats Disk { get; init; }

    /// <summary>
    /// The <c language="text">network</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastAdminServerStatsNetworkInterfaceStats> Network { get; init; }
}
