// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhook_GoogleAnalyticsV4</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookGoogleAnalyticsV4 : AzuraCastStationWebhook
{
    /// <summary>
    /// The <c language="text">config</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<AzuraCastStationWebhookConfigGoogleAnalyticsV4>))]
    public new AzuraCastStationWebhookConfigGoogleAnalyticsV4? Config { get; init; }
}
