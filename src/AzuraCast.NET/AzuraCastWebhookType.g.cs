// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The service that a webhook sends its notification to.
/// </summary>
public enum AzuraCastWebhookType
{
    /// <summary>
    /// A message to any URL when the data of the station changes.
    /// </summary>
    [JsonStringEnumMemberName("generic")]
    Generic,

    /// <summary>
    /// An email to the given addresses.
    /// </summary>
    [JsonStringEnumMemberName("email")]
    Email,

    /// <summary>
    /// The changes of the song metadata, sent to TuneIn AIR.
    /// </summary>
    [JsonStringEnumMemberName("tunein")]
    TuneIn,

    /// <summary>
    /// The changes of the song metadata, sent to radio.de.
    /// </summary>
    [JsonStringEnumMemberName("radiode")]
    RadioDe,

    /// <summary>
    /// The changes of the song metadata, sent to RadioReg.net.
    /// </summary>
    [JsonStringEnumMemberName("radioreg")]
    RadioReg,

    /// <summary>
    /// The changes of the song metadata, sent to GetMeRadio.
    /// </summary>
    [JsonStringEnumMemberName("getmeradio")]
    GetMeRadio,

    /// <summary>
    /// A custom message to a Discord server.
    /// </summary>
    [JsonStringEnumMemberName("discord")]
    Discord,

    /// <summary>
    /// A message to a Telegram channel through the Telegram Bot API.
    /// </summary>
    [JsonStringEnumMemberName("telegram")]
    Telegram,

    /// <summary>
    /// A message to a GroupMe channel through the GroupMe Bot API.
    /// </summary>
    [JsonStringEnumMemberName("groupme")]
    GroupMe,

    /// <summary>
    /// A post on a Mastodon instance.
    /// </summary>
    [JsonStringEnumMemberName("mastodon")]
    Mastodon,

    /// <summary>
    /// A post on Bluesky.
    /// </summary>
    [JsonStringEnumMemberName("bluesky")]
    Bluesky,

    /// <summary>
    /// The listener details of the stream, sent to Google Analytics 4.
    /// </summary>
    [JsonStringEnumMemberName("google_analytics_v4")]
    GoogleAnalyticsV4,

    /// <summary>
    /// The listener details of the stream, sent to Matomo Analytics.
    /// </summary>
    [JsonStringEnumMemberName("matomo_analytics")]
    MatomoAnalytics,

    /// <summary>
    /// A retired type for posts on Twitter, which the server still lists but no connector handles.
    /// </summary>
    [JsonStringEnumMemberName("twitter")]
    Twitter,

    /// <summary>
    /// A retired type for Google Analytics 3, which the server still lists but no connector handles.
    /// </summary>
    [JsonStringEnumMemberName("google_analytics")]
    GoogleAnalyticsV3
}
