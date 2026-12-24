// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public.NowPlaying;
#pragma warning restore CA1716

/// <summary>
/// The <c language="text">Api_NowPlaying_StationMount</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastNowPlayingStationMount
{
    /// <summary>
    /// Mount/Remote ID number.
    /// </summary>
    /// <example>1</example>
    public required long Id { get; init; }

    /// <summary>
    /// The display name of the mount point or the remote relay.
    /// </summary>
    /// <example>/radio.mp3</example>
    public required string Name { get; init; }

    /// <summary>
    /// Full listening URL specific to this mount.
    /// </summary>
    /// <example>http://localhost:8000/radio.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string Url { get; init; }

    /// <summary>
    /// Bitrate (kbps) of the broadcasted audio (if known).
    /// </summary>
    /// <example>128</example>
    public long? Bitrate { get; init; }

    /// <summary>
    /// Audio encoding format of broadcasted audio (if known).
    /// </summary>
    /// <example>mp3</example>
    public string? Format { get; init; }

    /// <summary>
    /// The <c language="text">listeners</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastNowPlayingListeners Listeners { get; init; }

    /// <summary>
    /// The relative path that corresponds to this mount point.
    /// </summary>
    /// <example>/radio.mp3</example>
    public required string Path { get; init; }

    /// <summary>
    /// If the mount is the default mount for the parent station.
    /// </summary>
    /// <example>true</example>
    public required bool IsDefault { get; init; }
}
