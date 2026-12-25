// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_RadioReg</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationWebhookConfigRadioRegRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">apikey</c> property of the AzuraCast API.
    /// </summary>
    public string? Apikey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">webhookurl</c> property of the AzuraCast API.
    /// </summary>
    public string? Webhookurl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">send_cover_art</c> property of the AzuraCast API.
    /// </summary>
    public bool? SendCoverArt
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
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
            _setProperties.Mark(3);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "apikey" => _setProperties.IsMarked(0),
            "webhookurl" => _setProperties.IsMarked(1),
            "send_cover_art" => _setProperties.IsMarked(2),
            "rate_limit" => _setProperties.IsMarked(3),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"SendCoverArt = {SendCoverArt}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
