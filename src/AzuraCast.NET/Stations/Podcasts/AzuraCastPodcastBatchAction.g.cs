// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The action to take with the specified rows.
/// </summary>
public enum AzuraCastPodcastBatchAction
{
    /// <summary>
    /// List the selected episodes with their details.
    /// </summary>
    [JsonStringEnumMemberName("list")]
    List,

    /// <summary>
    /// Delete the selected episodes.
    /// </summary>
    [JsonStringEnumMemberName("delete")]
    Delete,

    /// <summary>
    /// Edit the selected episodes with the records that the request sends.
    /// </summary>
    [JsonStringEnumMemberName("edit")]
    Edit
}
