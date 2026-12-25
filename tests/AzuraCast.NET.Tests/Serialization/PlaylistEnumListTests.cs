using System;
using System.Globalization;
using System.Text.Json;

using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Playlists;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class PlaylistEnumListTests
{
    [Fact]
    public void ScheduleDaysAreIsoWeekdaysFromMondayToSunday()
    {
        const string Json = """{"id":1,"start_time":900,"end_time":1000,"start_date":null,"end_date":null,"days":[1,7],"loop_once":false,"prevent_requests":false,"reset_queue_at_start":false,"reset_queue_recursive":false,"play_only_via_groups":false}""";

        AzuraCastStationSchedule? schedule = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationSchedule);

        Assert.NotNull(schedule);
        Assert.Equal([AzuraCastDayOfWeek.Monday, AzuraCastDayOfWeek.Sunday], schedule.Days);
        Assert.Equal(7, Convert.ToInt32(AzuraCastDayOfWeek.Sunday, CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData("""[""]""", 0)]
    [InlineData("[]", 0)]
    [InlineData("""["interrupt","single_track","merge","loop_once"]""", 4)]
    public void AnEmptyTextThatPhpExplodesIsNoBackendOption(string options, int count)
    {
        string json = $$"""{"id":1,"backend_options":{{options}}}""";

        AzuraCastStationPlaylist? playlist = JsonSerializer.Deserialize(json, AzuraCastJsonContext.Default.AzuraCastStationPlaylist);

        Assert.NotNull(playlist);
        Assert.Equal(count, playlist.BackendOptions.Count);
    }
}
