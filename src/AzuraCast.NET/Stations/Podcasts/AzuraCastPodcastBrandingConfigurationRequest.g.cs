// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The <c language="text">PodcastBrandingConfiguration</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastPodcastBrandingConfigurationRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">public_custom_html</c> property of the AzuraCast API.
    /// </summary>
    public string? PublicCustomHtml
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">enable_op3_prefix</c> property of the AzuraCast API.
    /// </summary>
    public bool? EnableOp3Prefix
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "public_custom_html" => _setProperties.IsMarked(0),
            "enable_op3_prefix" => _setProperties.IsMarked(1),
            _ => true
        };
}
