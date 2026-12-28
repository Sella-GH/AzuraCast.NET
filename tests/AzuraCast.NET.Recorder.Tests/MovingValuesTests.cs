using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The dates in braces that move with the day of the run and keep a fixed value in the fixture.
/// </summary>
public sealed class MovingValuesTests : IDisposable
{
    private static readonly DateTimeOffset Moment = new(2027, 3, 9, 14, 30, 15, TimeSpan.FromHours(2));
    private readonly string _directory = Directory.CreateTempSubdirectory("azuracast-recorder-").FullName;

    public void Dispose()
        => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void TheHistoryIsTheLastFiveMinutesInUtcWithSevenDecimals()
    {
        IReadOnlyDictionary<string, string> values = MovingValues.Create(in Moment);

        Assert.Equal("2027-03-09T12:25:15.0000000Z", values[MovingValues.HistoryStart]);
        Assert.Equal("2027-03-09T12:30:15.0000000Z", values[MovingValues.HistoryEnd]);
    }

    [Fact]
    public void TheScheduleIsTheNextSevenDaysFromMidnightUtc()
    {
        IReadOnlyDictionary<string, string> values = MovingValues.Create(in Moment);

        Assert.Equal("2027-03-09T00:00:00.0000000Z", values[MovingValues.ScheduleStart]);
        Assert.Equal("2027-03-16T00:00:00.0000000Z", values[MovingValues.ScheduleEnd]);
    }

    [Fact]
    public void TheSoundExchangeReportIsTheLastFourteenDaysAsDates()
    {
        IReadOnlyDictionary<string, string> values = MovingValues.Create(in Moment);

        Assert.Equal("2027-02-23", values[MovingValues.SoundExchangeStart]);
        Assert.Equal("2027-03-09", values[MovingValues.SoundExchangeEnd]);
    }

    [Fact]
    public void TheOtherReportsAreTheLastDayUpToTheRun()
    {
        IReadOnlyDictionary<string, string> values = MovingValues.Create(in Moment);

        Assert.Equal("2027-03-08T12:30:15.0000000Z", values[MovingValues.ReportStart]);
        Assert.Equal("2027-03-09T12:30:15.0000000Z", values[MovingValues.ReportEnd]);
    }

    [Fact]
    public void EveryMovingValueHasAFixedValue()
        => Assert.Equal(MovingValues.Create(in Moment).Keys.Order(StringComparer.Ordinal), MovingValues.Fixed.Keys.Order(StringComparer.Ordinal), StringComparer.Ordinal);

    [Fact]
    public async Task ThePathSendsTheRealDatesAndTheFixtureShowsTheFixedOnesAsync()
    {
        using HttpLocalServer server = new(RequestSender.ApiKeyHeader);
        server.Answer("/api/stations", "[]");
        server.Answer("/api/admin/users", "[]");
        server.Answer("/api/admin/settings", "{}");
        server.Answer("/api/history", "[]");
        string file = Path.Join(_directory, "operations.json");
        await File.WriteAllTextAsync(file, """[ { "name": "history", "method": "GET", "path": "/api/history?start={historyStart}&end={historyEnd}" } ]""", TestContext.Current.CancellationToken);
        FixtureRecorder recorder = new(NullLogger<FixtureRecorder>.Instance) { Clock = new FakeTimeProvider(Moment) };

        int failures = await recorder.RecordAsync(server.CreateAddress("localhost"), RecorderKeys.ApiKey, file, Path.Join(_directory, "fixtures"), TestContext.Current.CancellationToken);

        Assert.Equal(0, failures);
        HttpSeenRequest request = server.Seen.Single(static seen => string.Equals(seen.Uri.AbsolutePath, "/api/history", StringComparison.Ordinal));
        Assert.Equal("?start=2027-03-09T12%3A25%3A15.0000000Z&end=2027-03-09T12%3A30%3A15.0000000Z", request.Uri.Query);
        Assert.Equal("/api/history?start=2026-12-11T19%3A00%3A00.0000000Z&end=2026-12-11T19%3A10%3A00.0000000Z", FixtureStore.Read(Path.Join(_directory, "fixtures", "history.json")).Path);
    }
}
