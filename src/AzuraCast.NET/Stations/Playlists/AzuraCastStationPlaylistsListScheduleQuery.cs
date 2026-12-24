using System;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The query of <see cref="IAzuraCastStationPlaylistsApi.ListScheduleAsync"/>: the range of the events.
/// </summary>
/// <remarks>
/// A date is sent in UTC, whatever offset it has.
/// </remarks>
public sealed record class AzuraCastStationPlaylistsListScheduleQuery
{
    /// <summary>
    /// Gets the start of the range, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to two weeks before today when the range has no end either.
    /// </remarks>
    public DateTimeOffset? Start { get; init; }

    /// <summary>
    /// Gets the end of the range, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the end of today, and the server swaps the two when <see cref="Start"/> is after that, so set an end for a range that starts after today.
    /// An end needs a <see cref="Start"/>.
    /// The server includes the whole minute of the end.
    /// </remarks>
    public DateTimeOffset? End { get; init; }
}
