// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_Station_BulkMediaImportRow</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBulkMediaImportRow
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
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    /// The <c language="text">error</c> property of the AzuraCast API.
    /// </summary>
    public string? Error { get; init; }
}
