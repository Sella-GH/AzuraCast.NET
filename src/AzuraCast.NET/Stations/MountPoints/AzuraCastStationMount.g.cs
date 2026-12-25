// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace AzuraCast.Api.Stations.MountPoints;

/// <summary>
/// The <c language="text">StationMount</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMount
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/radio.mp3</example>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">display_name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>128kbps MP3</example>
    public string DisplayName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">is_visible_on_public_pages</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool IsVisibleOnPublicPages { get; init; }

    /// <summary>
    /// The <c language="text">is_default</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool IsDefault { get; init; }

    /// <summary>
    /// The <c language="text">is_public</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool IsPublic { get; init; }

    /// <summary>
    /// The <c language="text">fallback_mount</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/error.mp3</example>
    public string? FallbackMount { get; init; }

    /// <summary>
    /// The <c language="text">relay_url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://radio.example.com:8000/radio.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? RelayUrl { get; init; }

    /// <summary>
    /// The <c language="text">authhash</c> property of the AzuraCast API.
    /// </summary>
    public string? Authhash { get; init; }

    /// <summary>
    /// The <c language="text">max_listener_duration</c> property of the AzuraCast API.
    /// </summary>
    /// <example>43200</example>
    public long MaxListenerDuration { get; init; }

    /// <summary>
    /// The <c language="text">enable_autodj</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool EnableAutodj { get; init; }

    /// <summary>
    /// The <c language="text">autodj_format</c> property of the AzuraCast API.
    /// </summary>
    /// <example>mp3</example>
    public AzuraCastStreamFormat? AutodjFormat { get; init; }

    /// <summary>
    /// The <c language="text">autodj_bitrate</c> property of the AzuraCast API.
    /// </summary>
    /// <example>128</example>
    public long? AutodjBitrate { get; init; }

    /// <summary>
    /// The <c language="text">custom_listen_url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://custom-listen-url.example.com/stream.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? CustomListenUrl { get; init; }

    /// <summary>
    /// The <c language="text">frontend_config</c> property of the AzuraCast API.
    /// </summary>
    public string? FrontendConfig { get; init; }

    /// <summary>
    /// The most recent number of unique listeners.
    /// </summary>
    /// <example>10</example>
    public long ListenersUnique { get; init; }

    /// <summary>
    /// The most recent number of total (non-unique) listeners.
    /// </summary>
    /// <example>12</example>
    public long ListenersTotal { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", Name = {Name}");
        builder.Append(CultureInfo.CurrentCulture, $", DisplayName = {DisplayName}");
        builder.Append(CultureInfo.CurrentCulture, $", IsVisibleOnPublicPages = {IsVisibleOnPublicPages}");
        builder.Append(CultureInfo.CurrentCulture, $", IsDefault = {IsDefault}");
        builder.Append(CultureInfo.CurrentCulture, $", IsPublic = {IsPublic}");
        builder.Append(CultureInfo.CurrentCulture, $", FallbackMount = {FallbackMount}");
        builder.Append(CultureInfo.CurrentCulture, $", RelayUrl = {RelayUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", MaxListenerDuration = {MaxListenerDuration}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableAutodj = {EnableAutodj}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjFormat = {AutodjFormat}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjBitrate = {AutodjBitrate}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomListenUrl = {CustomListenUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", FrontendConfig = {FrontendConfig}");
        builder.Append(CultureInfo.CurrentCulture, $", ListenersUnique = {ListenersUnique}");
        builder.Append(CultureInfo.CurrentCulture, $", ListenersTotal = {ListenersTotal}");
        return true;
    }
}
