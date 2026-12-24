using System.Text.Json;
using System.Text.Json.Nodes;

using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Podcasts;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The source of a podcast, in the answers and in the requests.
/// </summary>
public sealed class PodcastSourceTests
{
    [Theory]
    [InlineData("manual", AzuraCastPodcastSource.Manual)]
    [InlineData("playlist", AzuraCastPodcastSource.Playlist)]
    public void TheSourceOfAPodcastIsRead(string wire, AzuraCastPodcastSource expected)
    {
        JsonNode? podcasts = JsonNode.Parse(FixtureFiles.Read("station-1-podcasts").Body ?? string.Empty);
        JsonNode? recorded = podcasts?[0];
        Assert.NotNull(recorded);
        recorded["source"] = wire;

        AzuraCastPodcast? podcast = recorded.Deserialize(AzuraCastJsonContext.Default.AzuraCastPodcast);

        Assert.Equal(expected, podcast?.Source);
    }

    [Theory]
    [InlineData(AzuraCastPodcastSource.Manual, """{"source":"manual"}""")]
    [InlineData(AzuraCastPodcastSource.Playlist, """{"source":"playlist"}""")]
    public void TheSourceOfAPodcastIsSent(AzuraCastPodcastSource source, string expected)
    {
        AzuraCastPodcastCreateRequest create = new() { Source = source };
        AzuraCastPodcastUpdateRequest update = new() { Source = source };

        Assert.Equal(expected, JsonSerializer.Serialize(create, AzuraCastJsonContext.AzuraCastPodcastCreateRequest));
        Assert.Equal(expected, JsonSerializer.Serialize(update, AzuraCastJsonContext.AzuraCastPodcastUpdateRequest));
    }
}
