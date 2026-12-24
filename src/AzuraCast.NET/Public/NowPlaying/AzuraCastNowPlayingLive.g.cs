// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_NowPlaying_Live</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNowPlayingLive
{
    /// <summary>
    /// Whether the stream is known to currently have a live DJ.
    /// </summary>
    /// <example>false</example>
    public required bool IsLive { get; init; }

    /// <summary>
    /// The current active streamer/DJ, if one is available.
    /// </summary>
    /// <example>DJ Jazzy Jeff</example>
    public required string StreamerName { get; init; }

    /// <summary>
    /// The start timestamp of the current broadcast, if one is available.
    /// </summary>
    /// <example>1591548318</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset? BroadcastStart { get; init; }

    /// <summary>
    /// URL to the streamer artwork (if available).
    /// </summary>
    /// <example>https://example.com/1200/1200</example>
    public string? Art { get; init; }
}
