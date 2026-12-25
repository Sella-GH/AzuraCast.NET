// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_TuneIn</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigTuneIn
{
    /// <summary>
    /// The <c language="text">partner_id</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? PartnerId { get; init; }

    /// <summary>
    /// The <c language="text">partner_key</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? PartnerKey { get; init; }

    /// <summary>
    /// The <c language="text">station_id</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? StationId { get; init; }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"PartnerId = {PartnerId}");
        builder.Append(CultureInfo.CurrentCulture, $", StationId = {StationId}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
