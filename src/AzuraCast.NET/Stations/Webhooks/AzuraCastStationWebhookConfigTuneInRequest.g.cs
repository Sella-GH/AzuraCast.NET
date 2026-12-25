// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_TuneIn</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationWebhookConfigTuneInRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">partner_id</c> property of the AzuraCast API.
    /// </summary>
    public string? PartnerId
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">partner_key</c> property of the AzuraCast API.
    /// </summary>
    public string? PartnerKey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">station_id</c> property of the AzuraCast API.
    /// </summary>
    public string? StationId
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
            "partner_id" => _setProperties.IsMarked(0),
            "partner_key" => _setProperties.IsMarked(1),
            "station_id" => _setProperties.IsMarked(2),
            "rate_limit" => _setProperties.IsMarked(3),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"PartnerId = {PartnerId}");
        builder.Append(CultureInfo.CurrentCulture, $", StationId = {StationId}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
