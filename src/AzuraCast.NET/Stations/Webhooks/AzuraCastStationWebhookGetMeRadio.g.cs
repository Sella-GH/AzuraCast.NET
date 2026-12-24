// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhook_GetMeRadio</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookGetMeRadio : AzuraCastStationWebhook
{
    /// <summary>
    /// The <c language="text">config</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<AzuraCastStationWebhookConfigGetMeRadio>))]
    public new AzuraCastStationWebhookConfigGetMeRadio? Config { get; init; }
}
