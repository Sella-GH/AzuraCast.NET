using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Reports;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The call of the page method of every paged list, with the name of the fixture that holds the rows of its whole list.
/// </summary>
[SuppressMessage("Maintainability", "CA1506:Avoid excessive class coupling", Justification = "The table names the page method of every paged list, so its coupling grows with the API (2026-12-25).")]
internal static class PageMethodCases
{
    private static readonly AzuraCastStationPlaylistsListQuery SongPlaylists = new() { Source = AzuraCastPlaylistSource.Songs };
    private static readonly AzuraCastStationMediaListEntriesQuery Search = new() { CurrentDirectory = string.Empty, SearchPhrase = "rw88", FlushCache = true };

    private static readonly AzuraCastStationReportsListHistoryQuery Range = new()
    {
        Start = new DateTimeOffset(2026, 12, 11, 19, 0, 0, TimeSpan.Zero),
        End = new DateTimeOffset(2026, 12, 11, 19, 10, 0, TimeSpan.Zero)
    };

    /// <summary>
    /// The fixture of the whole list and the call of its page method, which returns the number of rows.
    /// </summary>
    public static TheoryData<string, Func<IAzuraCastClient, AzuraCastPageRequest, Task<int>>> PageCalls
        => new()
        {
            { "admin-relays", static async (client, page) => (await client.Admin.ListRelaysPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-stations", static async (client, page) => (await client.Admin.Stations.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-api-keys", static async (client, page) => (await client.Admin.ListApiKeysPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "account-passkeys", static async (client, page) => (await client.Account.ListPasskeysPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-auditlog", static async (client, page) => (await client.Admin.ListAuditLogPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-backups", static async (client, page) => (await client.Admin.Backups.ListPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-custom-fields", static async (client, page) => (await client.Admin.CustomFields.ListPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "dashboard-stations", static async (client, page) => (await client.Account.ListDashboardStationsPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-podcast-episodes", static async (client, page) => (await client.Station(1).Podcasts.ListEpisodesPageAsync(RecordedKit.PodcastId, page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-media-files", static async (client, page) => (await client.Station(1).Media.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-hls-streams", static async (client, page) => (await client.Station(1).HlsStreams.ListPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-login-tokens", static async (client, page) => (await client.Admin.Users.ListLoginTokensPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "account-api-keys", static async (client, page) => (await client.Account.ListApiKeysPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-playlists-filtered", static async (client, page) => (await client.Station(1).Playlists.ListPageAsync(page, SongPlaylists, TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-podcasts", static async (client, page) => (await client.Station(1).Podcasts.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-queue", static async (client, page) => (await client.Station(1).Queue.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-relays", static async (client, page) => (await client.Station(1).RemoteRelays.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-requests", static async (client, page) => (await client.PublicApi.Stations.ListRequestableSongsPageAsync(1, page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-roles", static async (client, page) => (await client.Admin.Roles.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-sftp-users", static async (client, page) => (await client.Station(1).SftpUsers.ListPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-streamers-broadcasts", static async (client, page) => (await client.Station(1).Streamers.ListAllBroadcastsPageAsync(page, TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-media-list-search", static async (client, page) => (await client.Station(1).Media.ListEntriesPageAsync(page, Search, TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-reports-history", static async (client, page) => (await client.Station(1).Reports.ListHistoryPageAsync(page, Range, TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-mounts", static async (client, page) => (await client.Station(1).MountPoints.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-ondemand", static async (client, page) => (await client.PublicApi.Stations.ListOnDemandPageAsync(1, page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-playlist-queue", static async (client, page) => (await client.Station(1).Playlists.ListQueuePageAsync(36, page, TestContext.Current.CancellationToken)).Rows.Count },
            { "public-podcast-episodes", static async (client, page) => (await client.PublicApi.Stations.ListPodcastEpisodesPageAsync(1, RecordedKit.PodcastId, page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "public-podcasts", static async (client, page) => (await client.PublicApi.Stations.ListPodcastsPageAsync(1, page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-reports-requests", static async (client, page) => (await client.Station(1).Reports.ListRequestsPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-streamer-1-broadcasts", static async (client, page) => (await client.Station(1).Streamers.ListBroadcastsPageAsync(1, page, TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-storage-locations", static async (client, page) => (await client.Admin.StorageLocations.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-streamers", static async (client, page) => (await client.Station(1).Streamers.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "admin-users", static async (client, page) => (await client.Admin.Users.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count },
            { "station-1-webhooks", static async (client, page) => (await client.Station(1).Webhooks.ListPageAsync(page, cancellationToken: TestContext.Current.CancellationToken)).Rows.Count }
        };
}
