// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Generic</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigGeneric
{
    /// <summary>
    /// The <c language="text">webhook_url</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? WebhookUrl { get; init; }

    /// <summary>
    /// The <c language="text">basic_auth_username</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? BasicAuthUsername { get; init; }

    /// <summary>
    /// The <c language="text">basic_auth_password</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? BasicAuthPassword { get; init; }

    /// <summary>
    /// The <c language="text">timeout</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? Timeout { get; init; }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"BasicAuthUsername = {BasicAuthUsername}");
        builder.Append(CultureInfo.CurrentCulture, $", Timeout = {Timeout}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
