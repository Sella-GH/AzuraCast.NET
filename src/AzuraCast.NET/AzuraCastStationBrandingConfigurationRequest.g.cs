// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationBrandingConfiguration</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationBrandingConfigurationRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">default_album_art_url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? DefaultAlbumArtUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">public_custom_css</c> property of the AzuraCast API.
    /// </summary>
    public string? PublicCustomCss
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">public_custom_js</c> property of the AzuraCast API.
    /// </summary>
    public string? PublicCustomJs
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">offline_text</c> property of the AzuraCast API.
    /// </summary>
    public string? OfflineText
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "default_album_art_url" => _setProperties.IsMarked(0),
            "public_custom_css" => _setProperties.IsMarked(1),
            "public_custom_js" => _setProperties.IsMarked(2),
            "offline_text" => _setProperties.IsMarked(3),
            _ => true
        };
}
