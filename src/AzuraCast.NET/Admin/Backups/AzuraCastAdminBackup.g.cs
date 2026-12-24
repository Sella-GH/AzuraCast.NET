// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Backups;

/// <summary>
/// The <c language="text">Api_Admin_Backup</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminBackup
{
    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// The <c language="text">path</c> property of the AzuraCast API.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>
    /// The <c language="text">basename</c> property of the AzuraCast API.
    /// </summary>
    public required string Basename { get; init; }

    /// <summary>
    /// The <c language="text">pathEncoded</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("pathEncoded")]
    public required string PathEncoded { get; init; }

    /// <summary>
    /// The <c language="text">timestamp</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The <c language="text">size</c> property of the AzuraCast API.
    /// </summary>
    public required long Size { get; init; }

    /// <summary>
    /// The <c language="text">storageLocationId</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("storageLocationId")]
    public required long StorageLocationId { get; init; }
}
