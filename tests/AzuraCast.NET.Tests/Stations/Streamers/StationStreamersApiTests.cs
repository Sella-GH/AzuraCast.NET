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
using AzuraCast.Api.Stations.Streamers;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Streamers;

/// <summary>
/// The streamer area of a station: each method sends the request of its operation and reads the recorded answer.
/// </summary>
public sealed class StationStreamersApiTests
{
    private const string StreamerPath = "/api/station/1/streamer/9";

    [Fact]
    public async Task ListLoadsTheStreamersOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamers");

        IReadOnlyList<AzuraCastStationStreamer> streamers = await recorded.Client.Station(1).Streamers.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(2, streamers.Count);
        Assert.Equal(1, Assert.Single(streamers, static streamer => string.Equals(streamer.StreamerUsername, "probe_dj", StringComparison.Ordinal)).Id);
        Assert.Equal(5, Assert.Single(streamers, static streamer => string.Equals(streamer.StreamerUsername, "scheduled_dj", StringComparison.Ordinal)).Id);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/streamers");
    }

    [Fact]
    public async Task GetLoadsOneStreamerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer");

        AzuraCastStationStreamer streamer = await recorded.Client.Station(1).Streamers.GetAsync(9, TestContext.Current.CancellationToken);

        Assert.Equal(9, streamer.Id);
        Assert.Equal("rw88_dj", streamer.StreamerUsername);
        CallAssert.Sent(recorded, HttpMethod.Get, StreamerPath);
    }

    [Fact]
    public async Task CreateSendsTheRequestAndReturnsTheCreatedStreamerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-create");
        AzuraCastStationStreamerCreateRequest request = new()
        {
            StreamerUsername = "rw88_dj_created",
            StreamerPassword = "rw88-fake-password",
            DisplayName = "rw88 DJ created",
            Comments = "A streamer that the test creates."
        };

        AzuraCastStationStreamer streamer = await recorded.Client.Station(1).Streamers.CreateAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(10, streamer.Id);
        Assert.Equal("rw88_dj_created", streamer.StreamerUsername);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/streamers");
        Assert.Equal("""{"streamer_username":"rw88_dj_created","streamer_password":"rw88-fake-password","display_name":"rw88 DJ created","comments":"A streamer that the test creates."}""", sent.Body);
    }

    [Fact]
    public async Task CreateThrowsValidationForAStreamerWithoutAUserNameAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-validation");
        AzuraCastStationStreamerCreateRequest request = new() { StreamerUsername = string.Empty, StreamerPassword = "rw88-fake-password" };

        AzuraCastValidationException exception = await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await recorded.Client.Station(1).Streamers.CreateAsync(request, TestContext.Current.CancellationToken));

        Assert.Contains("streamer_username", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UpdateSendsOnlyTheSetPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-update");
        AzuraCastStationStreamerUpdateRequest request = new() { DisplayName = "rw88 DJ renamed", Comments = "The renamed streamer of the test.", IsActive = true };

        await recorded.Client.Station(1).Streamers.UpdateAsync(9, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, StreamerPath);
        Assert.Equal("""{"display_name":"rw88 DJ renamed","comments":"The renamed streamer of the test.","is_active":true}""", sent.Body);
    }

    [Fact]
    public async Task DeleteDeletesOneStreamerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-delete");

        await recorded.Client.Station(1).Streamers.DeleteAsync(10, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/streamer/10");
    }

    [Fact]
    public async Task UploadArtSendsTheImageAsAMultipartFilePartAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-art-upload");
        await using MemoryStream image = new(Encoding.UTF8.GetBytes("image bytes"));

        await recorded.Client.Station(1).Streamers.UploadArtAsync(9, image, "art.png", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, StreamerPath + "/art");
        CallAssert.AssertMultipartFile(sent, "art.png", "image bytes");
        Assert.True(image.CanRead);
    }

    [Fact]
    public async Task DeleteArtRemovesTheArtOfAStreamerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-art-delete");

        await recorded.Client.Station(1).Streamers.DeleteArtAsync(9, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, StreamerPath + "/art");
    }

    [Fact]
    public async Task ListAllBroadcastsLoadsTheBroadcastsOfEveryStreamerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamers-broadcasts");

        IReadOnlyList<AzuraCastStationStreamerBroadcast> broadcasts = await recorded.Client.Station(1).Streamers.ListAllBroadcastsAsync(TestContext.Current.CancellationToken);

        Assert.NotEmpty(broadcasts);
        Assert.All(broadcasts, static broadcast => Assert.Equal("probe_dj", broadcast.Streamer?.StreamerUsername));
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/streamers/broadcasts");
    }

    [Fact]
    public async Task ListBroadcastsLoadsTheBroadcastsOfOneStreamerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-1-broadcasts");

        IReadOnlyList<AzuraCastStationStreamerBroadcast> broadcasts = await recorded.Client.Station(1).Streamers.ListBroadcastsAsync(1, TestContext.Current.CancellationToken);

        Assert.Equal(12, broadcasts.Count);
        Assert.Equal(12, broadcasts[0].Id);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/streamer/1/broadcasts");
    }

    [Fact]
    public async Task DeleteBroadcastDeletesOneBroadcastAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-broadcast-delete");

        await recorded.Client.Station(1).Streamers.DeleteBroadcastAsync(9, 13, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, StreamerPath + "/broadcast/13");
    }

    [Fact]
    public async Task ListBroadcastsLoadsTheBroadcastThatTheStreamerOfTheRecordingStationMadeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-broadcasts");

        IReadOnlyList<AzuraCastStationStreamerBroadcast> broadcasts = await recorded.Client.Station(1).Streamers.ListBroadcastsAsync(9, TestContext.Current.CancellationToken);

        AzuraCastStationStreamerBroadcast broadcast = Assert.Single(broadcasts);
        Assert.Equal(13, broadcast.Id);
        Assert.NotNull(broadcast.TimestampEnd);
        CallAssert.Sent(recorded, HttpMethod.Get, StreamerPath + "/broadcasts");
    }

    [Fact]
    public async Task DownloadBroadcastReturnsTheRecordingAsAStreamAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedFixture.Create("GET", "/api/station/1/streamer/1/broadcast/4/download", 200, RecordedKit.AudioType, "recorded broadcast")]);

        await using AzuraCastDownload download = await recorded.Client.Station(1).Streamers.DownloadBroadcastAsync(1, 4, TestContext.Current.CancellationToken);

        Assert.Equal("recorded broadcast", await StreamText.ReadAsync(download.Stream));
        Assert.Equal(RecordedKit.AudioType, download.ContentType);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/streamer/1/broadcast/4/download");
    }

    [Fact]
    public async Task RunBroadcastsBatchSendsTheActionAndReturnsTheResultAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamer-broadcasts-batch");
        AzuraCastStreamerBroadcastBatchRequest request = new() { Do = "delete", Rows = [999999] };

        AzuraCastGenericBatchResult result = await recorded.Client.Station(1).Streamers.RunBroadcastsBatchAsync(9, request, TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        Assert.Empty(result.Errors);
        Assert.Empty(result.Records);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, StreamerPath + "/broadcasts/batch");
        Assert.Equal("""{"do":"delete","rows":[999999]}""", sent.Body);
    }

    [Fact]
    public async Task ABroadcastsBatchThatAnswers200WithSuccessFalseThrowsWithTheReasonsAsync()
    {
        const string Failed = """{"success":false,"errors":["Broadcast 4: not found"],"records":[]}""";
        using RecordedAzuraCastClient recorded = new([RecordedFixture.Create("POST", StreamerPath + "/broadcasts/batch", 200, MediaTypeNames.Application.Json, Failed)]);
        AzuraCastStreamerBroadcastBatchRequest request = new() { Do = "delete", Rows = [4] };

        AzuraCastApiException exception = await Assert.ThrowsAsync<AzuraCastApiException>(async () => await recorded.Client.Station(1).Streamers.RunBroadcastsBatchAsync(9, request, TestContext.Current.CancellationToken));

        Assert.Contains("Broadcast 4: not found", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ListScheduleLoadsTheCalendarEventsOfTheStreamersAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamers-schedule");

        IReadOnlyList<AzuraCastStationScheduleStreamerEvent> events = await recorded.Client.Station(1).Streamers.ListScheduleAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.NotEmpty(events);
        Assert.All(events, static scheduled =>
        {
            Assert.Equal("scheduled_dj", scheduled.StreamerUsername);
            Assert.EndsWith("T09:00:00+00:00", scheduled.Start, StringComparison.Ordinal);
        });
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/streamers/schedule");
    }

    [Fact]
    public async Task ListScheduleSendsTheRangeInUtcAndReadsTheEventsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamers-schedule-range");
        AzuraCastStationStreamersListScheduleQuery query = new()
        {
            Start = new DateTimeOffset(2026, 12, 14, 2, 0, 0, TimeSpan.FromHours(2)),
            End = new DateTimeOffset(2026, 12, 21, 0, 0, 0, TimeSpan.Zero)
        };

        IReadOnlyList<AzuraCastStationScheduleStreamerEvent> events = await recorded.Client.Station(1).Streamers.ListScheduleAsync(query, TestContext.Current.CancellationToken);

        Assert.NotEmpty(events);
        Assert.All(events, static scheduled => Assert.Equal("scheduled_dj", scheduled.StreamerUsername));
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/streamers/schedule?start=2026-12-14T00%3A00%3A00.0000000Z&end=2026-12-21T00%3A00%3A00.0000000Z");
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsMissingAsync("station-1-streamer-not-found", async client => await client.Station(1).Streamers.GetAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-99999-put-not-found", async client => await client.Station(1).Streamers.UpdateAsync(99999, new AzuraCastStationStreamerUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-99999-delete-not-found", async client => await client.Station(1).Streamers.DeleteAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-99999-art-post-not-found", async client => await client.Station(1).Streamers.UploadArtAsync(99999, content, "art.png", cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-99999-art-delete-not-found", async client => await client.Station(1).Streamers.DeleteArtAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-99999-broadcasts-get-not-found", async client => await client.Station(1).Streamers.ListBroadcastsAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-2-broadcast-99999-delete-not-found", async client => await client.Station(1).Streamers.DeleteBroadcastAsync(2, 99999, token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-2-broadcast-99999-download-get-not-found", async client => await client.Station(1).Streamers.DownloadBroadcastAsync(2, 99999, token));
        await CallAssert.RejectsMissingAsync("station-1-streamer-99999-broadcasts-batch-post-not-found", async client => await client.Station(1).Streamers.RunBroadcastsBatchAsync(99999, new AzuraCastStreamerBroadcastBatchRequest(), token));
    }

    [Fact]
    public async Task AStationWithoutStreamersIsAStationUnsupportedExceptionAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsUnsupportedAsync("station-9-streamers-unsupported", async client => await client.Station(9).Streamers.ListAsync(cancellationToken: token));
        await CallAssert.RejectsUnsupportedAsync("station-9-streamer-2-unsupported", async client => await client.Station(9).Streamers.GetAsync(2, token));
        await CallAssert.RejectsUnsupportedAsync("station-9-streamers-create-unsupported", async client => await client.Station(9).Streamers.CreateAsync(new AzuraCastStationStreamerCreateRequest(), token));
        await CallAssert.RejectsUnsupportedAsync("station-9-streamers-broadcasts-unsupported", async client => await client.Station(9).Streamers.ListAllBroadcastsAsync(token));
        await CallAssert.RejectsUnsupportedAsync("station-9-streamers-schedule-unsupported", async client => await client.Station(9).Streamers.ListScheduleAsync(cancellationToken: token));
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-streamers-denied", static async client => await client.Station(1).Streamers.ListAsync(cancellationToken: TestContext.Current.CancellationToken));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task AFileNameThatIsNullEmptyOrWhiteSpaceIsRejectedWithoutSendingAsync(string? value)
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationStreamersApi streamers = recorded.Client.Station(1).Streamers;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await streamers.UploadArtAsync(2, content, fileName, cancellationToken: token));
    }

    [Fact]
    public async Task ABodyOrStreamThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationStreamersApi streamers = recorded.Client.Station(1).Streamers;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await streamers.CreateAsync(NullArgument.Of<AzuraCastStationStreamerCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await streamers.UpdateAsync(2, NullArgument.Of<AzuraCastStationStreamerUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await streamers.UploadArtAsync(2, NullArgument.Of<Stream>(), "art.png", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await streamers.RunBroadcastsBatchAsync(2, NullArgument.Of<AzuraCastStreamerBroadcastBatchRequest>(), token));
    }
}
