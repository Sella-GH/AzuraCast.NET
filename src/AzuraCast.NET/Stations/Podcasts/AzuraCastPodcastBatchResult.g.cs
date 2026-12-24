// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The <c language="text">Api_PodcastBatchResult</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastBatchResult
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
    /// The <c language="text">episodes</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastPodcastBatchResultEpisode> Episodes { get; init; }

    /// <summary>
    /// The <c language="text">records</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastPodcastEpisode>? Records { get; init; }
}
