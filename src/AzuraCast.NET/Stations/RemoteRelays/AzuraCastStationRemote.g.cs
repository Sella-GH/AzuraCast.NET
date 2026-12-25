// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.RemoteRelays;

/// <summary>
/// The combination StationRemote and HasLinks of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationRemote
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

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
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastRemoteAdapter Type { get; init; }

    /// <summary>
    /// The <c language="text">is_editable</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool IsEditable { get; init; }

    /// <summary>
    /// The <c language="text">enable_autodj</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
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
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://custom-url.example.com</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string Url
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">mount</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/stream.mp3</example>
    public string? Mount { get; init; }

    /// <summary>
    /// The <c language="text">admin_password</c> property of the AzuraCast API.
    /// </summary>
    /// <example>password</example>
    public string? AdminPassword { get; init; }

    /// <summary>
    /// The <c language="text">source_port</c> property of the AzuraCast API.
    /// </summary>
    /// <example>8000</example>
    public long? SourcePort { get; init; }

    /// <summary>
    /// The <c language="text">source_mount</c> property of the AzuraCast API.
    /// </summary>
    /// <example>/</example>
    public string? SourceMount { get; init; }

    /// <summary>
    /// The <c language="text">source_username</c> property of the AzuraCast API.
    /// </summary>
    /// <example>source</example>
    public string? SourceUsername { get; init; }

    /// <summary>
    /// The <c language="text">source_password</c> property of the AzuraCast API.
    /// </summary>
    /// <example>password</example>
    public string? SourcePassword { get; init; }

    /// <summary>
    /// The <c language="text">is_public</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool IsPublic { get; init; }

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

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", DisplayName = {DisplayName}");
        builder.Append(CultureInfo.CurrentCulture, $", IsVisibleOnPublicPages = {IsVisibleOnPublicPages}");
        builder.Append(CultureInfo.CurrentCulture, $", Type = {Type}");
        builder.Append(CultureInfo.CurrentCulture, $", IsEditable = {IsEditable}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableAutodj = {EnableAutodj}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjFormat = {AutodjFormat}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjBitrate = {AutodjBitrate}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomListenUrl = {CustomListenUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", Url = {Url}");
        builder.Append(CultureInfo.CurrentCulture, $", Mount = {Mount}");
        builder.Append(CultureInfo.CurrentCulture, $", SourcePort = {SourcePort}");
        builder.Append(CultureInfo.CurrentCulture, $", SourceMount = {SourceMount}");
        builder.Append(CultureInfo.CurrentCulture, $", SourceUsername = {SourceUsername}");
        builder.Append(CultureInfo.CurrentCulture, $", IsPublic = {IsPublic}");
        builder.Append(CultureInfo.CurrentCulture, $", ListenersUnique = {ListenersUnique}");
        builder.Append(CultureInfo.CurrentCulture, $", ListenersTotal = {ListenersTotal}");
        builder.Append(CultureInfo.CurrentCulture, $", Links = {Links}");
        return true;
    }
}
