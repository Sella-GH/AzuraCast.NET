using System;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.Api.Admin;
using AzuraCast.Api.Admin.Roles;
using AzuraCast.Api.Admin.Stations;
using AzuraCast.Api.Admin.StorageLocations;
using AzuraCast.Api.Admin.Users;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Public.Stations;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.MountPoints;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Podcasts;
using AzuraCast.Api.Stations.Queue;
using AzuraCast.Api.Stations.RemoteRelays;
using AzuraCast.Api.Stations.Reports;
using AzuraCast.Api.Stations.Streamers;
using AzuraCast.Api.Stations.Webhooks;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The search, the sorting and the filters of every list that has them, sent by the method for the whole list and by the one for a page.
/// </summary>
public sealed class ListQueryTests
{
    private const string PageMark = "{page}";
    private const string SentPage = "per_page=50&page=2&";
    private const string Ascending = "&sortOrder=asc";
    private const string Descending = "&sortOrder=desc";
    private const string Search = "searchPhrase=quiet%20harbour";
    private const string SentRange = "start=2026-10-01T00%3A00%3A00.0000000Z&end=2026-10-31T23%3A59%3A00.0000000Z";
    private const string Phrase = "quiet harbour";

    private static readonly DateTimeOffset Start = new(2026, 10, 1, 2, 0, 0, TimeSpan.FromHours(2));
    private static readonly DateTimeOffset End = new(2026, 10, 31, 23, 59, 0, TimeSpan.Zero);
    private static readonly AzuraCastAccountListDashboardStationsQuery Dashboard = new() { SearchPhrase = Phrase, SortBy = AzuraCastDashboardStationSortField.NowPlaying, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastAdminListAuditLogQuery AuditLog = new() { Start = Start, End = End, SearchPhrase = Phrase };
    private static readonly AzuraCastAdminRolesListQuery Roles = new() { SearchPhrase = Phrase, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastAdminStationsListQuery Stations = new() { SearchPhrase = Phrase, SortOrder = AzuraCastSortOrder.Ascending };
    private static readonly AzuraCastAdminStorageLocationsListQuery StorageLocations = new() { Type = AzuraCastStorageLocationType.StationRecordings };
    private static readonly AzuraCastAdminUsersListQuery Users = new() { SearchPhrase = Phrase, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastPublicStationsListRequestableSongsQuery RequestableSongs = new() { SearchPhrase = Phrase, SortBy = AzuraCastSongSortField.Genre, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastPublicStationsListOnDemandQuery OnDemand = new() { SearchPhrase = Phrase, SortBy = AzuraCastSongSortField.Artist, SortOrder = AzuraCastSortOrder.Ascending };
    private static readonly AzuraCastPublicStationsListPodcastsQuery PublicPodcasts = new() { SearchPhrase = Phrase };
    private static readonly AzuraCastPublicStationsListPodcastEpisodesQuery PublicEpisodes = new() { SearchPhrase = Phrase };
    private static readonly AzuraCastStationMediaListQuery Media = new() { SearchPhrase = Phrase, SortBy = AzuraCastStationMediaSortField.Mtime, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastStationMediaListEntriesQuery Entries = new() { CurrentDirectory = "Jingles", SearchPhrase = Phrase, SortBy = "media.custom_fields[mood]", SortOrder = AzuraCastSortOrder.Descending, FlushCache = true };
    private static readonly AzuraCastStationMountPointsListQuery MountPoints = new() { SearchPhrase = Phrase, SortBy = AzuraCastStationMountSortField.EnableAutodj, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastStationPlaylistsListQuery Playlists = new() { Source = AzuraCastPlaylistSource.RemoteUrl, Type = AzuraCastPlaylistType.OncePerXSongs, Order = AzuraCastPlaylistOrder.Shuffle, SearchPhrase = Phrase, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastStationPodcastsListQuery Podcasts = new() { SearchPhrase = Phrase };
    private static readonly AzuraCastStationPodcastsListEpisodesQuery Episodes = new() { SearchPhrase = Phrase, SortOrder = AzuraCastSortOrder.Ascending };
    private static readonly AzuraCastStationQueueListQuery Queue = new() { SearchPhrase = Phrase };
    private static readonly AzuraCastStationRemoteRelaysListQuery RemoteRelays = new() { SearchPhrase = Phrase, SortBy = AzuraCastStationMountSortField.DisplayName, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastStationReportsListHistoryQuery History = new() { Start = Start, End = End, SearchPhrase = Phrase };
    private static readonly AzuraCastStationReportsListRequestsQuery Requests = new() { Type = AzuraCastStationReportSongRequestType.History, SearchPhrase = Phrase, SortBy = AzuraCastSongSortField.Title, SortOrder = AzuraCastSortOrder.Ascending };
    private static readonly AzuraCastStationStreamersListQuery Streamers = new() { SearchPhrase = Phrase, SortBy = AzuraCastStationStreamerSortField.StreamerUsername, SortOrder = AzuraCastSortOrder.Descending };
    private static readonly AzuraCastStationWebhooksListQuery Webhooks = new() { SearchPhrase = Phrase, SortOrder = AzuraCastSortOrder.Descending };

    /// <summary>
    /// The path of a list with every parameter of it, where <c language="text">{page}</c> marks the place of the page, and the calls of both methods with the same query.
    /// </summary>
    public static TheoryData<string, Func<IAzuraCastClient, Task>, Func<IAzuraCastClient, AzuraCastPageRequest, Task>> Lists
        => new()
        {
            { $"/api/frontend/dashboard/stations?{PageMark}{Search}&sort=now_playing{Descending}", static async client => await client.Account.ListDashboardStationsAsync(Dashboard, TestContext.Current.CancellationToken), static async (client, page) => await client.Account.ListDashboardStationsPageAsync(page, Dashboard, TestContext.Current.CancellationToken) },
            { $"/api/admin/auditlog?{PageMark}{SentRange}&{Search}", static async client => await client.Admin.ListAuditLogAsync(AuditLog, TestContext.Current.CancellationToken), static async (client, page) => await client.Admin.ListAuditLogPageAsync(page, AuditLog, TestContext.Current.CancellationToken) },
            { $"/api/admin/roles?{PageMark}{Search}&sort=name{Descending}", static async client => await client.Admin.Roles.ListAsync(Roles, TestContext.Current.CancellationToken), static async (client, page) => await client.Admin.Roles.ListPageAsync(page, Roles, TestContext.Current.CancellationToken) },
            { $"/api/admin/stations?{PageMark}{Search}&sort=name{Ascending}", static async client => await client.Admin.Stations.ListAsync(Stations, TestContext.Current.CancellationToken), static async (client, page) => await client.Admin.Stations.ListPageAsync(page, Stations, TestContext.Current.CancellationToken) },
            { $"/api/admin/storage_locations?{PageMark}type=station_recordings", static async client => await client.Admin.StorageLocations.ListAsync(StorageLocations, TestContext.Current.CancellationToken), static async (client, page) => await client.Admin.StorageLocations.ListPageAsync(page, StorageLocations, TestContext.Current.CancellationToken) },
            { $"/api/admin/users?{PageMark}{Search}&sort=name{Descending}", static async client => await client.Admin.Users.ListAsync(Users, TestContext.Current.CancellationToken), static async (client, page) => await client.Admin.Users.ListPageAsync(page, Users, TestContext.Current.CancellationToken) },
            { $"/api/station/1/requests?{PageMark}{Search}&sort=genre{Descending}", static async client => await client.Public.Stations.ListRequestableSongsAsync(1, RequestableSongs, TestContext.Current.CancellationToken), static async (client, page) => await client.Public.Stations.ListRequestableSongsPageAsync(1, page, RequestableSongs, TestContext.Current.CancellationToken) },
            { $"/api/station/1/ondemand?{PageMark}{Search}&sort=artist{Ascending}", static async client => await client.Public.Stations.ListOnDemandAsync(1, OnDemand, TestContext.Current.CancellationToken), static async (client, page) => await client.Public.Stations.ListOnDemandPageAsync(1, page, OnDemand, TestContext.Current.CancellationToken) },
            { $"/api/station/1/public/podcasts?{PageMark}{Search}", static async client => await client.Public.Stations.ListPodcastsAsync(1, PublicPodcasts, TestContext.Current.CancellationToken), static async (client, page) => await client.Public.Stations.ListPodcastsPageAsync(1, page, PublicPodcasts, TestContext.Current.CancellationToken) },
            { $"/api/station/1/public/podcast/{RecordedKit.PodcastId}/episodes?{PageMark}{Search}", static async client => await client.Public.Stations.ListPodcastEpisodesAsync(1, RecordedKit.PodcastId, PublicEpisodes, TestContext.Current.CancellationToken), static async (client, page) => await client.Public.Stations.ListPodcastEpisodesPageAsync(1, RecordedKit.PodcastId, page, PublicEpisodes, TestContext.Current.CancellationToken) },
            { $"/api/station/1/files?{PageMark}{Search}&sort=mtime{Descending}", static async client => await client.Station(1).Media.ListAsync(Media, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Media.ListPageAsync(page, Media, TestContext.Current.CancellationToken) },
            { $"/api/station/1/files/list?currentDirectory=Jingles&{Search}&flushCache=true&{PageMark}sort=media.custom_fields%5Bmood%5D{Descending}", static async client => await client.Station(1).Media.ListEntriesAsync(Entries, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Media.ListEntriesPageAsync(page, Entries, TestContext.Current.CancellationToken) },
            { $"/api/station/1/mounts?{PageMark}{Search}&sort=enable_autodj{Descending}", static async client => await client.Station(1).MountPoints.ListAsync(MountPoints, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).MountPoints.ListPageAsync(page, MountPoints, TestContext.Current.CancellationToken) },
            { $"/api/station/1/playlists?filter%5Bsource%5D=remote_url&filter%5Btype%5D=once_per_x_songs&filter%5Border%5D=shuffle&{PageMark}{Search}&sort=name{Descending}", static async client => await client.Station(1).Playlists.ListAsync(Playlists, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Playlists.ListPageAsync(page, Playlists, TestContext.Current.CancellationToken) },
            { $"/api/station/1/podcasts?{PageMark}{Search}", static async client => await client.Station(1).Podcasts.ListAsync(Podcasts, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Podcasts.ListPageAsync(page, Podcasts, TestContext.Current.CancellationToken) },
            { $"/api/station/1/podcast/{RecordedKit.PodcastId}/episodes?{PageMark}{Search}&sort=publish_at{Ascending}", static async client => await client.Station(1).Podcasts.ListEpisodesAsync(RecordedKit.PodcastId, Episodes, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Podcasts.ListEpisodesPageAsync(RecordedKit.PodcastId, page, Episodes, TestContext.Current.CancellationToken) },
            { $"/api/station/1/queue?{PageMark}{Search}", static async client => await client.Station(1).Queue.ListAsync(Queue, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Queue.ListPageAsync(page, Queue, TestContext.Current.CancellationToken) },
            { $"/api/station/1/remotes?{PageMark}{Search}&sort=display_name{Descending}", static async client => await client.Station(1).RemoteRelays.ListAsync(RemoteRelays, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).RemoteRelays.ListPageAsync(page, RemoteRelays, TestContext.Current.CancellationToken) },
            { $"/api/station/1/history?{SentRange}&{PageMark}{Search}", static async client => await client.Station(1).Reports.ListHistoryAsync(History, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Reports.ListHistoryPageAsync(page, History, TestContext.Current.CancellationToken) },
            { $"/api/station/1/reports/requests?{PageMark}type=history&{Search}&sort=title{Ascending}", static async client => await client.Station(1).Reports.ListRequestsAsync(Requests, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Reports.ListRequestsPageAsync(page, Requests, TestContext.Current.CancellationToken) },
            { $"/api/station/1/streamers?{PageMark}{Search}&sort=streamer_username{Descending}", static async client => await client.Station(1).Streamers.ListAsync(Streamers, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Streamers.ListPageAsync(page, Streamers, TestContext.Current.CancellationToken) },
            { $"/api/station/1/webhooks?{PageMark}{Search}&sort=name{Descending}", static async client => await client.Station(1).Webhooks.ListAsync(Webhooks, TestContext.Current.CancellationToken), static async (client, page) => await client.Station(1).Webhooks.ListPageAsync(page, Webhooks, TestContext.Current.CancellationToken) }
        };

    /// <summary>
    /// The lists and the reports of a range, whose end the server needs a start for.
    /// </summary>
    public static TheoryData<string, Func<IAzuraCastClient, Task>> EndsWithoutAStart
    {
        get
        {
            AzuraCastPageRequest page = new() { Size = 50 };
            AzuraCastAdminListAuditLogQuery auditLog = new() { End = End };
            AzuraCastStationReportsListHistoryQuery history = new() { End = End };
            AzuraCastStationPlaylistsListScheduleQuery schedule = new() { End = End };
            AzuraCastStationStreamersListScheduleQuery streamerSchedule = new() { End = End };
            AzuraCastPublicStationsListScheduleQuery publicSchedule = new() { End = End };
            AzuraCastStationReportsListListenersQuery listeners = new() { End = End };
            AzuraCastStationReportsOverviewQuery overview = new() { End = End };

            return new()
            {
                { "audit log", async client => await client.Admin.ListAuditLogAsync(auditLog, TestContext.Current.CancellationToken) },
                { "page of the audit log", async client => await client.Admin.ListAuditLogPageAsync(page, auditLog, TestContext.Current.CancellationToken) },
                { "history", async client => await client.Station(1).Reports.ListHistoryAsync(history, TestContext.Current.CancellationToken) },
                { "page of the history", async client => await client.Station(1).Reports.ListHistoryPageAsync(page, history, TestContext.Current.CancellationToken) },
                { "playlist schedule", async client => await client.Station(1).Playlists.ListScheduleAsync(schedule, TestContext.Current.CancellationToken) },
                { "streamer schedule", async client => await client.Station(1).Streamers.ListScheduleAsync(streamerSchedule, TestContext.Current.CancellationToken) },
                { "public schedule", async client => await client.Public.Stations.ListScheduleAsync(1, publicSchedule, TestContext.Current.CancellationToken) },
                { "listeners", async client => await client.Station(1).Reports.ListListenersAsync(listeners, TestContext.Current.CancellationToken) },
                { "charts", async client => await client.Station(1).Reports.GetChartsAsync(overview, TestContext.Current.CancellationToken) },
                { "best and worst", async client => await client.Station(1).Reports.GetBestAndWorstAsync(overview, TestContext.Current.CancellationToken) },
                { "by browser", async client => await client.Station(1).Reports.GetByBrowserAsync(overview, TestContext.Current.CancellationToken) },
                { "by client", async client => await client.Station(1).Reports.GetByClientAsync(overview, TestContext.Current.CancellationToken) },
                { "by country", async client => await client.Station(1).Reports.GetByCountryAsync(overview, TestContext.Current.CancellationToken) },
                { "by listening time", async client => await client.Station(1).Reports.GetByListeningTimeAsync(overview, TestContext.Current.CancellationToken) },
                { "by stream", async client => await client.Station(1).Reports.GetByStreamAsync(overview, TestContext.Current.CancellationToken) }
            };
        }
    }

    [Fact]
    public void EveryPagedListWithAQueryIsCalledWithAllItsParameters()
    {
        string[] described = [.. RequestDescriptionList.Collect().Where(static description => description.Parameters.Any(static parameter => string.Equals(parameter.Name, AzuraCastParameterNames.PerPage, StringComparison.Ordinal))).Select(NamesOf).Where(static names => names.Length is > 0).Order(StringComparer.Ordinal)];
        string[] called = [.. Lists.Select(static row => NamesOf(row.Data.Item1)).Order(StringComparer.Ordinal)];

        Assert.Equal(22, called.Length);
        Assert.Equal(described, called);
    }

    [Theory]
    [MemberData(nameof(Lists))]
    public async Task TheWholeListSendsItsQueryAsync(string path, Func<IAzuraCastClient, Task> whole, Func<IAzuraCastClient, AzuraCastPageRequest, Task> page)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(whole);
        ArgumentNullException.ThrowIfNull(page);

        string sent = path.Replace(PageMark, string.Empty, StringComparison.Ordinal);
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", sent, MediaTypeNames.Application.Json, "[]");

        await whole(recorded.Client);

        CallAssert.Sent(recorded, HttpMethod.Get, sent);
    }

    [Theory]
    [MemberData(nameof(Lists))]
    public async Task APageSendsTheQueryOfTheWholeListAsync(string path, Func<IAzuraCastClient, Task> whole, Func<IAzuraCastClient, AzuraCastPageRequest, Task> page)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(whole);
        ArgumentNullException.ThrowIfNull(page);

        string sent = path.Replace(PageMark, SentPage, StringComparison.Ordinal);
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", sent, MediaTypeNames.Application.Json, """{"page":2,"per_page":50,"total":0,"total_pages":1,"links":{"first":"/1","previous":"/1","next":"/1","last":"/1"},"rows":[]}""");
        AzuraCastPageRequest request = new() { Number = 2, Size = 50 };

        await page(recorded.Client, request);

        CallAssert.Sent(recorded, HttpMethod.Get, sent);
    }

    [Fact]
    public async Task AnEmptyQuerySendsNoParameterAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", "/api/admin/users", MediaTypeNames.Application.Json, "[]");
        AzuraCastAdminUsersListQuery query = new();

        await recorded.Client.Admin.Users.ListAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/admin/users");
    }

    [Theory]
    [MemberData(nameof(EndsWithoutAStart))]
    public async Task AnEndWithoutAStartIsRefusedBeforeARequestIsSentAsync(string list, Func<IAzuraCastClient, Task> call)
    {
        ArgumentException.ThrowIfNullOrEmpty(list);
        ArgumentNullException.ThrowIfNull(call);

        using RecordedAzuraCastClient recorded = RecordedKit.Create([]);

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await call(recorded.Client));

        Assert.Equal("query", exception.ParamName);
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }

    private static string NamesOf(AzuraCastRequestDescription description)
        => string.Join(' ', description.Parameters.Where(static parameter => parameter.Location is AzuraCastParameterLocation.Query).Select(static parameter => parameter.Name).Where(static name => name is not (AzuraCastParameterNames.PerPage or AzuraCastParameterNames.Page)));

    private static string NamesOf(string path)
    {
        string query = path[(path.IndexOf('?', StringComparison.Ordinal) + 1)..].Replace(PageMark, string.Empty, StringComparison.Ordinal);
        return string.Join(' ', query.Split('&').Select(static pair => Uri.UnescapeDataString(pair.Split('=')[0])));
    }
}
