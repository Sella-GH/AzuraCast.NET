using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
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
    public async Task ListAllBroadcastsLoadsTheBroadcastsOfEveryStreamerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-streamers-broadcasts");

        IReadOnlyList<AzuraCastStationStreamerBroadcast> broadcasts = await recorded.Client.Station(1).Streamers.ListAllBroadcastsAsync(TestContext.Current.CancellationToken);

        Assert.NotEmpty(broadcasts);
        Assert.All(broadcasts, static broadcast => Assert.Equal("probe_dj", broadcast.Streamer?.StreamerUsername));
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/streamers/broadcasts");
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
