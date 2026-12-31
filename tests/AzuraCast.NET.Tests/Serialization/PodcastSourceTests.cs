using System.Text.Json;

using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Podcasts;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The source of a podcast, in the answers and in the requests.
/// </summary>
public sealed class PodcastSourceTests
{
    [Fact]
    public void TheSourceOfAPodcastIsSent()
    {
        const string Expected = """{"source":"playlist"}""";
        AzuraCastPodcastCreateRequest create = new() { Source = AzuraCastPodcastSource.Playlist };
        AzuraCastPodcastUpdateRequest update = new() { Source = AzuraCastPodcastSource.Playlist };

        Assert.Equal(Expected, JsonSerializer.Serialize(create, AzuraCastJsonContext.AzuraCastPodcastCreateRequest));
        Assert.Equal(Expected, JsonSerializer.Serialize(update, AzuraCastJsonContext.AzuraCastPodcastUpdateRequest));
    }
}
