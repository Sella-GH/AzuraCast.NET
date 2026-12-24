// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The message queue of AzuraCast that holds background tasks.
/// </summary>
public enum AzuraCastAdminDebugQueueName
{
    /// <summary>
    /// A fast queue for urgent tasks such as dispatching webhooks.
    /// </summary>
    [JsonStringEnumMemberName("high_priority")]
    HighPriority,

    /// <summary>
    /// A fast queue for the tasks that name no other queue.
    /// </summary>
    [JsonStringEnumMemberName("normal_priority")]
    NormalPriority,

    /// <summary>
    /// A fast queue for tasks of low urgency, into which AzuraCast puts no task.
    /// </summary>
    [JsonStringEnumMemberName("low_priority")]
    LowPriority,

    /// <summary>
    /// The slow queue for long media tasks, such as adding, reprocessing or cover art processing.
    /// </summary>
    [JsonStringEnumMemberName("media")]
    Media,

    /// <summary>
    /// The slow queue for backup tasks.
    /// </summary>
    [JsonStringEnumMemberName("backup")]
    Backup
}
