// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServerStats_StorageStats</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServerStatsStorageStats
{
    /// <summary>
    /// The <c language="text">total_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string TotalBytes { get; init; }

    /// <summary>
    /// The <c language="text">total_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string TotalReadable { get; init; }

    /// <summary>
    /// The <c language="text">free_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string FreeBytes { get; init; }

    /// <summary>
    /// The <c language="text">free_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string FreeReadable { get; init; }

    /// <summary>
    /// The <c language="text">used_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string UsedBytes { get; init; }

    /// <summary>
    /// The <c language="text">used_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string UsedReadable { get; init; }
}
