// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// An entry of <c language="text">record</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastMediaBatchResultRecord
{
    /// <summary>
    /// The ID of the new playlist.
    /// </summary>
    public long Id { get; init; }

    /// <summary>
    /// The name of the new playlist.
    /// </summary>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;
}
