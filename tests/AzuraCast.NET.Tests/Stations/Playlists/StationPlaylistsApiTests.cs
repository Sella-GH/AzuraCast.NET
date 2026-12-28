using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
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
    public async Task ListReadsEveryPlaylistAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlists");

        IReadOnlyList<AzuraCastStationPlaylist> playlists = await recorded.Client.Station(1).Playlists.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEmpty(playlists);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlists");
    }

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
    public async Task ListSendsTheFiltersWithTheKeysOfTheDocumentAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlists-filtered");
        AzuraCastStationPlaylistsListQuery query = new() { Source = AzuraCastPlaylistSource.Songs };

        IReadOnlyList<AzuraCastStationPlaylist> playlists = await recorded.Client.Station(1).Playlists.ListAsync(query, TestContext.Current.CancellationToken);

        Assert.NotEmpty(playlists);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlists?filter%5Bsource%5D=songs");
    }

    [Fact]
    public async Task GetReadsOnePlaylistAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist");

        AzuraCastStationPlaylist playlist = await recorded.Client.Station(1).Playlists.GetAsync(36, TestContext.Current.CancellationToken);

        Assert.Equal(36, playlist.Id);
        Assert.Equal("rw88-list", playlist.Name);
        Assert.Equal(AzuraCastPlaylistOrder.Shuffle, playlist.Order);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlist/36");
    }

    [Fact]
    public async Task CreateSendsTheSettingsAndReadsTheCreatedPlaylistAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-create");
        AzuraCastStationPlaylistCreateRequest request = new() { Name = "rw88-created", Order = AzuraCastPlaylistOrder.Shuffle };

        AzuraCastStationPlaylist playlist = await recorded.Client.Station(1).Playlists.CreateAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal("rw88-created", playlist.Name);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/playlists");
        Assert.Equal("""{"name":"rw88-created","order":"shuffle"}""", sent.Body);
    }

    [Fact]
    public async Task UpdateSendsOnlyTheChangedSettingsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-update");
        AzuraCastStationPlaylistUpdateRequest request = new() { Description = "rw88" };

        await recorded.Client.Station(1).Playlists.UpdateAsync(8, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/playlist/8");
        Assert.Equal("""{"description":"rw88"}""", sent.Body);
    }

    [Fact]
    public async Task DeleteCallsThePlaylistAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-delete");

        await recorded.Client.Station(1).Playlists.DeleteAsync(13, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/playlist/13");
    }

    [Fact]
    public async Task ClearCallsTheEmptyRouteAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-clear");

        await recorded.Client.Station(1).Playlists.ClearAsync(8, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/playlist/8/empty");
    }

    [Fact]
    public async Task ReshuffleIsAPutAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-reshuffle");

        await recorded.Client.Station(1).Playlists.ReshuffleAsync(36, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/playlist/36/reshuffle");
    }

    [Fact]
    public async Task ToggleIsAPutAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-toggle");

        await recorded.Client.Station(1).Playlists.ToggleAsync(8, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/playlist/8/toggle");
    }

    [Fact]
    public async Task CloneSendsTheNameAndThePartsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-clone");
        AzuraCastPlaylistCloneRequest request = new() { Name = "rw88-clone", Parts = [AzuraCastPlaylistClonePart.Media] };

        await recorded.Client.Station(1).Playlists.CloneAsync(36, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/playlist/36/clone");
        Assert.Equal("""{"name":"rw88-clone","clone":["media"]}""", sent.Body);
    }

    [Fact]
    public async Task GetApplyToReadsThePlaylistAndTheDirectoriesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-apply-to");

        AzuraCastStationPlaylistApplyTo applyTo = await recorded.Client.Station(1).Playlists.GetApplyToAsync(8, TestContext.Current.CancellationToken);

        Assert.Equal("rw88-extra", applyTo.Playlist.Name);
        Assert.Contains(applyTo.Directories, static directory => string.Equals(directory.Path, "rw88-dir", StringComparison.Ordinal));
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlist/8/apply-to");
    }

    [Fact]
    public async Task UpdateApplyToSendsTheDirectoriesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-apply-to-update");
        AzuraCastStationPlaylistApplyToUpdateRequest request = new() { CopyPlaylist = false, Directories = ["rw88-dir"] };

        await recorded.Client.Station(1).Playlists.UpdateApplyToAsync(8, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/playlist/8/apply-to");
        Assert.Equal("""{"copyPlaylist":false,"directories":["rw88-dir"]}""", sent.Body);
    }

    [Fact]
    public async Task ListOrderReadsTheItemsInTheirOrderAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-order");

        IReadOnlyList<AzuraCastStationPlaylistOrderItem> items = await recorded.Client.Station(1).Playlists.ListOrderAsync(8, TestContext.Current.CancellationToken);

        Assert.Equal([3, 4], [items[0].Id, items[1].Id]);
        Assert.Equal("rw88-dir/rw88-d.mp3", items[0].Media.Path);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlist/8/order");
    }

    [Fact]
    public async Task UpdateOrderSendsThePositionsAndReadsThemBackAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-order-update");
        Dictionary<string, long> orderValues = new(StringComparer.Ordinal) { ["3"] = 1, ["4"] = 2, ["5"] = 3 };
        AzuraCastStationPlaylistOrderUpdateRequest request = new() { Order = orderValues };

        IReadOnlyDictionary<string, long> order = await recorded.Client.Station(1).Playlists.UpdateOrderAsync(8, request, TestContext.Current.CancellationToken);

        Assert.Equal(3, order["5"]);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/playlist/8/order");
        Assert.Equal("""{"order":{"3":1,"4":2,"5":3}}""", sent.Body);
    }

    [Fact]
    public async Task UpdateMembersSendsTheMembersAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-members");
        AzuraCastStationPlaylistMemberRequest member = new() { Id = 8, Weight = 1 };
        AzuraCastStationPlaylistMembersUpdateRequest request = new() { Members = [member] };

        await recorded.Client.Station(1).Playlists.UpdateMembersAsync(12, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/playlist/12/members");
        Assert.Equal("""{"members":[{"id":8,"weight":1}]}""", sent.Body);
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
    public async Task ListQueueReadsTheQueuedItemsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-queue");

        IReadOnlyList<AzuraCastStationPlaylistQueue> queue = await recorded.Client.Station(1).Playlists.ListQueueAsync(36, TestContext.Current.CancellationToken);

        AzuraCastStationPlaylistQueue item = Assert.Single(queue, static queued => queued.SpmId is 6);
        Assert.Equal(18, item.MediaId);
        Assert.NotEmpty(item.Title);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlist/36/queue");
    }

    [Fact]
    public async Task ClearQueueCallsTheQueueAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-queue-clear");

        await recorded.Client.Station(1).Playlists.ClearQueueAsync(36, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/playlist/36/queue");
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
    public async Task ListScheduleWithoutARangeSendsNoQueryAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlists-schedule-all");

        IReadOnlyList<AzuraCastStationSchedulePlaylistEvent> events = await recorded.Client.Station(1).Playlists.ListScheduleAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEmpty(events);
        Assert.All(events, static scheduled =>
        {
            Assert.Equal(2, scheduled.Id);
            Assert.Equal("Morning show", scheduled.Title);
            Assert.Equal("/api/station/1/playlist/2", scheduled.EditUrl);
        });
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlists/schedule");
    }

    [Fact]
    public async Task ExportDownloadsThePlaylistInTheFormatAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-export-pls");

        await using AzuraCastDownload download = await recorded.Client.Station(1).Playlists.ExportAsync(36, "pls", TestContext.Current.CancellationToken);

        Assert.Equal("audio/x-scpls", download.ContentType);
        Assert.Contains("File1=rw88-a.mp3", await StreamText.ReadAsync(download.Stream), StringComparison.Ordinal);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlist/36/export/pls");
    }

    [Fact]
    public async Task ImportUploadsThePlaylistFileAndReadsTheMatchesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-import");
        await using MemoryStream content = new(Encoding.ASCII.GetBytes("[playlist]\nFile1=rw70-a.mp3\n"));

        AzuraCastStationPlaylistImportResult result = await recorded.Client.Station(1).Playlists.ImportAsync(36, content, "rw70.pls", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal("rw88-a.mp3", Assert.Single(result.ImportResults).Match);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/playlist/36/import");
        CallAssert.AssertMultipartFile(sent, "rw70.pls", partName: "playlist_file");
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task ExportConfigurationDownloadsTheJsonOfOnePlaylistAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-playlist-export-config");

        await using AzuraCastDownload download = await recorded.Client.Station(1).Playlists.ExportConfigurationAsync(36, TestContext.Current.CancellationToken);

        string json = await StreamText.ReadAsync(download.Stream);
        Assert.Contains("\"type\": \"playlist\"", json, StringComparison.Ordinal);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/playlist/36/export-config");
    }

    [Fact]
    public async Task ExportAllConfigurationsDownloadsTheJsonOfTheStationAsync()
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
    public async Task AMissingPlaylistIsANotFoundExceptionAsync()
        => await CallAssert.RejectsMissingAsync("station-1-playlist-not-found", static async client => await client.Station(1).Playlists.GetAsync(99999, TestContext.Current.CancellationToken));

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
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-playlists-denied", static async client => await client.Station(1).Playlists.ListAsync(cancellationToken: TestContext.Current.CancellationToken));

    [Fact]
    public async Task AFormatThatIsNullEmptyOrADotSegmentIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationPlaylistsApi playlists = recorded.Client.Station(1).Playlists;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsPathValueAsync(recorded, "format", async format => await playlists.ExportAsync(7, format, token));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task AFileNameThatIsNullEmptyOrWhiteSpaceIsRejectedWithoutSendingAsync(string? value)
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationPlaylistsApi playlists = recorded.Client.Station(1).Playlists;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await playlists.ImportAsync(7, content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await playlists.ImportConfigurationAsync(content, fileName, cancellationToken: token));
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
