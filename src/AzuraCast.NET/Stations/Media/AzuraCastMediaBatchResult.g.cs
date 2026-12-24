// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_MediaBatchResult</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastMediaBatchResult
{
    /// <summary>
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    /// The <c language="text">errors</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<string> Errors { get; init; }

    /// <summary>
    /// The <c language="text">files</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<string> Files { get; init; }

    /// <summary>
    /// The <c language="text">directories</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<string> Directories { get; init; }

    /// <summary>
    /// The playlist that the action playlist created, or null when it created none.
    /// </summary>
    public AzuraCastMediaBatchResultRecord? Record { get; init; }
}
