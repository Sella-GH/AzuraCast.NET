using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.Api.Admin;
using AzuraCast.Api.PublicApi.Stations;
using AzuraCast.Api.Stations.Media;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// Pages that a server recorded: every page of a list, the empty ones and the page of a call without a key.
/// </summary>
public sealed class RecordedPageTests
{
    [Fact]
    public async Task ThePagesOfTheMediaFilesHoldTheWholeListInItsOrderAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-files", "station-1-media-files-page-1", "station-1-media-files-page-2", "station-1-media-files-page-3");
        IReadOnlyList<AzuraCastStationMedia> whole = await recorded.Client.Station(1).Media.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        (List<string> paths, List<int> sizes, AzuraCastPage<AzuraCastStationMedia> page) = await ReadAllPagesAsync(recorded);

        Assert.Equal(whole.Select(static file => file.Path), paths, StringComparer.Ordinal);
        Assert.Equal([3, 3, 2], sizes);
        Assert.Equal(whole.Count, page.TotalCount);
    }

    [Fact]
    public async Task APageAfterTheLastOneIsEmptyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-files-page-4");
        AzuraCastPageRequest request = new() { Number = 4, Size = 3 };

        AzuraCastPage<AzuraCastStationMedia> page = await recorded.Client.Station(1).Media.ListPageAsync(request, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(page.Rows);
        Assert.Equal(4, page.Number);
        Assert.Equal(3, page.TotalPages);
        Assert.Equal("/api/station/1/files?per_page=3&page=3", page.Links.Last);
    }

    [Fact]
    public async Task AnEmptyListHasOnePageAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-passkeys-page");
        AzuraCastPageRequest request = new() { Size = 10 };

        AzuraCastPage<AzuraCastAccountPasskey> page = await recorded.Client.Account.ListPasskeysPageAsync(request, TestContext.Current.CancellationToken);

        Assert.Empty(page.Rows);
        Assert.Equal(0, page.TotalCount);
        Assert.Equal(1, page.TotalPages);
    }

    [Fact]
    public async Task APublicListSendsNoKeyAndGetsTheSizeThatTheServerAllowsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-requests-page");
        AzuraCastPageRequest request = new() { Size = 100 };

        AzuraCastPage<AzuraCastStationRequest> page = await recorded.Client.PublicApi.Stations.ListRequestableSongsPageAsync(1, request, cancellationToken: TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/requests?per_page=100&page=1")));
        Assert.Equal(25, page.Size);
        Assert.Equal(8, page.Rows.Count);
    }

    [Fact]
    public async Task APageInTheMiddleOfTheAuditLogNamesItsNeighboursAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-auditlog-page");
        // The audit log grows with every recording, so the fixture gives the expected totals.
        using JsonDocument body = JsonDocument.Parse(FixtureFiles.Read("admin-auditlog-page").Body!);
        long total = body.RootElement.GetProperty("total").GetInt64();
        AzuraCastPageRequest request = new() { Number = 2, Size = 5 };

        AzuraCastPage<AzuraCastAuditLog> page = await recorded.Client.Admin.ListAuditLogPageAsync(request, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(5, page.Rows.Count);
        Assert.InRange(total, 11, long.MaxValue);
        Assert.Equal(total, page.TotalCount);
        Assert.Equal((total + 4) / 5, page.TotalPages);
        Assert.Equal("/api/admin/auditlog?per_page=5&page=1", page.Links.Previous);
        Assert.Equal("/api/admin/auditlog?per_page=5&page=3", page.Links.Next);
    }

    private static async Task<(List<string> Paths, List<int> Sizes, AzuraCastPage<AzuraCastStationMedia> Last)> ReadAllPagesAsync(RecordedAzuraCastClient recorded)
    {
        List<string> paths = [];
        List<int> sizes = [];
        long number = 1;
        AzuraCastPage<AzuraCastStationMedia> page;

        do
        {
            AzuraCastPageRequest request = new() { Number = number++, Size = 3 };
            page = await recorded.Client.Station(1).Media.ListPageAsync(request, cancellationToken: TestContext.Current.CancellationToken);
            paths.AddRange(page.Rows.Select(static file => file.Path));
            sizes.Add(page.Rows.Count);
        }
        while (page.Number < page.TotalPages);

        return (paths, sizes, page);
    }
}
