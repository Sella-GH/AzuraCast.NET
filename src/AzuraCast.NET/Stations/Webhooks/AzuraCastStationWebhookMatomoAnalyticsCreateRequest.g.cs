// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhook_MatomoAnalytics</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookMatomoAnalyticsCreateRequest : AzuraCastStationWebhookCreateRequest
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">config</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<AzuraCastStationWebhookConfigMatomoAnalyticsRequest>))]
    public new AzuraCastStationWebhookConfigMatomoAnalyticsRequest? Config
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
