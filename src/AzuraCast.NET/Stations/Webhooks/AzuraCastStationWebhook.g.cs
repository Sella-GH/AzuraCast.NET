// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The <c language="text">StationWebhook</c> schema of the AzuraCast API.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type", IgnoreUnrecognizedTypeDiscriminators = true)]
[JsonDerivedType(typeof(AzuraCastStationWebhookBluesky), "bluesky")]
[JsonDerivedType(typeof(AzuraCastStationWebhookDiscord), "discord")]
[JsonDerivedType(typeof(AzuraCastStationWebhookEmail), "email")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGeneric), "generic")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGetMeRadio), "getmeradio")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGoogleAnalyticsV3), "google_analytics")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGoogleAnalyticsV4), "google_analytics_v4")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGroupMe), "groupme")]
[JsonDerivedType(typeof(AzuraCastStationWebhookMastodon), "mastodon")]
[JsonDerivedType(typeof(AzuraCastStationWebhookMatomoAnalytics), "matomo_analytics")]
[JsonDerivedType(typeof(AzuraCastStationWebhookRadioDe), "radiode")]
[JsonDerivedType(typeof(AzuraCastStationWebhookRadioReg), "radioreg")]
[JsonDerivedType(typeof(AzuraCastStationWebhookTelegram), "telegram")]
[JsonDerivedType(typeof(AzuraCastStationWebhookTuneIn), "tunein")]
[JsonDerivedType(typeof(AzuraCastStationWebhookTwitter), "twitter")]
public record class AzuraCastStationWebhook
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The nickname of the webhook connector.
    /// </summary>
    /// <example>Twitter Post</example>
    public string? Name { get; init; }

    /// <summary>
    /// The <c language="text">is_enabled</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool IsEnabled { get; init; }

    /// <summary>
    /// The events that run the webhook, where an empty list runs it on every update of the now-playing data, with or without an event.
    /// </summary>
    /// <remarks>
    /// The types tunein, radiode, radioreg and getmeradio run only for song_changed and the types google_analytics_v4 and matomo_analytics on every update, whatever the list holds.
    /// The types mastodon and bluesky post only for an event that the list holds and that has a message.
    /// The library skips an entry that it does not know, because the server stores the list without a check.
    /// </remarks>
    [JsonConverter(typeof(AzuraCastLenientEnumListConverter<AzuraCastWebhookTrigger>))]
    public IReadOnlyList<AzuraCastWebhookTrigger> Triggers
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// Detailed webhook configuration (if applicable).
    /// </summary>
    /// <remarks>
    /// The server sends an empty array [] instead of an object when nothing is configured.
    /// A webhook whose record has a Config of its own leaves this one null, so read the Config of that record.
    /// </remarks>
    public JsonElement? Config { get; init; }

    /// <summary>
    /// Internal details used by the webhook to preserve state.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public IReadOnlyDictionary<string, JsonElement>? Metadata { get; init; }

    /// <summary>
    /// Writes the members of the record into its text.
    /// </summary>
    /// <param name="builder">The text that the members are appended to.</param>
    /// <returns><see langword="true"/> when a member was written.</returns>
    protected virtual bool PrintMembers(StringBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", Name = {Name}");
        builder.Append(CultureInfo.CurrentCulture, $", IsEnabled = {IsEnabled}");
        builder.Append(CultureInfo.CurrentCulture, $", Triggers = {Triggers}");
        builder.Append(CultureInfo.CurrentCulture, $", Metadata = {Metadata}");
        return true;
    }
}
