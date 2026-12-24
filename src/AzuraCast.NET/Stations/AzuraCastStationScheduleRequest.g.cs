// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations;

/// <summary>
/// A time window of the schedule of a playlist or a streamer.
/// </summary>
/// <remarks>
/// A request replaces the whole window: the server takes a property that is not sent as its default, also for a window that keeps its ID.
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationScheduleRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The time of day at which the window starts, in the time zone of the station, as hours and minutes in one number such as 900 for 09:00.
    /// </summary>
    /// <example>900</example>
    public required long StartTime
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The time of day at which the window ends, as hours and minutes in one number such as 2200 for 22:00.
    /// </summary>
    /// <remarks>
    /// An end before the start lies on the next day.
    /// </remarks>
    /// <example>2200</example>
    public required long EndTime
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The days of the week on which the window starts, where an empty list stands for every day.
    /// </summary>
    public IReadOnlyList<AzuraCastDayOfWeek>? Days
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// Whether the playlist plays through only once in the window.
    /// </summary>
    /// <example>false</example>
    public bool? LoopOnce
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// Used to suppress the global request queue while this schedule window is active.
    /// </summary>
    /// <example>false</example>
    public bool? PreventRequests
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// Reset the playlist's internal queue when this schedule window becomes active.
    /// </summary>
    /// <example>false</example>
    public bool? ResetQueueAtStart
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// Also reset nested playlist groups and member playlists (playlist groups only).
    /// </summary>
    /// <remarks>
    /// Members with preserve_queue_on_recursive_reset keep their queues.
    /// The server takes it as false without <c language="text">reset_queue_at_start</c>.
    /// </remarks>
    /// <example>false</example>
    public bool? ResetQueueRecursive
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// While this schedule window is active, the playlist only plays via its playlist groups.
    /// </summary>
    /// <remarks>
    /// It has no effect on playlists that are not members of a playlist group.
    /// With prevent_requests, the request queue is only blocked while the playlist can play.
    /// </remarks>
    /// <example>false</example>
    public bool? PlayOnlyViaGroups
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The ID of the window.
    /// </summary>
    /// <remarks>
    /// A request sends it to change a window that exists, because the server creates a window without it anew.
    /// </remarks>
    public long? Id
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The first day on which the window can start, as YYYY-MM-DD.
    /// </summary>
    /// <remarks>
    /// Null or an empty text means that there is no first day.
    /// </remarks>
    public string? StartDate
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The last day on which the window can start, as YYYY-MM-DD.
    /// </summary>
    /// <remarks>
    /// Null or an empty text means that there is no last day.
    /// </remarks>
    public string? EndDate
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "start_time" => _setProperties.IsMarked(0),
            "end_time" => _setProperties.IsMarked(1),
            "days" => _setProperties.IsMarked(2),
            "loop_once" => _setProperties.IsMarked(3),
            "prevent_requests" => _setProperties.IsMarked(4),
            "reset_queue_at_start" => _setProperties.IsMarked(5),
            "reset_queue_recursive" => _setProperties.IsMarked(6),
            "play_only_via_groups" => _setProperties.IsMarked(7),
            "id" => _setProperties.IsMarked(8),
            "start_date" => _setProperties.IsMarked(9),
            "end_date" => _setProperties.IsMarked(10),
            _ => true
        };
}
