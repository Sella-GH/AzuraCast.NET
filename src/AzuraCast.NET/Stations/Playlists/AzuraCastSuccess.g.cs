// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_Success</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastSuccess
{
    /// <summary>
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    public required bool Success { get; init; }
}
