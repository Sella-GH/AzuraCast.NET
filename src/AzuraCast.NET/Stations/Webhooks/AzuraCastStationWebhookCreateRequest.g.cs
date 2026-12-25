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
/// The body of a request that creates a <c language="text">StationWebhook</c> of the AzuraCast API.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type", IgnoreUnrecognizedTypeDiscriminators = true)]
[JsonDerivedType(typeof(AzuraCastStationWebhookBlueskyCreateRequest), "bluesky")]
[JsonDerivedType(typeof(AzuraCastStationWebhookDiscordCreateRequest), "discord")]
[JsonDerivedType(typeof(AzuraCastStationWebhookEmailCreateRequest), "email")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGenericCreateRequest), "generic")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGetMeRadioCreateRequest), "getmeradio")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGoogleAnalyticsV3CreateRequest), "google_analytics")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGoogleAnalyticsV4CreateRequest), "google_analytics_v4")]
[JsonDerivedType(typeof(AzuraCastStationWebhookGroupMeCreateRequest), "groupme")]
[JsonDerivedType(typeof(AzuraCastStationWebhookMastodonCreateRequest), "mastodon")]
[JsonDerivedType(typeof(AzuraCastStationWebhookMatomoAnalyticsCreateRequest), "matomo_analytics")]
[JsonDerivedType(typeof(AzuraCastStationWebhookRadioDeCreateRequest), "radiode")]
[JsonDerivedType(typeof(AzuraCastStationWebhookRadioRegCreateRequest), "radioreg")]
[JsonDerivedType(typeof(AzuraCastStationWebhookTelegramCreateRequest), "telegram")]
[JsonDerivedType(typeof(AzuraCastStationWebhookTuneInCreateRequest), "tunein")]
[JsonDerivedType(typeof(AzuraCastStationWebhookTwitterCreateRequest), "twitter")]
public abstract record class AzuraCastStationWebhookCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The nickname of the webhook connector.
    /// </summary>
    /// <example>Twitter Post</example>
    public string? Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">is_enabled</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool? IsEnabled
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The events that run the webhook, where an empty list runs it on every update of the now-playing data, with or without an event.
    /// </summary>
    /// <remarks>
    /// The types tunein, radiode, radioreg and getmeradio run only for song_changed and the types google_analytics_v4 and matomo_analytics on every update, whatever the list holds.
    /// The types mastodon and bluesky post only for an event that the list holds and that has a message.
    /// </remarks>
    [JsonConverter(typeof(AzuraCastLenientEnumListConverter<AzuraCastWebhookTrigger>))]
    public IReadOnlyList<AzuraCastWebhookTrigger>? Triggers
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// Detailed webhook configuration (if applicable).
    /// </summary>
    public JsonElement? Config
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => IsPropertySetCore(jsonPropertyName);

    /// <summary>
    /// Tells whether the property of the JSON name was set, for the contract of the JSON context.
    /// </summary>
    /// <param name="jsonPropertyName">The name of the property in the JSON.</param>
    /// <returns><see langword="true"/> when the property is written.</returns>
    private protected virtual bool IsPropertySetCore(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "name" => _setProperties.IsMarked(0),
            "is_enabled" => _setProperties.IsMarked(1),
            "triggers" => _setProperties.IsMarked(2),
            "config" => _setProperties.IsMarked(3),
            _ => true
        };

    /// <summary>
    /// Writes the members of the record into its text.
    /// </summary>
    /// <param name="builder">The text that the members are appended to.</param>
    /// <returns><see langword="true"/> when a member was written.</returns>
    protected virtual bool PrintMembers(StringBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.Append(CultureInfo.CurrentCulture, $"Name = {Name}");
        builder.Append(CultureInfo.CurrentCulture, $", IsEnabled = {IsEnabled}");
        builder.Append(CultureInfo.CurrentCulture, $", Triggers = {Triggers}");
        return true;
    }
}
