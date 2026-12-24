// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhook_RadioReg</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookRadioReg : AzuraCastStationWebhook
{
    /// <summary>
    /// The <c language="text">config</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<AzuraCastStationWebhookConfigRadioReg>))]
    public new AzuraCastStationWebhookConfigRadioReg? Config { get; init; }
}
