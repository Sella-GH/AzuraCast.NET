// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Mastodon</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigMastodon
{
    /// <summary>
    /// The <c language="text">instance_url</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? InstanceUrl { get; init; }

    /// <summary>
    /// The <c language="text">access_token</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? AccessToken { get; init; }

    /// <summary>
    /// The <c language="text">visibility</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Visibility { get; init; }

    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Message { get; init; }

    /// <summary>
    /// The <c language="text">message_song_changed_live</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? MessageSongChangedLive { get; init; }

    /// <summary>
    /// The <c language="text">message_live_connect</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? MessageLiveConnect { get; init; }

    /// <summary>
    /// The <c language="text">message_live_disconnect</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? MessageLiveDisconnect { get; init; }

    /// <summary>
    /// The <c language="text">message_station_offline</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? MessageStationOffline { get; init; }

    /// <summary>
    /// The <c language="text">message_station_online</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? MessageStationOnline { get; init; }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"InstanceUrl = {InstanceUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", Visibility = {Visibility}");
        builder.Append(CultureInfo.CurrentCulture, $", Message = {Message}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageSongChangedLive = {MessageSongChangedLive}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageLiveConnect = {MessageLiveConnect}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageLiveDisconnect = {MessageLiveDisconnect}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageStationOffline = {MessageStationOffline}");
        builder.Append(CultureInfo.CurrentCulture, $", MessageStationOnline = {MessageStationOnline}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
