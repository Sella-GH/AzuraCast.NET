// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Telegram</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationWebhookConfigTelegramRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">bot_token</c> property of the AzuraCast API.
    /// </summary>
    public string? BotToken
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">chat_id</c> property of the AzuraCast API.
    /// </summary>
    public string? ChatId
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">text</c> property of the AzuraCast API.
    /// </summary>
    public string? Text
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">api</c> property of the AzuraCast API.
    /// </summary>
    public string? Api
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">parse_mode</c> property of the AzuraCast API.
    /// </summary>
    public string? ParseMode
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "bot_token" => _setProperties.IsMarked(0),
            "chat_id" => _setProperties.IsMarked(1),
            "text" => _setProperties.IsMarked(2),
            "api" => _setProperties.IsMarked(3),
            "parse_mode" => _setProperties.IsMarked(4),
            "rate_limit" => _setProperties.IsMarked(5),
            _ => true
        };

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
