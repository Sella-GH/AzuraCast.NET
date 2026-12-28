using System;

namespace AzuraCast.Api.PublicApi.Stations;

/// <summary>
/// The optional filters of the schedule of a public station.
/// </summary>
public sealed record class AzuraCastPublicStationsListScheduleQuery
{
    /// <summary>
    /// Gets the date and time that the schedule entries are compared to, or <see langword="null"/> for the current time of the server.
    /// </summary>
    /// <remarks>
    /// The library sends it in UTC.
    /// </remarks>
    public DateTimeOffset? Now { get; init; }

    /// <summary>
    /// Gets the number of upcoming and ongoing entries to return, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// The default of the server is 5.
    /// </remarks>
    public int? Rows { get; init; }

    /// <summary>
    /// Gets the start of a range of dates whose schedule entries to return, or <see langword="null"/> for the entries that come next.
    /// </summary>
    /// <remarks>
    /// The library sends it in UTC.
    /// A range takes no <see cref="Now"/> and no <see cref="Rows"/>.
    /// The answer holds every entry that runs at some time of the range, grouped by schedule item and not in the order of time.
    /// The server keeps that answer for 10 minutes and gives it to every range that starts and ends on the same days in the time zone of the station.
    /// </remarks>
    public DateTimeOffset? Start { get; init; }

    /// <summary>
    /// Gets the end of the range, or <see langword="null"/> for the end of today in the time zone of the station.
    /// </summary>
    /// <remarks>
    /// The library sends it in UTC.
    /// An end needs a <see cref="Start"/>.
    /// The server swaps the two when the end is before the start, so a start after today needs an end.
    /// The server takes the whole minute of the start and of the end.
    /// </remarks>
    public DateTimeOffset? End { get; init; }
}
