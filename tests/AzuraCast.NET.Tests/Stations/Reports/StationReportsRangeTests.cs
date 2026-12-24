using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Stations.Reports;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Reports;

/// <summary>
/// The range of dates of the listeners and of the overview reports, sent by each method and answered by a server.
/// </summary>
public sealed class StationReportsRangeTests
{
    private const string SentRange = "start=2026-12-10T19%3A10%3A00.0000000Z&end=2026-12-11T19%3A10%3A00.0000000Z";

    private static readonly DateTimeOffset Start = new(2026, 12, 10, 21, 10, 0, TimeSpan.FromHours(2));
    private static readonly DateTimeOffset End = new(2026, 12, 11, 19, 10, 0, TimeSpan.Zero);
    private static readonly AzuraCastStationReportsListListenersQuery Visits = new() { Start = Start, End = End, Unique = false };
    private static readonly AzuraCastStationReportsOverviewQuery Overview = new() { Start = Start, End = End, Type = AzuraCastStationReportChartType.Average };

    /// <summary>
    /// The fixture that holds an answer of the report, the path with every parameter that the report reads, and the call with the query that all reports share.
    /// </summary>
    public static TheoryData<string, string, Func<IAzuraCastClient, Task>> Reports
        => new()
        {
            { "station-1-reports-best-and-worst", $"/api/station/1/reports/overview/best-and-worst?{SentRange}", static async client => await client.Station(1).Reports.GetBestAndWorstAsync(Overview, TestContext.Current.CancellationToken) },
            { "station-1-reports-by-browser", $"/api/station/1/reports/overview/by-browser?{SentRange}", static async client => await client.Station(1).Reports.GetByBrowserAsync(Overview, TestContext.Current.CancellationToken) },
            { "station-1-reports-by-client", $"/api/station/1/reports/overview/by-client?{SentRange}", static async client => await client.Station(1).Reports.GetByClientAsync(Overview, TestContext.Current.CancellationToken) },
            { "station-1-reports-by-country", $"/api/station/1/reports/overview/by-country?{SentRange}", static async client => await client.Station(1).Reports.GetByCountryAsync(Overview, TestContext.Current.CancellationToken) },
            { "station-1-reports-by-listening-time", $"/api/station/1/reports/overview/by-listening-time?{SentRange}", static async client => await client.Station(1).Reports.GetByListeningTimeAsync(Overview, TestContext.Current.CancellationToken) },
            { "station-1-reports-by-stream", $"/api/station/1/reports/overview/by-stream?{SentRange}", static async client => await client.Station(1).Reports.GetByStreamAsync(Overview, TestContext.Current.CancellationToken) },
            { "station-1-reports-charts", $"/api/station/1/reports/overview/charts?{SentRange}&type=average", static async client => await client.Station(1).Reports.GetChartsAsync(Overview, TestContext.Current.CancellationToken) }
        };

    [Fact]
    public void EveryOverviewReportIsCalledWithTheRange()
    {
        string[] described = [.. RequestDescriptionList.Collect().Where(static description => description.PathTemplate.Contains("/reports/overview/", StringComparison.Ordinal)).Select(static description => description.PathTemplate.Replace("{station_id}", "1", StringComparison.Ordinal)).Order(StringComparer.Ordinal)];
        string[] called = [.. Reports.Select(static row => row.Data.Item2["/api".Length..row.Data.Item2.IndexOf('?', StringComparison.Ordinal)]).Order(StringComparer.Ordinal)];

        Assert.Equal(described, called);
    }

    [Theory]
    [MemberData(nameof(Reports))]
    public async Task AReportSendsTheRangeInUtcAndOnlyTheChartsSendTheTypeAsync(string fixture, string path, Func<IAzuraCastClient, Task> call)
    {
        ArgumentNullException.ThrowIfNull(call);

        string? body = FixtureFiles.Read(fixture).Body;
        Assert.NotNull(body);
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", path, MediaTypeNames.Application.Json, body);

        await call(recorded.Client);

        CallAssert.Sent(recorded, HttpMethod.Get, path);
    }

    [Fact]
    public async Task TheListenersOfARangeAreItsVisitsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-listeners-range");

        IReadOnlyList<AzuraCastListener> visits = await recorded.Client.Station(1).Reports.ListListenersAsync(Visits, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, $"/api/station/1/listeners?{SentRange}&unique=false");
        int listeners = visits.Select(static visit => visit.Hash).Distinct(StringComparer.Ordinal).Count();
        Assert.InRange(listeners, 1, visits.Count - 1);
        Assert.All(visits, static visit => Assert.Equal(visit.ConnectedTime, (visit.ConnectedUntil - visit.ConnectedOn).TotalSeconds));
    }

    [Fact]
    public async Task TheListenersQuerySendsUniqueTrueAsync()
    {
        const string Path = "/api/station/1/listeners?unique=true";
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", Path, MediaTypeNames.Application.Json, "[]");
        AzuraCastStationReportsListListenersQuery query = new() { Unique = true };

        await recorded.Client.Station(1).Reports.ListListenersAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, Path);
    }

    [Fact]
    public async Task TheChartsOfOneDayHoldTheAveragesOfThatDayAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-charts-range");

        AzuraCastStationReportCharts charts = await recorded.Client.Station(1).Reports.GetChartsAsync(Overview, TestContext.Current.CancellationToken);

        AzuraCastStationReportLineSeries series = Assert.Single(charts.Daily.Metrics);
        AzuraCastStationReportPoint day = Assert.Single(series.Data);
        Assert.NotEqual(Math.Truncate(day.Y), day.Y);
    }
}
