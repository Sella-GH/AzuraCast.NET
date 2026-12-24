using System;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The query of the seven overview reports, from <see cref="IAzuraCastStationReportsApi.GetChartsAsync"/> to <see cref="IAzuraCastStationReportsApi.GetByStreamAsync"/>: the range of dates and what the charts count.
/// </summary>
/// <remarks>
/// A date is sent in UTC, whatever offset it has.
/// </remarks>
public sealed record class AzuraCastStationReportsOverviewQuery
{
    /// <summary>
    /// Gets the start of the range, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to two weeks before today when the range has no end either.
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
    /// </remarks>
    public DateTimeOffset? End { get; init; }

    /// <summary>
    /// Gets what the charts count, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the unique listeners.
    /// Only <see cref="IAzuraCastStationReportsApi.GetChartsAsync"/> sends it, and the other reports ignore it.
    /// </remarks>
    public AzuraCastStationReportChartType? Type { get; init; }
}
