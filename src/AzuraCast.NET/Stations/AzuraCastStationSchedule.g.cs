// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations;

/// <summary>
/// A time window of the schedule of a playlist or a streamer.
/// </summary>
/// <remarks>
/// A request replaces the whole window: the server takes a property that is not sent as its default, also for a window that keeps its ID.
/// </remarks>
public sealed record class AzuraCastStationSchedule
{
    /// <summary>
    /// The time of day at which the window starts, in the time zone of the station, as hours and minutes in one number such as 900 for 09:00.
    /// </summary>
    /// <example>900</example>
    public required long StartTime { get; init; }

    /// <summary>
    /// The time of day at which the window ends, as hours and minutes in one number such as 2200 for 22:00.
    /// </summary>
    /// <remarks>
    /// An end before the start lies on the next day.
    /// </remarks>
    /// <example>2200</example>
    public required long EndTime { get; init; }

    /// <summary>
    /// The days of the week on which the window starts, where an empty list stands for every day.
    /// </summary>
    public required IReadOnlyList<AzuraCastDayOfWeek> Days { get; init; }

    /// <summary>
    /// Whether the playlist plays through only once in the window.
    /// </summary>
    /// <example>false</example>
    public required bool LoopOnce { get; init; }

    /// <summary>
    /// Used to suppress the global request queue while this schedule window is active.
    /// </summary>
    /// <example>false</example>
    public required bool PreventRequests { get; init; }

    /// <summary>
    /// Reset the playlist's internal queue when this schedule window becomes active.
    /// </summary>
    /// <example>false</example>
    public required bool ResetQueueAtStart { get; init; }

    /// <summary>
    /// Also reset nested playlist groups and member playlists (playlist groups only).
    /// </summary>
    /// <remarks>
    /// Members with preserve_queue_on_recursive_reset keep their queues.
    /// The server takes it as false without <c language="text">reset_queue_at_start</c>.
    /// </remarks>
    /// <example>false</example>
    public required bool ResetQueueRecursive { get; init; }

    /// <summary>
    /// While this schedule window is active, the playlist only plays via its playlist groups.
    /// </summary>
    /// <remarks>
    /// It has no effect on playlists that are not members of a playlist group.
    /// With prevent_requests, the request queue is only blocked while the playlist can play.
    /// </remarks>
    /// <example>false</example>
    public required bool PlayOnlyViaGroups { get; init; }

    /// <summary>
    /// The ID of the window.
    /// </summary>
    /// <remarks>
    /// A request sends it to change a window that exists, because the server creates a window without it anew.
    /// </remarks>
    public required long Id { get; init; }

    /// <summary>
    /// The first day on which the window can start, as YYYY-MM-DD.
    /// </summary>
    /// <remarks>
    /// Null or an empty text means that there is no first day.
    /// </remarks>
    public string? StartDate { get; init; }

    /// <summary>
    /// The last day on which the window can start, as YYYY-MM-DD.
    /// </summary>
    /// <remarks>
    /// Null or an empty text means that there is no last day.
    /// </remarks>
    public string? EndDate { get; init; }
}
