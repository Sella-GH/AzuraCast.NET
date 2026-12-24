// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations;

/// <summary>
/// The <c language="text">Api_Station_FileDirectory</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationFileDirectory
{
    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The <c language="text">path</c> property of the AzuraCast API.
    /// </summary>
    public required string Path { get; init; }
}
