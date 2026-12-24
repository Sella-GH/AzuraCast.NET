using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api.Stations.Reports;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Reports;

/// <summary>
/// The reports area of a station scope sends the documented requests and reads the recorded answers.
/// </summary>
public sealed class StationReportsApiTests
{
    [Fact]
    public async Task ListHistorySendsTheRangeInUtcAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-history");
        AzuraCastStationReportsListHistoryQuery query = new()
        {
            Start = new DateTimeOffset(2026, 12, 11, 21, 0, 0, TimeSpan.FromHours(2)),
            End = new DateTimeOffset(2026, 12, 11, 19, 10, 0, TimeSpan.Zero)
        };

        IReadOnlyList<AzuraCastDetailedSongHistory> history = await recorded.Client.Station(1).Reports.ListHistoryAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/history?start=2026-12-11T19%3A00%3A00.0000000Z&end=2026-12-11T19%3A10%3A00.0000000Z");
        Assert.NotEmpty(history);
        Assert.Equal(632, history[0].ShId);
        Assert.All(history, static row =>
        {
            Assert.False(string.IsNullOrEmpty(row.Playlist));
            Assert.True(row.Duration is >= 0);
            Assert.False(string.IsNullOrEmpty(row.Song.Title));
            Assert.True(row.PlayedAt > DateTimeOffset.UnixEpoch);
        });
    }

    [Fact]
    public async Task ListHistoryWithoutAQueryLeavesTheRangeToTheServerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-history-default");

        IReadOnlyList<AzuraCastDetailedSongHistory> history = await recorded.Client.Station(1).Reports.ListHistoryAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/history");
        Assert.NotEmpty(history);
    }

    [Fact]
    public async Task ListListenersReadsTheConnectedListenersAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-listeners");

        IReadOnlyList<AzuraCastListener> listeners = await recorded.Client.Station(1).Reports.ListListenersAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/listeners");
        Assert.NotEmpty(listeners);
        AzuraCastListener listener = listeners.First(static candidate => candidate.UserAgent.StartsWith("curl/", StringComparison.Ordinal));
        Assert.Equal("192.0.2.1", listener.Ip);
        Assert.Equal("/radio.mp3 (128kbps MP3)", listener.MountName);
        Assert.True(listener.MountIsLocal);
        Assert.True(listener.ConnectedOn > DateTimeOffset.UnixEpoch);
        Assert.True(listener.ConnectedUntil >= listener.ConnectedOn);
        Assert.True(listener.ConnectedTime is >= 0);
        Assert.StartsWith("curl ", listener.Device.Client, StringComparison.Ordinal);
        Assert.False(listener.Device.IsBrowser);
        Assert.Equal("Internal/Reserved IP", listener.Location.Description);
    }

    [Fact]
    public async Task ListRequestsReadsTheSongRequestsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-requests");

        IReadOnlyList<AzuraCastStationReportSongRequest> requests = await recorded.Client.Station(1).Reports.ListRequestsAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/requests");
        AzuraCastStationReportSongRequest request = Assert.Single(requests);
        Assert.Equal(3, request.Id);
        Assert.Null(request.PlayedAt);
        Assert.Equal(RecordedKit.FirstTrackId, request.Track.UniqueId);
    }

    [Fact]
    public async Task DeleteRequestSendsDeleteWithTheRequestIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-request-delete");

        await recorded.Client.Station(1).Reports.DeleteRequestAsync(999999, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/reports/requests/999999");
    }

    [Fact]
    public async Task ClearRequestsPostsToTheClearPathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-requests-clear");

        await recorded.Client.Station(1).Reports.ClearRequestsAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/reports/requests/clear");
    }

    [Fact]
    public async Task GetChartsReadsTheChartsOfTheListenersAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-charts");

        AzuraCastStationReportCharts charts = await recorded.Client.Station(1).Reports.GetChartsAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/overview/charts");
        AzuraCastStationReportLineSeries series = Assert.Single(charts.Daily.Metrics);
        Assert.Equal("Listeners by Day", series.Label);
        Assert.NotEmpty(series.Data);
        Assert.All(series.Data, static point =>
        {
            Assert.True(point.X is > 0);
            Assert.True(point.Y is >= 0);
        });
    }

    [Fact]
    public async Task GetBestAndWorstReadsTheSongsWithTheMostAndTheFewestListenersAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-best-and-worst");

        AzuraCastStationReportBestAndWorst report = await recorded.Client.Station(1).Reports.GetBestAndWorstAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/overview/best-and-worst");
        IReadOnlyList<AzuraCastStationReportSongStat> best = report.BestAndWorst.Best;
        Assert.NotEmpty(best);
        Assert.All(best, static stat =>
        {
            Assert.False(string.IsNullOrEmpty(stat.Song.Title));
            Assert.Equal(stat.StatEnd - stat.StatStart, stat.StatDelta);
        });
        Assert.Equal(best.Select(static stat => stat.StatDelta).OrderDescending(), best.Select(static stat => stat.StatDelta));
        IReadOnlyList<AzuraCastStationReportSongStat> worst = report.BestAndWorst.Worst;
        Assert.NotEmpty(worst);
        Assert.Equal(worst.Select(static stat => stat.StatDelta).Order(), worst.Select(static stat => stat.StatDelta));
    }

    [Fact]
    public async Task GetByBrowserReadsTheListenersByBrowserAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-by-browser");

        AzuraCastStationReportByBrowser report = await recorded.Client.Station(1).Reports.GetByBrowserAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/overview/by-browser");
        Assert.Contains(report.All, static row => string.Equals(row.Browser, "Chrome", StringComparison.Ordinal));
        Assert.Contains(report.All, static row => string.Equals(row.Browser, "Firefox", StringComparison.Ordinal));
        Assert.All(report.All, static row => Assert.True(row.Listeners is > 0));
    }

    [Fact]
    public async Task GetByClientReadsTheListenersByClientAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-by-client");

        AzuraCastStationReportByClient report = await recorded.Client.Station(1).Reports.GetByClientAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/overview/by-client");
        AzuraCastStationReportClientRow row = Assert.Single(report.All, static candidate => string.Equals(candidate.ClientRaw, "non_browser", StringComparison.Ordinal));
        Assert.True(row.Listeners is >= 1);
    }

    [Fact]
    public async Task GetByCountryReadsTheListenersByCountryAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-by-country");

        AzuraCastStationReportByCountry report = await recorded.Client.Station(1).Reports.GetByCountryAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/overview/by-country");
        Assert.Empty(report.All);
    }

    [Fact]
    public async Task GetByListeningTimeReadsTheListenersByListeningTimeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-by-listening-time");

        AzuraCastStationReportByListeningTime report = await recorded.Client.Station(1).Reports.GetByListeningTimeAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/overview/by-listening-time");
        Assert.Equal(8, report.All.Count);
        Assert.Equal("Less than Thirty Seconds", report.All[0].Label);
        Assert.All(report.All, static row => Assert.True(row.Value is >= 0));
    }

    [Fact]
    public async Task GetByStreamReadsTheListenersByStreamAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-by-stream");

        AzuraCastStationReportByStream report = await recorded.Client.Station(1).Reports.GetByStreamAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/overview/by-stream");
        Assert.Contains(report.All, static row => string.Equals(row.StreamId, "hls_1", StringComparison.Ordinal));
        Assert.Contains(report.All, static row => string.Equals(row.StreamId, "local_1", StringComparison.Ordinal));
        Assert.All(report.All, static row => Assert.True(row.Listeners is > 0));
    }

    [Fact]
    public async Task GetSoundExchangeReturnsTheCsvAsTextAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-soundexchange");

        string csv = await recorded.Client.Station(1).Reports.GetSoundExchangeAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/soundexchange");
        Assert.StartsWith("^NAME_OF_SERVICE^|", csv, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetSoundExchangeSendsTheRangeAsCalendarDatesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-soundexchange-range");
        AzuraCastStationReportsSoundExchangeQuery query = new() { StartDate = new DateOnly(2026, 12, 1), EndDate = new DateOnly(2026, 12, 10) };

        string csv = await recorded.Client.Station(1).Reports.GetSoundExchangeAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/soundexchange?start_date=2026-12-01&end_date=2026-12-10");
        Assert.StartsWith("^NAME_OF_SERVICE^|", csv, StringComparison.Ordinal);
        Assert.True(csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length is > 1);
    }

    [Theory]
    [InlineData(true, "true")]
    [InlineData(false, "false")]
    public async Task GetSoundExchangeSendsWhetherToLookUpMissingIsrcsAsync(bool fetchIsrc, string sent)
    {
        string path = "/api/station/1/reports/soundexchange?fetch_isrc=" + sent;
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", path, MediaTypeNames.Text.Plain, "^NAME_OF_SERVICE^|");
        AzuraCastStationReportsSoundExchangeQuery query = new() { FetchIsrc = fetchIsrc };

        string csv = await recorded.Client.Station(1).Reports.GetSoundExchangeAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, path);
        Assert.Equal("^NAME_OF_SERVICE^|", csv);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-listeners-denied", static async client => await client.Station(1).Reports.ListListenersAsync(cancellationToken: TestContext.Current.CancellationToken));
}
