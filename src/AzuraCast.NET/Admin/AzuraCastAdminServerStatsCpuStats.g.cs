// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServerStats_CpuStats</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServerStatsCpuStats
{
    /// <summary>
    /// The <c language="text">total</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminServerStatsCpuStatsSection Total { get; init; }

    /// <summary>
    /// The <c language="text">cores</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastAdminServerStatsCpuStatsSection> Cores { get; init; }

    /// <summary>
    /// The <c language="text">load</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<double> Load { get; init; }
}
