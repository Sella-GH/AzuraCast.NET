using System;
using System.Collections.Generic;
using System.Globalization;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// The dates that an operation names in braces, such as the window of a report, which move with the day of the run and have a fixed value in the fixture.
/// </summary>
internal static class MovingValues
{
    internal const string HistoryStart = "historyStart";
    internal const string HistoryEnd = "historyEnd";
    internal const string ScheduleStart = "scheduleStart";
    internal const string ScheduleEnd = "scheduleEnd";
    internal const string SoundExchangeStart = "soundExchangeStart";
    internal const string SoundExchangeEnd = "soundExchangeEnd";
    internal const string ReportStart = "reportStart";
    internal const string ReportEnd = "reportEnd";
    private const string MomentFormat = "yyyy-MM-dd'T'HH:mm:ss.fffffff'Z'";
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Gets the values that the fixtures show, whatever day the run is.
    /// </summary>
    public static IReadOnlyDictionary<string, string> Fixed { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [HistoryStart] = "2026-12-11T19:00:00.0000000Z",
        [HistoryEnd] = "2026-12-11T19:10:00.0000000Z",
        [ScheduleStart] = "2026-12-14T00:00:00.0000000Z",
        [ScheduleEnd] = "2026-12-21T00:00:00.0000000Z",
        [SoundExchangeStart] = "2026-12-01",
        [SoundExchangeEnd] = "2026-12-10",
        [ReportStart] = "2026-12-10T19:10:00.0000000Z",
        [ReportEnd] = "2026-12-11T19:10:00.0000000Z"
    };

    /// <summary>
    /// Creates the real values of the moment of the run: the history of the last five minutes, the schedule of the next seven days, the SoundExchange report of the last fourteen days and the other reports of the last 24 hours.
    /// </summary>
    /// <param name="now">The moment of the run.</param>
    /// <returns>The values by their names.</returns>
    public static IReadOnlyDictionary<string, string> Create(in DateTimeOffset now)
    {
        DateTimeOffset utc = now.ToUniversalTime();
        DateTimeOffset today = new(utc.Year, utc.Month, utc.Day, 0, 0, 0, TimeSpan.Zero);
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [HistoryStart] = utc.AddMinutes(-5).ToString(MomentFormat, CultureInfo.InvariantCulture),
            [HistoryEnd] = utc.ToString(MomentFormat, CultureInfo.InvariantCulture),
            [ScheduleStart] = today.ToString(MomentFormat, CultureInfo.InvariantCulture),
            [ScheduleEnd] = today.AddDays(7).ToString(MomentFormat, CultureInfo.InvariantCulture),
            [SoundExchangeStart] = today.AddDays(-14).ToString(DateFormat, CultureInfo.InvariantCulture),
            [SoundExchangeEnd] = today.ToString(DateFormat, CultureInfo.InvariantCulture),
            [ReportStart] = utc.AddDays(-1).ToString(MomentFormat, CultureInfo.InvariantCulture),
            [ReportEnd] = utc.ToString(MomentFormat, CultureInfo.InvariantCulture)
        };
    }
}
