using System;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The query of <see cref="IAzuraCastStationReportsApi.ListListenersAsync"/>: the range of dates and how to list the visits.
/// </summary>
/// <remarks>
/// A date is sent in UTC, whatever offset it has.
/// </remarks>
public sealed record class AzuraCastStationReportsListListenersQuery
{
    /// <summary>
    /// Gets the start of the range, or <see langword="null"/> for the listeners that are connected now.
    /// </summary>
    /// <remarks>
    /// With a start, the server lists every visit that overlaps the range and cuts its times to the range.
    /// The server includes the whole minute of the start.
    /// </remarks>
    public DateTimeOffset? Start { get; init; }

    /// <summary>
    /// Gets the end of the range, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the end of today.
    /// An end needs a <see cref="Start"/>.
    /// The server includes the whole minute of the end.
    /// A listener who is still connected counts as connected until the end of the range, even when that is in the future.
    /// </remarks>
    public DateTimeOffset? End { get; init; }

    /// <summary>
    /// Gets whether the server joins the visits of one listener into one row, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to <see langword="true"/>.
    /// With <see langword="false"/>, each visit is a row.
    /// </remarks>
    public bool? Unique { get; init; }
}
