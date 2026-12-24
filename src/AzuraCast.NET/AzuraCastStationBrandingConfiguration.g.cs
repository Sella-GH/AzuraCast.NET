// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationBrandingConfiguration</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBrandingConfiguration
{
    /// <summary>
    /// The <c language="text">default_album_art_url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? DefaultAlbumArtUrl { get; init; }

    /// <summary>
    /// The <c language="text">public_custom_css</c> property of the AzuraCast API.
    /// </summary>
    public string? PublicCustomCss { get; init; }

    /// <summary>
    /// The <c language="text">public_custom_js</c> property of the AzuraCast API.
    /// </summary>
    public string? PublicCustomJs { get; init; }

    /// <summary>
    /// The <c language="text">offline_text</c> property of the AzuraCast API.
    /// </summary>
    public string? OfflineText { get; init; }
}
