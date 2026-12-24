// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The batch action to perform.
/// </summary>
public enum AzuraCastStationFileBatchAction
{
    /// <summary>
    /// Delete the selected files and directories.
    /// </summary>
    [JsonStringEnumMemberName("delete")]
    Delete,

    /// <summary>
    /// Set the playlists of the selected files and directories to the given ones, which can include a new playlist.
    /// </summary>
    [JsonStringEnumMemberName("playlist")]
    Playlist,

    /// <summary>
    /// Move the selected files and directories to another directory.
    /// </summary>
    [JsonStringEnumMemberName("move")]
    Move,

    /// <summary>
    /// Add the selected files to the queue of the AutoDJ.
    /// </summary>
    [JsonStringEnumMemberName("queue")]
    Queue,

    /// <summary>
    /// Play the selected files immediately, interrupting the current song.
    /// </summary>
    [JsonStringEnumMemberName("immediate")]
    Immediate,

    /// <summary>
    /// Process the selected files again.
    /// </summary>
    [JsonStringEnumMemberName("reprocess")]
    Reprocess,

    /// <summary>
    /// Clear the extra metadata of the selected files and process them again.
    /// </summary>
    [JsonStringEnumMemberName("clear-extra")]
    ClearExtra,

    /// <summary>
    /// Clear the computed AutoCue values of the selected files and directories.
    /// </summary>
    [JsonStringEnumMemberName("clear-computed-autocue")]
    ClearComputedAutoCue
}
