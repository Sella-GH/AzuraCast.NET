// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_RadioReg</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigRadioReg
{
    /// <summary>
    /// The <c language="text">apikey</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Apikey { get; init; }

    /// <summary>
    /// The <c language="text">webhookurl</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Webhookurl { get; init; }

    /// <summary>
    /// The <c language="text">send_cover_art</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientBooleanConverter))]
    public bool? SendCoverArt { get; init; }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"SendCoverArt = {SendCoverArt}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
