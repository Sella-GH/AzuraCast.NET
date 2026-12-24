using System.Text.Json;
using System.Text.Json.Nodes;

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
    /// <summary>
    /// An item whose values all differ from the default of their property, so a property that is not read shows.
    /// </summary>
    private const string Item = """{"start_time":2200,"end_time":130,"start_date":"2026-12-01","end_date":"","days":[5,6],"loop_once":true,"prevent_requests":true,"reset_queue_at_start":true,"reset_queue_recursive":true,"play_only_via_groups":true,"id":7}""";
    private const string SentItem = """{"start_time":2200,"end_time":130,"days":[5,6],"loop_once":true,"prevent_requests":true,"reset_queue_at_start":true,"reset_queue_recursive":true,"play_only_via_groups":true,"id":7,"start_date":"2026-12-01","end_date":null}""";

    [Fact]
    public void AScheduleItemOfAPlaylistIsReadWithEveryProperty()
    {
        AzuraCastStationPlaylist? playlist = JsonSerializer.Deserialize($$"""{"id":1,"schedule_items":[{{Item}}]}""", AzuraCastJsonContext.Default.AzuraCastStationPlaylist);

        Assert.NotNull(playlist);
        AssertItem(Assert.Single(playlist.ScheduleItems));
    }

    [Fact]
    public void AScheduleItemOfAStreamerIsReadWithEveryProperty()
    {
        AzuraCastStationStreamer? streamer = JsonSerializer.Deserialize($$"""{"id":1,"schedule_items":[{{Item}}]}""", AzuraCastJsonContext.Default.AzuraCastStationStreamer);

        Assert.NotNull(streamer);
        AssertItem(Assert.Single(streamer.ScheduleItems));
    }

    [Fact]
    public void TheScheduleItemsOfAPlaylistAreSentWithEveryPropertyThatWasSet()
    {
        AzuraCastStationPlaylistUpdateRequest request = new() { ScheduleItems = [CreateRequest()] };

        Assert.Equal($$"""{"schedule_items":[{{SentItem}}]}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationPlaylistUpdateRequest));
    }

    [Fact]
    public void TheScheduleItemsOfAStreamerAreSentWithEveryPropertyThatWasSet()
    {
        AzuraCastStationStreamerUpdateRequest request = new() { ScheduleItems = [CreateRequest()] };

        Assert.Equal($$"""{"schedule_items":[{{SentItem}}]}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationStreamerUpdateRequest));
    }

    [Fact]
    public void AScheduleItemSendsOnlyThePropertiesThatWereSet()
    {
        AzuraCastStationScheduleRequest item = new() { StartTime = 900, EndTime = 1000 };

        Assert.Equal("""{"start_time":900,"end_time":1000}""", JsonSerializer.Serialize(item, AzuraCastJsonContext.AzuraCastStationScheduleRequest));
    }

    [Fact]
    public void ARecordedScheduleItemGoesBackWithItsIdAndEveryValue()
    {
        JsonNode? playlists = JsonNode.Parse(FixtureFiles.Read("station-1-playlists").Body ?? string.Empty);
        JsonNode? recorded = playlists?[2]?["schedule_items"]?[0];
        Assert.NotNull(recorded);
        AzuraCastStationSchedule? read = recorded.Deserialize(AzuraCastJsonContext.Default.AzuraCastStationSchedule);
        Assert.NotNull(read);

        AzuraCastStationScheduleRequest request = new()
        {
            Id = read.Id,
            StartTime = read.StartTime,
            EndTime = read.EndTime,
            StartDate = read.StartDate,
            EndDate = read.EndDate,
            Days = read.Days,
            LoopOnce = read.LoopOnce,
            PreventRequests = read.PreventRequests,
            ResetQueueAtStart = read.ResetQueueAtStart,
            ResetQueueRecursive = read.ResetQueueRecursive,
            PlayOnlyViaGroups = read.PlayOnlyViaGroups
        };
        JsonNode? sent = JsonSerializer.SerializeToNode(request, AzuraCastJsonContext.AzuraCastStationScheduleRequest);

        Assert.Equal(1, read.Id);
        Assert.True(JsonNode.DeepEquals(recorded, sent), sent?.ToJsonString());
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

    private static void AssertItem(AzuraCastStationSchedule item)
    {
        Assert.Equal(7, item.Id);
        Assert.Equal(2200, item.StartTime);
        Assert.Equal(130, item.EndTime);
        Assert.Equal("2026-12-01", item.StartDate);
        Assert.Equal(string.Empty, item.EndDate);
        Assert.Equal([AzuraCastDayOfWeek.Friday, AzuraCastDayOfWeek.Saturday], item.Days);
        Assert.True(item.LoopOnce);
        Assert.True(item.PreventRequests);
        Assert.True(item.ResetQueueAtStart);
        Assert.True(item.ResetQueueRecursive);
        Assert.True(item.PlayOnlyViaGroups);
    }
}
