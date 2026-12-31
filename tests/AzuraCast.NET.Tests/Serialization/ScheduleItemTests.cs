using System.Text.Json;

using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Streamers;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The time windows of the schedules of the playlists and the streamers, in the answers and in the requests.
/// </summary>
public sealed class ScheduleItemTests
{
    private const string SentItem = """{"start_time":2200,"end_time":130,"days":[5,6],"loop_once":true,"prevent_requests":true,"reset_queue_at_start":true,"reset_queue_recursive":true,"play_only_via_groups":true,"id":7,"start_date":"2026-12-01","end_date":null}""";

    [Fact]
    public void AScheduleItemOfAStreamerWithAnEmptyEndDateIsRead()
    {
        const string Json = """{"id":1,"schedule_items":[{"start_time":2200,"end_time":130,"start_date":"2026-12-01","end_date":"","days":[5,6],"loop_once":true,"prevent_requests":true,"reset_queue_at_start":true,"reset_queue_recursive":true,"play_only_via_groups":false,"id":7}]}""";

        AzuraCastStationStreamer? streamer = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationStreamer);

        Assert.NotNull(streamer);
        AzuraCastStationSchedule item = Assert.Single(streamer.ScheduleItems);
        Assert.Equal("2026-12-01", item.StartDate);
        Assert.Equal(string.Empty, item.EndDate);
        Assert.Equal([AzuraCastDayOfWeek.Friday, AzuraCastDayOfWeek.Saturday], item.Days);
    }

    [Fact]
    public void TheScheduleItemsOfAPlaylistAreSentWithEveryPropertyThatWasSet()
    {
        AzuraCastStationPlaylistUpdateRequest request = new() { ScheduleItems = [CreateRequest()] };

        Assert.Equal($$"""{"schedule_items":[{{SentItem}}]}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationPlaylistUpdateRequest));
    }

    private static AzuraCastStationScheduleRequest CreateRequest()
    {
        return new()
        {
            Id = 7,
            StartTime = 2200,
            EndTime = 130,
            StartDate = "2026-12-01",
            EndDate = null,
            Days = [AzuraCastDayOfWeek.Friday, AzuraCastDayOfWeek.Saturday],
            LoopOnce = true,
            PreventRequests = true,
            ResetQueueAtStart = true,
            ResetQueueRecursive = true,
            PlayOnlyViaGroups = true
        };
    }
}
