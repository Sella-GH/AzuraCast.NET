// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations;

/// <summary>
/// The <c language="text">Api_StationQuota</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationQuota
{
    /// <summary>
    /// The <c language="text">used</c> property of the AzuraCast API.
    /// </summary>
    public required string Used { get; init; }

    /// <summary>
    /// The <c language="text">used_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string UsedBytes { get; init; }

    /// <summary>
    /// The <c language="text">used_percent</c> property of the AzuraCast API.
    /// </summary>
    public required long UsedPercent { get; init; }

    /// <summary>
    /// The <c language="text">available</c> property of the AzuraCast API.
    /// </summary>
    public required string Available { get; init; }

    /// <summary>
    /// The <c language="text">available_bytes</c> property of the AzuraCast API.
    /// </summary>
    public required string AvailableBytes { get; init; }

    /// <summary>
    /// The <c language="text">quota</c> property of the AzuraCast API.
    /// </summary>
    public string? Quota { get; init; }

    /// <summary>
    /// The <c language="text">quota_bytes</c> property of the AzuraCast API.
    /// </summary>
    public string? QuotaBytes { get; init; }

    /// <summary>
    /// The <c language="text">is_full</c> property of the AzuraCast API.
    /// </summary>
    public required bool IsFull { get; init; }

    /// <summary>
    /// The <c language="text">num_files</c> property of the AzuraCast API.
    /// </summary>
    public long? NumFiles { get; init; }
}
