// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The method that post-processes the audio of a station.
/// </summary>
public enum AzuraCastAudioProcessingMethod
{
    /// <summary>
    /// No method is stored, and the server processes no audio.
    /// </summary>
    [JsonStringEnumMemberName("")]
    NotSet,

    /// <summary>
    /// No post-processing.
    /// </summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>
    /// Basic normalisation and compression by Liquidsoap.
    /// </summary>
    [JsonStringEnumMemberName("nrj")]
    Liquidsoap,

    /// <summary>
    /// Post-processing with the master_me automatic mastering plugin.
    /// </summary>
    [JsonStringEnumMemberName("master_me")]
    MasterMe,

    /// <summary>
    /// Post-processing with Stereo Tool, which is offered only when Stereo Tool is installed.
    /// </summary>
    [JsonStringEnumMemberName("stereo_tool")]
    StereoTool
}
