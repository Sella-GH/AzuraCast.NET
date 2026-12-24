// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations;

/// <summary>
/// The audio format of a station stream.
/// </summary>
public enum AzuraCastStreamFormat
{
    /// <summary>
    /// MP3 audio, the default format.
    /// </summary>
    [JsonStringEnumMemberName("mp3")]
    Mp3,

    /// <summary>
    /// Ogg Vorbis audio.
    /// </summary>
    [JsonStringEnumMemberName("ogg")]
    Ogg,

    /// <summary>
    /// AAC audio in an ADTS stream.
    /// </summary>
    [JsonStringEnumMemberName("aac")]
    Aac,

    /// <summary>
    /// Opus audio in the Ogg container.
    /// </summary>
    [JsonStringEnumMemberName("opus")]
    Opus,

    /// <summary>
    /// Lossless FLAC audio in the Ogg container.
    /// </summary>
    [JsonStringEnumMemberName("flac")]
    Flac
}
