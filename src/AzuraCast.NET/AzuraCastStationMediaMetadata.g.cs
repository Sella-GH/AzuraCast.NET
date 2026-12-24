// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationMediaMetadata</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationMediaMetadata
{
    /// <summary>
    /// Value (in dB) to amplify the current track to produce a uniform loudness.
    /// </summary>
    /// <example>-1.5</example>
    public double? Amplify { get; init; }

    /// <summary>
    /// Seconds from the start of the track to end fading in.
    /// </summary>
    /// <example>2.0</example>
    public double? FadeIn { get; init; }

    /// <summary>
    /// Seconds from the end of the track to begin fading out.
    /// </summary>
    /// <example>2.0</example>
    public double? FadeOut { get; init; }

    /// <summary>
    /// Seconds from the start of the track to start playback (cue in).
    /// </summary>
    /// <example>3.5</example>
    public double? CueIn { get; init; }

    /// <summary>
    /// Seconds from the start of the track to end playback (cue out).
    /// </summary>
    /// <example>181.5</example>
    public double? CueOut { get; init; }

    /// <summary>
    /// Seconds from the start of the track to begin fading in the next track.
    /// </summary>
    /// <example>180.0</example>
    public double? CrossStartNext { get; init; }
}
