using System;

namespace AzuraCast.Api.Stations.Reports;

/// <summary>
/// The range of days and the options of the SoundExchange report of a station.
/// </summary>
public sealed record class AzuraCastStationReportsSoundExchangeQuery
{
    /// <summary>
    /// Gets the first day of the range, or <see langword="null"/> for the day that the server chooses.
    /// </summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>
    /// Gets the last day of the range, or <see langword="null"/> for the day that the server chooses.
    /// </summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// Gets whether the server asks MusicBrainz for the ISRC of each song whose media file has none, or <see langword="null"/> to send nothing.
    /// </summary>
    /// <remarks>
    /// Defaults to <see langword="null"/>, and the server asks for none without the option.
    /// The server asks for one song after the other, at most once a second, and answers only when it has asked for all of them, so a large report takes minutes.
    /// About ten such songs pass the default <see cref="AzuraCastClientOptions.AttemptTimeout"/> of 10 seconds, so raise it and <see cref="AzuraCastClientOptions.TotalRequestTimeout"/> for this call.
    /// An attempt that takes too long is repeated, and the server asks MusicBrainz again.
    /// The artist and the title of each such song go to MusicBrainz.
    /// A song that MusicBrainz does not know or whose lookup fails keeps an empty ISRC.
    /// The server does not save a found ISRC on the media file, so a later report asks again.
    /// </remarks>
    public bool? FetchIsrc { get; init; }
}
