// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_Station_BulkMediaPreviewRow</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBulkMediaPreviewRow
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// The <c language="text">artist</c> property of the AzuraCast API.
    /// </summary>
    public string? Artist { get; init; }

    /// <summary>
    /// The <c language="text">has_changes</c> property of the AzuraCast API.
    /// </summary>
    public required bool HasChanges { get; init; }

    /// <summary>
    /// The <c language="text">changes</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<AzuraCastStationBulkMediaPreviewRowChanges>))]
    public AzuraCastStationBulkMediaPreviewRowChanges? Changes { get; init; }

    /// <summary>
    /// The <c language="text">error</c> property of the AzuraCast API.
    /// </summary>
    public string? Error { get; init; }
}
