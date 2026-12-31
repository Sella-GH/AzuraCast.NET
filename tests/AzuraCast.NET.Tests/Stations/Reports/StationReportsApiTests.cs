using System;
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
    public async Task GetSoundExchangeSendsTheRangeAsCalendarDatesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-soundexchange-range");
        AzuraCastStationReportsSoundExchangeQuery query = new() { StartDate = new DateOnly(2026, 12, 1), EndDate = new DateOnly(2026, 12, 10) };

        string csv = await recorded.Client.Station(1).Reports.GetSoundExchangeAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/reports/soundexchange?start_date=2026-12-01&end_date=2026-12-10");
        Assert.StartsWith("^NAME_OF_SERVICE^|", csv, StringComparison.Ordinal);
        Assert.True(csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length is > 1);
    }

    [Fact]
    public async Task GetSoundExchangeSendsWhetherToLookUpMissingIsrcsAsync()
    {
        const string Path = "/api/station/1/reports/soundexchange?fetch_isrc=false";
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", Path, MediaTypeNames.Text.Plain, "^NAME_OF_SERVICE^|");
        AzuraCastStationReportsSoundExchangeQuery query = new() { FetchIsrc = false };

        string csv = await recorded.Client.Station(1).Reports.GetSoundExchangeAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, Path);
        Assert.Equal("^NAME_OF_SERVICE^|", csv);
    }
}
