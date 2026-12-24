// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServerStats_MemoryStats</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServerStatsMemoryStats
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
    /// The <c language="text">buffers_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string BuffersBytes { get; init; }

    /// <summary>
    /// The <c language="text">buffers_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string BuffersReadable { get; init; }

    /// <summary>
    /// The <c language="text">cached_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string CachedBytes { get; init; }

    /// <summary>
    /// The <c language="text">cached_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string CachedReadable { get; init; }

    /// <summary>
    /// The <c language="text">sReclaimable_bytes</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("sReclaimable_bytes")]
    public required string SReclaimableBytes { get; init; }

    /// <summary>
    /// The <c language="text">sReclaimable_readable</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("sReclaimable_readable")]
    public required string SReclaimableReadable { get; init; }

    /// <summary>
    /// The <c language="text">shmem_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string ShmemBytes { get; init; }

    /// <summary>
    /// The <c language="text">shmem_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string ShmemReadable { get; init; }

    /// <summary>
    /// The <c language="text">used_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string UsedBytes { get; init; }

    /// <summary>
    /// The <c language="text">used_readable</c> property of the AzuraCast API.
    /// </summary>
    public required string UsedReadable { get; init; }
}
