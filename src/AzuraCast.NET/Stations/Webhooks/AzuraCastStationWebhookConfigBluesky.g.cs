// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Bluesky</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigBluesky
{
    /// <summary>
    /// The <c language="text">handle</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Handle { get; init; }

    /// <summary>
    /// The <c language="text">app_password</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? AppPassword { get; init; }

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
        builder.Append(CultureInfo.CurrentCulture, $"Handle = {Handle}");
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
