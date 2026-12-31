using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Playlists;

/// <summary>
/// The playlist area of a station, called through the public client against recorded answers: the request that it sends and the value that it reads.
/// </summary>
public sealed class StationPlaylistsApiTests
{
    [Fact]
    public async Task ListAndGetSkipABackendOptionThatTheLibraryDoesNotKnowAsync()
    {
        const string Playlist = """{"id":1,"backend_options":["interrupt","nothing","merge"]}""";
        using RecordedAzuraCastClient recorded = new
        (
            [
                RecordedFixture.Create("GET", "/api/station/1/playlists", 200, MediaTypeNames.Application.Json, $$"""[{{Playlist}},{"id":2,"backend_options":[""]}]"""),
                RecordedFixture.Create("GET", "/api/station/1/playlist/1", 200, MediaTypeNames.Application.Json, Playlist)
            ]
        );
        IAzuraCastStationPlaylistsApi api = recorded.Client.Station(1).Playlists;

        IReadOnlyList<AzuraCastStationPlaylist> listed = await api.ListAsync(cancellationToken: TestContext.Current.CancellationToken);
        AzuraCastStationPlaylist read = await api.GetAsync(1, TestContext.Current.CancellationToken);

        Assert.Equal([AzuraCastPlaylistBackendOption.Interrupt, AzuraCastPlaylistBackendOption.Merge], listed[0].BackendOptions);
        Assert.Empty(listed[1].BackendOptions);
        Assert.Equal([AzuraCastPlaylistBackendOption.Interrupt, AzuraCastPlaylistBackendOption.Merge], read.BackendOptions);
    }

    [Fact]
    public async Task TheNormalCaseWorksAndCreateSendsTheSettingsAndReadsThePlaylistAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-create");
        AzuraCastStationPlaylistCreateRequest request = new() { Name = "rw88-created", Order = AzuraCastPlaylistOrder.Shuffle };

        AzuraCastStationPlaylist playlist = await recorded.Client.Station(1).Playlists.CreateAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal("rw88-created", playlist.Name);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/playlists");
        Assert.Equal("""{"name":"rw88-created","order":"shuffle"}""", sent.Body);
    }

    [Fact]
    public async Task UpdateMembersThrowsWhenTheAnswerSaysSuccessFalseAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("PUT", "/api/station/1/playlist/12/members", MediaTypeNames.Application.Json, """{"success":false}""");
        AzuraCastStationPlaylistMembersUpdateRequest request = new() { Members = [] };

        AzuraCastApiException exception = await Assert.ThrowsAsync<AzuraCastApiException>(async () => await recorded.Client.Station(1).Playlists.UpdateMembersAsync(12, request, TestContext.Current.CancellationToken));

        Assert.Equal("/api/station/1/playlist/12/members", exception.RequestPath);
    }

    [Fact]
    public async Task ListScheduleSendsTheRangeInUtcAndReadsTheEventsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlists-schedule");
        AzuraCastStationPlaylistsListScheduleQuery query = new()
        {
            Start = new DateTimeOffset(2026, 12, 14, 2, 0, 0, TimeSpan.FromHours(2)),
            End = new DateTimeOffset(2026, 12, 21, 0, 0, 0, TimeSpan.Zero)
        };

        IReadOnlyList<AzuraCastStationSchedulePlaylistEvent> events = await recorded.Client.Station(1).Playlists.ListScheduleAsync(query, TestContext.Current.CancellationToken);

        Assert.NotEmpty(events);
        Assert.All(events, static scheduled => Assert.Equal("Morning show", scheduled.Title));
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlists/schedule?start=2026-12-14T00%3A00%3A00.0000000Z&end=2026-12-21T00%3A00%3A00.0000000Z");
    }

    [Fact]
    public async Task TheNormalCaseWorksAndTheExportDownloadsTheJsonOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlists-export-config");

        await using AzuraCastDownload download = await recorded.Client.Station(1).Playlists.ExportAllConfigurationsAsync(TestContext.Current.CancellationToken);

        Assert.Contains("\"type\": \"station\"", await StreamText.ReadAsync(download.Stream), StringComparison.Ordinal);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlists/export-config");
    }

    [Fact]
    public async Task ImportConfigurationUploadsTheJsonWithThePrefixAndReadsTheCountsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlists-import-config");
        await using MemoryStream content = new(Encoding.ASCII.GetBytes("""{"schema_version":1}"""));

        AzuraCastPlaylistConfigurationImportResult result = await recorded.Client.Station(1).Playlists.ImportConfigurationAsync(content, "rw70-config.json", "rw70-imp-", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(1, result.PlaylistsCreated);
        Assert.Equal(0, result.MembersCreated);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/playlists/import-config");
        CallAssert.AssertMultipartFile(sent, "rw70-config.json", partName: "config_file");
        Assert.Contains("name=name_prefix", sent.Body, StringComparison.Ordinal);
        Assert.Contains("rw70-imp-", sent.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionOfEveryMethodThatNamesAPlaylistAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();
        AzuraCastStationPlaylistApplyToUpdateRequest applyTo = new() { Directories = [] };
        AzuraCastStationPlaylistOrderUpdateRequest order = new() { Order = new Dictionary<string, long>(StringComparer.Ordinal) };
        AzuraCastStationPlaylistMembersUpdateRequest members = new() { Members = [] };

        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-put-not-found", async client => await client.Station(1).Playlists.UpdateAsync(99999, new AzuraCastStationPlaylistUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-delete-not-found", async client => await client.Station(1).Playlists.DeleteAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-empty-delete-not-found", async client => await client.Station(1).Playlists.ClearAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-reshuffle-put-not-found", async client => await client.Station(1).Playlists.ReshuffleAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-toggle-put-not-found", async client => await client.Station(1).Playlists.ToggleAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-clone-post-not-found", async client => await client.Station(1).Playlists.CloneAsync(99999, new AzuraCastPlaylistCloneRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-apply-to-get-not-found", async client => await client.Station(1).Playlists.GetApplyToAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-apply-to-put-not-found", async client => await client.Station(1).Playlists.UpdateApplyToAsync(99999, applyTo, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-order-get-not-found", async client => await client.Station(1).Playlists.ListOrderAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-order-put-not-found", async client => await client.Station(1).Playlists.UpdateOrderAsync(99999, order, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-members-put-not-found", async client => await client.Station(1).Playlists.UpdateMembersAsync(99999, members, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-queue-get-not-found", async client => await client.Station(1).Playlists.ListQueueAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-queue-delete-not-found", async client => await client.Station(1).Playlists.ClearQueueAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-export-pls-get-not-found", async client => await client.Station(1).Playlists.ExportAsync(99999, "pls", token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-import-post-not-found", async client => await client.Station(1).Playlists.ImportAsync(99999, content, "list.pls", cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-playlist-99999-export-config-get-not-found", async client => await client.Station(1).Playlists.ExportConfigurationAsync(99999, token));
    }

    [Fact]
    public async Task ABodyOrStreamThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationPlaylistsApi playlists = recorded.Client.Station(1).Playlists;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await playlists.CreateAsync(NullArgument.Of<AzuraCastStationPlaylistCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await playlists.UpdateAsync(7, NullArgument.Of<AzuraCastStationPlaylistUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await playlists.CloneAsync(7, NullArgument.Of<AzuraCastPlaylistCloneRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await playlists.UpdateApplyToAsync(7, NullArgument.Of<AzuraCastStationPlaylistApplyToUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await playlists.UpdateOrderAsync(7, NullArgument.Of<AzuraCastStationPlaylistOrderUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await playlists.UpdateMembersAsync(7, NullArgument.Of<AzuraCastStationPlaylistMembersUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await playlists.ImportAsync(7, NullArgument.Of<Stream>(), "list.pls", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await playlists.ImportConfigurationAsync(NullArgument.Of<Stream>(), "config.json", cancellationToken: token));
    }
}
