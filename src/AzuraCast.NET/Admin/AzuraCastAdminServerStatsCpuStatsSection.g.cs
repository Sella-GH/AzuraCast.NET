// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServerStats_CpuStatsSection</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServerStatsCpuStatsSection
{
    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The <c language="text">usage</c> property of the AzuraCast API.
    /// </summary>
    public required string Usage { get; init; }

    /// <summary>
    /// The <c language="text">idle</c> property of the AzuraCast API.
    /// </summary>
    public required string Idle { get; init; }

    /// <summary>
    /// The <c language="text">io_wait</c> property of the AzuraCast API.
    /// </summary>
    public required string IoWait { get; init; }

    /// <summary>
    /// The <c language="text">steal</c> property of the AzuraCast API.
    /// </summary>
    public required string Steal { get; init; }
}
