// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Telegram</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigTelegram
{
    /// <summary>
    /// The <c language="text">bot_token</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? BotToken { get; init; }

    /// <summary>
    /// The <c language="text">chat_id</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? ChatId { get; init; }

    /// <summary>
    /// The <c language="text">text</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Text { get; init; }

    /// <summary>
    /// The <c language="text">api</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Api { get; init; }

    /// <summary>
    /// The <c language="text">parse_mode</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? ParseMode { get; init; }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"ChatId = {ChatId}");
        builder.Append(CultureInfo.CurrentCulture, $", Text = {Text}");
        builder.Append(CultureInfo.CurrentCulture, $", Api = {Api}");
        builder.Append(CultureInfo.CurrentCulture, $", ParseMode = {ParseMode}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
