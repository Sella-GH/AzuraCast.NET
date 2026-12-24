// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The <c language="text">PodcastBrandingConfiguration</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastBrandingConfiguration
{
    /// <summary>
    /// The <c language="text">public_custom_html</c> property of the AzuraCast API.
    /// </summary>
    public string? PublicCustomHtml { get; init; }

    /// <summary>
    /// The <c language="text">enable_op3_prefix</c> property of the AzuraCast API.
    /// </summary>
    public bool EnableOp3Prefix { get; init; }
}
