// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_WidgetCustomization</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastWidgetCustomization
{
    /// <summary>
    /// Primary accent color (hex without #).
    /// </summary>
    /// <example>2196F3</example>
    [JsonPropertyName("primaryColor")]
    public string? PrimaryColor { get; init; }

    /// <summary>
    /// Background color (hex without #).
    /// </summary>
    /// <example>ffffff</example>
    [JsonPropertyName("backgroundColor")]
    public string? BackgroundColor { get; init; }

    /// <summary>
    /// Text color (hex without #).
    /// </summary>
    /// <example>000000</example>
    [JsonPropertyName("textColor")]
    public string? TextColor { get; init; }

    /// <summary>
    /// Whether album art should be shown.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("showAlbumArt")]
    public bool ShowAlbumArt { get; init; }

    /// <summary>
    /// Whether the widget should use rounded corners.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("roundedCorners")]
    public bool RoundedCorners { get; init; }

    /// <summary>
    /// Whether autoplay should be requested.
    /// </summary>
    /// <example>false</example>
    public bool Autoplay { get; init; }

    /// <summary>
    /// Whether the volume controls are visible.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("showVolumeControls")]
    public bool ShowVolumeControls { get; init; }

    /// <summary>
    /// Whether track progress is visible.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("showTrackProgress")]
    public bool ShowTrackProgress { get; init; }

    /// <summary>
    /// Whether stream selection controls are visible.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("showStreamSelection")]
    public bool ShowStreamSelection { get; init; }

    /// <summary>
    /// Whether the history button is visible.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("showHistoryButton")]
    public bool ShowHistoryButton { get; init; }

    /// <summary>
    /// Whether the request button is visible.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("showRequestButton")]
    public bool ShowRequestButton { get; init; }

    /// <summary>
    /// Whether the playlist download button is visible.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("showPlaylistButton")]
    public bool ShowPlaylistButton { get; init; }

    /// <summary>
    /// Initial player volume (0-100).
    /// </summary>
    /// <example>75</example>
    [JsonPropertyName("initialVolume")]
    public long InitialVolume { get; init; }

    /// <summary>
    /// Layout variant for the widget.
    /// </summary>
    /// <example>horizontal</example>
    public string Layout
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// Whether to show an "open popup" button.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("enablePopupPlayer")]
    public bool EnablePopupPlayer { get; init; }

    /// <summary>
    /// Whether to persist playback state across pages.
    /// </summary>
    /// <example>false</example>
    [JsonPropertyName("continuousPlay")]
    public bool ContinuousPlay { get; init; }

    /// <summary>
    /// Additional CSS applied to the widget.
    /// </summary>
    /// <example>.radio-player-widget { border-radius: 12px; }</example>
    [JsonPropertyName("customCss")]
    public string? CustomCss { get; init; }
}
