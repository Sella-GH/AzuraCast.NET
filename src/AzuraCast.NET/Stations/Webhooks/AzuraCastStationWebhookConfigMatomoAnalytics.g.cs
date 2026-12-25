// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_MatomoAnalytics</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigMatomoAnalytics
{
    /// <summary>
    /// The <c language="text">matomo_url</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? MatomoUrl { get; init; }

    /// <summary>
    /// The <c language="text">token</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Token { get; init; }

    /// <summary>
    /// The <c language="text">site_id</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? SiteId { get; init; }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"MatomoUrl = {MatomoUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", SiteId = {SiteId}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
