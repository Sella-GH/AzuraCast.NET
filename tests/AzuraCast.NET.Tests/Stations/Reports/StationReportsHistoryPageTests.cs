using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Stations.Reports;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Reports;

/// <summary>
/// The song history read page by page, answered by hand-built pages.
/// </summary>
public sealed class StationReportsHistoryPageTests
{
    private static async Task<(List<long> Ids, AzuraCastPage<AzuraCastDetailedSongHistory> Last)> ReadAllPagesAsync(RecordedAzuraCastClient recorded)
    {
        List<long> ids = [];
        long number = 1;
        AzuraCastPage<AzuraCastDetailedSongHistory> page;

        do
        {
            AzuraCastPageRequest request = new() { Number = number++, Size = 2 };
            page = await recorded.Client.Station(1).Reports.ListHistoryPageAsync(request, cancellationToken: TestContext.Current.CancellationToken);
            ids.AddRange(page.Rows.Select(static row => row.ShId));
        }
        while (page.Number < page.TotalPages);

        return (ids, page);
    }

    private const string Path = "/api/station/1/history";

    [Fact]
    public async Task ALoopOverThePagesStopsAfterTheLastShortPageAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], PageFixture(1, 2, 3, 2, 1, 2), PageFixture(2, 2, 3, 2, 3));

        (List<long> ids, AzuraCastPage<AzuraCastDetailedSongHistory> page) = await ReadAllPagesAsync(recorded);

        Assert.Equal([1L, 2, 3], ids);
        Assert.Equal(2, recorded.Handler.ReceivedRequests().Count);
        Assert.Equal(2, page.Number);
        Assert.Equal(2, page.Size);
        Assert.Equal(3, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Single(page.Rows);
        AzuraCastPageLinks links = new() { First = Link(2, 1), Previous = Link(2, 1), Next = Link(2, 2), Last = Link(2, 2) };
        Assert.Equal(links, page.Links);
    }

    [Fact]
    public async Task AnEmptyListHasOnePageWithoutRowsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], PageFixture(1, 10, 0, 1));
        AzuraCastPageRequest request = new() { Size = 10 };

        AzuraCastPage<AzuraCastDetailedSongHistory> page = await recorded.Client.Station(1).Reports.ListHistoryPageAsync(request, cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, $"{Path}?per_page=10&page=1");
        Assert.Empty(page.Rows);
        Assert.Equal(0, page.TotalCount);
        Assert.Equal(1, page.TotalPages);
    }

    [Fact]
    public async Task APageAfterTheLastOneHasNoRowsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], PageFixture(5, 2, 3, 2));
        AzuraCastPageRequest request = new() { Number = 5, Size = 2 };

        AzuraCastPage<AzuraCastDetailedSongHistory> page = await recorded.Client.Station(1).Reports.ListHistoryPageAsync(request, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(page.Rows);
        Assert.Equal(5, page.Number);
        Assert.Equal(2, page.TotalPages);
    }

    [Fact]
    public async Task APageOfARangeSendsTheRangeBeforeTheSizeAndTheNumberAsync()
    {
        const string PathAndQuery = $"{Path}?start=2026-12-11T19%3A00%3A00.0000000Z&end=2026-12-11T19%3A10%3A00.0000000Z&per_page=25&page=3";
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", PathAndQuery, MediaTypeNames.Application.Json, Body(3, 25, 0, 1));
        AzuraCastPageRequest request = new() { Number = 3, Size = 25 };
        AzuraCastStationReportsListHistoryQuery query = new()
        {
            Start = new DateTimeOffset(2026, 12, 11, 21, 0, 0, TimeSpan.FromHours(2)),
            End = new DateTimeOffset(2026, 12, 11, 19, 10, 0, TimeSpan.Zero)
        };

        await recorded.Client.Station(1).Reports.ListHistoryPageAsync(request, query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, PathAndQuery);
    }

    [Fact]
    public async Task ANullPageIsRefusedBeforeARequestIsSentAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([]);

        await CallAssert.RejectsNullAsync(recorded, "page", async () => await recorded.Client.Station(1).Reports.ListHistoryPageAsync(NullArgument.Of<AzuraCastPageRequest>(), cancellationToken: TestContext.Current.CancellationToken));
    }

    private static RecordedFixture PageFixture(long number, long size, long total, long totalPages, params long[] ids)
        => RecordedFixture.Create("GET", Link(size, number), 200, MediaTypeNames.Application.Json, Body(number, size, total, totalPages, ids));

    private static string Link(long size, long number)
        => string.Create(CultureInfo.InvariantCulture, $"{Path}?per_page={size}&page={number}");

    private static string Body(long number, long size, long total, long totalPages, params long[] ids)
    {
        string rows = string.Join(',', ids.Select(static id => string.Create(CultureInfo.InvariantCulture, $$$"""{"sh_id":{{{id}}},"played_at":1797798180,"duration":6,"is_request":false,"song":{}}""")));
        string previous = Link(size, long.Clamp(number - 1, 1, totalPages));
        string next = Link(size, long.Min(number + 1, totalPages));
        return string.Create(CultureInfo.InvariantCulture, $$$"""{"page":{{{number}}},"per_page":{{{size}}},"total":{{{total}}},"total_pages":{{{totalPages}}},"links":{"first":"{{{Link(size, 1)}}}","previous":"{{{previous}}}","next":"{{{next}}}","last":"{{{Link(size, totalPages)}}}"},"rows":[{{{rows}}}]}""");
    }
}
