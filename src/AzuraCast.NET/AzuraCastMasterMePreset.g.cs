// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The preset of the master_me post-processing.
/// </summary>
public enum AzuraCastMasterMePreset
{
    /// <summary>
    /// No preset, which the server stores as null and treats as the general preset for music.
    /// </summary>
    [JsonStringEnumMemberName("")]
    NotSet,

    /// <summary>
    /// A general preset for music.
    /// </summary>
    [JsonStringEnumMemberName("music_general")]
    MusicGeneral,

    /// <summary>
    /// A general preset for speech.
    /// </summary>
    [JsonStringEnumMemberName("speech_general")]
    SpeechGeneral,

    /// <summary>
    /// A preset for the EBU R128 loudness standard, whose target of -23 LUFS applies only while the loudness target of the station is 0.
    /// </summary>
    [JsonStringEnumMemberName("ebu_r128")]
    EbuR128,

    /// <summary>
    /// A preset for the loudness that Apple Podcasts asks for, whose target of -16 LUFS applies only while the loudness target of the station is 0.
    /// </summary>
    [JsonStringEnumMemberName("apple_podcasts")]
    ApplePodcasts,

    /// <summary>
    /// A preset for the loudness that YouTube asks for, whose target of -14 LUFS applies only while the loudness target of the station is 0.
    /// </summary>
    [JsonStringEnumMemberName("youtube")]
    YouTube
}
