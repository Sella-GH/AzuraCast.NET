using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin;
using AzuraCast.Api.Admin.StorageLocations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Reports;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// Lists that a server searched, sorted and filtered, so the tests show that it reads the phrase, the sorting and the filters as the library writes them.
/// </summary>
public sealed class RecordedListQueryTests
{
    [Fact]
    public async Task ThePlayedRequestsAreSortedByTheTitleAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-requests-played");
        AzuraCastStationReportsListRequestsQuery query = new() { Type = AzuraCastStationReportSongRequestType.History, SortBy = AzuraCastSongSortField.Title, SortOrder = AzuraCastSortOrder.Descending };

        IReadOnlyList<AzuraCastStationReportSongRequest> requests = await recorded.Client.Station(1).Reports.ListRequestsAsync(query, TestContext.Current.CancellationToken);

        Assert.NotEmpty(requests);
        Assert.All(requests, static request => Assert.NotNull(request.PlayedAt));
        AssertDescending(requests.Select(static request => request.Track.Title));
    }

    [Fact]
    public async Task TheMediaFilesAreSearchedAndSortedByTheTitleAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-files-sorted");
        AzuraCastStationMediaListQuery query = new() { SearchPhrase = "ght", SortBy = AzuraCastStationMediaSortField.Title, SortOrder = AzuraCastSortOrder.Descending };

        IReadOnlyList<AzuraCastStationMedia> files = await recorded.Client.Station(1).Media.ListAsync(query, TestContext.Current.CancellationToken);

        Assert.Equal(["Quiet Harbour", "Morning Light", "Midnight Train"], files.Select(static file => file.Title), StringComparer.Ordinal);
    }

    [Fact]
    public async Task TheDirectoryEntriesAreSortedByTheSizeBehindTheDirectoriesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-entries-sorted");
        AzuraCastStationMediaListEntriesQuery query = new() { CurrentDirectory = string.Empty, SortBy = "size", SortOrder = AzuraCastSortOrder.Descending };

        IReadOnlyList<AzuraCastFileList> entries = await recorded.Client.Station(1).Media.ListEntriesAsync(query, TestContext.Current.CancellationToken);

        long[] sizes = [.. entries.SkipWhile(static entry => entry.Size is 0).Select(static entry => Assert.NotNull(entry.Size))];
        Assert.InRange(sizes.Length, 2, entries.Count - 1);
        Assert.Equal(sizes.OrderDescending(), sizes);
    }

    [Fact]
    public async Task ThePlaylistsAreFilteredAndSortedByTheNameAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlists-sorted");
        AzuraCastStationPlaylistsListQuery query = new() { Source = AzuraCastPlaylistSource.Songs, Type = AzuraCastPlaylistType.Standard, SortOrder = AzuraCastSortOrder.Descending };

        IReadOnlyList<AzuraCastStationPlaylist> playlists = await recorded.Client.Station(1).Playlists.ListAsync(query, TestContext.Current.CancellationToken);

        Assert.All(playlists, static playlist => Assert.Equal(AzuraCastPlaylistType.Standard, playlist.Type));
        Assert.Equal(["Morning show", "Evening mix", "default"], playlists.Select(static playlist => playlist.Name), StringComparer.Ordinal);
    }

    [Fact]
    public async Task TheStorageLocationsAreFilteredByTheTypeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-storage-locations-media");
        AzuraCastAdminStorageLocationsListQuery query = new() { Type = AzuraCastStorageLocationType.StationMedia };

        IReadOnlyList<AzuraCastStorageLocation> locations = await recorded.Client.Admin.StorageLocations.ListAsync(query, TestContext.Current.CancellationToken);

        Assert.NotEmpty(locations);
        Assert.All(locations, static location => Assert.Equal(AzuraCastStorageLocationType.StationMedia, location.Type));
    }

    [Fact]
    public async Task APageOfTheAuditLogHoldsTheActionsThatMatchTheSearchAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-auditlog-range");
        AzuraCastPageRequest request = new() { Size = 5 };
        AzuraCastAdminListAuditLogQuery query = new()
        {
            Start = new DateTimeOffset(2026, 12, 14, 0, 0, 0, TimeSpan.Zero),
            End = new DateTimeOffset(2026, 12, 21, 0, 0, 0, TimeSpan.Zero),
            SearchPhrase = "rw88"
        };

        AzuraCastPage<AzuraCastAuditLog> page = await recorded.Client.Admin.ListAuditLogPageAsync(request, query, TestContext.Current.CancellationToken);

        Assert.NotEmpty(page.Rows);
        Assert.All(page.Rows, static action => Assert.Contains("rw88", $"{action.User} {action.Identifier} {action.Target}", StringComparison.Ordinal));
    }

    [Fact]
    public async Task APageOfTheHistoryHoldsTheSongsThatMatchTheSearchAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-reports-history-search");
        AzuraCastPageRequest request = new() { Size = 5 };
        AzuraCastStationReportsListHistoryQuery query = new() { SearchPhrase = "rock" };

        AzuraCastPage<AzuraCastDetailedSongHistory> page = await recorded.Client.Station(1).Reports.ListHistoryPageAsync(request, query, TestContext.Current.CancellationToken);

        Assert.Equal(5, page.Rows.Count);
        Assert.All(page.Rows, static row => Assert.Contains("rock", row.Song.Text, StringComparison.OrdinalIgnoreCase));
    }

    private static void AssertDescending(IEnumerable<string?> texts)
    {
        string?[] sorted = [.. texts];
        Assert.Equal(sorted.OrderDescending(StringComparer.OrdinalIgnoreCase), sorted, StringComparer.Ordinal);
    }
}
