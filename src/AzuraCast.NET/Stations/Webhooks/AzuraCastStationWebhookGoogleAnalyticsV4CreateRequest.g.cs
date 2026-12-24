// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhook_GoogleAnalyticsV4</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest : AzuraCastStationWebhookCreateRequest
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">config</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<AzuraCastStationWebhookConfigGoogleAnalyticsV4Request>))]
    public new AzuraCastStationWebhookConfigGoogleAnalyticsV4Request? Config
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <inheritdoc/>
    private protected override bool IsPropertySetCore(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "config" => _setProperties.IsMarked(0),
            _ => base.IsPropertySetCore(jsonPropertyName)
        };
}
