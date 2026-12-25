// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhookConfig_Discord</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationWebhookConfigDiscord
{
    /// <summary>
    /// The <c language="text">webhook_url</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? WebhookUrl { get; init; }

    /// <summary>
    /// The <c language="text">content</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Content { get; init; }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Title { get; init; }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Description { get; init; }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url { get; init; }

    /// <summary>
    /// The <c language="text">author</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Author { get; init; }

    /// <summary>
    /// The <c language="text">thumbnail</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Thumbnail { get; init; }

    /// <summary>
    /// The <c language="text">footer</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Footer { get; init; }

    /// <summary>
    /// The <c language="text">color</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? Color { get; init; }

    /// <summary>
    /// The <c language="text">include_timestamp</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientBooleanConverter))]
    public bool? IncludeTimestamp { get; init; }

    /// <summary>
    /// The <c language="text">rate_limit</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? RateLimit { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Content = {Content}");
        builder.Append(CultureInfo.CurrentCulture, $", Title = {Title}");
        builder.Append(CultureInfo.CurrentCulture, $", Description = {Description}");
        builder.Append(CultureInfo.CurrentCulture, $", Url = {Url}");
        builder.Append(CultureInfo.CurrentCulture, $", Author = {Author}");
        builder.Append(CultureInfo.CurrentCulture, $", Thumbnail = {Thumbnail}");
        builder.Append(CultureInfo.CurrentCulture, $", Footer = {Footer}");
        builder.Append(CultureInfo.CurrentCulture, $", Color = {Color}");
        builder.Append(CultureInfo.CurrentCulture, $", IncludeTimestamp = {IncludeTimestamp}");
        builder.Append(CultureInfo.CurrentCulture, $", RateLimit = {RateLimit}");
        return true;
    }
}
