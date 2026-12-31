using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Stations.Podcasts;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Podcasts;

/// <summary>
/// The podcast area of a station: each method sends the request of its operation and reads the recorded answer.
/// </summary>
public sealed class StationPodcastsApiTests
{
    private const string PodcastPath = "/api/station/1/podcast/" + RecordedKit.PodcastId;
    private const string MissingPodcastId = "rw88-unknown";
    private const string MissingEpisodeId = "rw88-unknown-episode";
    private const string BatchPodcastId = "rw70-podcast";

    [Fact]
    public async Task GetLoadsOnePodcastAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-podcast");

        AzuraCastPodcast podcast = await recorded.Client.Station(1).Podcasts.GetAsync(RecordedKit.PodcastId, TestContext.Current.CancellationToken);

        Assert.Equal(RecordedKit.PodcastId, podcast.Id);
        Assert.Equal("rw88 podcast", podcast.Title);
        CallAssert.Sent(recorded, HttpMethod.Get, PodcastPath);
    }

    [Fact]
    public async Task CreateSendsTheRequestAndReturnsTheCreatedPodcastAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-podcast-create");
        AzuraCastPodcastCreateRequest request = new()
        {
            Title = "rw88-podcast-created",
            Link = "https://example.com/rw88/created",
            Description = "A podcast that the test creates.",
            Language = "en",
            Author = "rw88 author",
            Email = "rw88@example.com",
            Categories = ["Technology"]
        };

        AzuraCastPodcast podcast = await recorded.Client.Station(1).Podcasts.CreateAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(RecordedKit.PodcastId, podcast.Id);
        Assert.Equal("rw88-podcast-created", podcast.Title);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/podcasts");
        Assert.Equal("""{"title":"rw88-podcast-created","link":"https://example.com/rw88/created","description":"A podcast that the test creates.","language":"en","author":"rw88 author","email":"rw88@example.com","categories":["Technology"]}""", sent.Body);
    }

    [Fact]
    public async Task ListPlaylistsLoadsThePlaylistsThatAPodcastCanUseAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-podcasts-playlists");

        IReadOnlyList<AzuraCastFormOption> playlists = await recorded.Client.Station(1).Podcasts.ListPlaylistsAsync(TestContext.Current.CancellationToken);

        Assert.Equal(4, playlists.Count);
        Assert.Equal("default", playlists[0].Text);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/podcasts/playlists");
    }

    [Fact]
    public async Task DownloadArtSendsTheKeyOnlyWithTheFirstRequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create(["public-podcast-art"], RecordedKit.CreateImage(RecordedKit.StaticArt));

        await using AzuraCastDownload download = await recorded.Client.Station(1).Podcasts.DownloadArtAsync(RecordedKit.PodcastId, TestContext.Current.CancellationToken);

        Assert.Equal("PNG-BYTES", await StreamText.ReadAsync(download.Stream));
        IReadOnlyList<RecordedRequest> sent = recorded.Handler.ReceivedRequests();
        Assert.Equal([$"/api/station/1/podcast/{RecordedKit.PodcastId}/art", RecordedKit.StaticArt], [.. sent.Select(static request => request.Uri?.AbsolutePath)]);
        CallAssert.AssertSentKey(sent[0]);
        Assert.False(CallAssert.SentKey(sent[1]));
    }

    [Fact]
    public async Task DownloadEpisodeArtSendsTheKeyOnlyWithTheFirstRequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create(["public-podcast-episode-art"], RecordedKit.CreateImage(RecordedKit.StaticArt));

        await using AzuraCastDownload download = await recorded.Client.Station(1).Podcasts.DownloadEpisodeArtAsync(RecordedKit.PodcastId, RecordedKit.EpisodeId, TestContext.Current.CancellationToken);

        Assert.Equal("PNG-BYTES", await StreamText.ReadAsync(download.Stream));
        IReadOnlyList<RecordedRequest> sent = recorded.Handler.ReceivedRequests();
        Assert.Equal([$"/api/station/1/podcast/{RecordedKit.PodcastId}/episode/{RecordedKit.EpisodeId}/art", RecordedKit.StaticArt], [.. sent.Select(static request => request.Uri?.AbsolutePath)]);
        CallAssert.AssertSentKey(sent[0]);
        Assert.False(CallAssert.SentKey(sent[1]));
    }

    [Fact]
    public async Task DownloadEpisodeMediaReturnsTheAudioAndSendsTheKeyAsync()
    {
        string path = $"/api/station/1/podcast/{RecordedKit.PodcastId}/episode/{RecordedKit.EpisodeId}/media";
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedFixture.Create("GET", path, 200, RecordedKit.AudioType, "MP3-BYTES"));

        await using AzuraCastDownload download = await recorded.Client.Station(1).Podcasts.DownloadEpisodeMediaAsync(RecordedKit.PodcastId, RecordedKit.EpisodeId, TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, path));
        Assert.Equal(RecordedKit.AudioType, download.ContentType);
        Assert.Equal("MP3-BYTES", await StreamText.ReadAsync(download.Stream));
    }

    [Fact]
    public async Task ABatchThatAnswers200WithSuccessFalseThrowsWithTheReasonsAsync()
    {
        const string Failed = """{"success":false,"errors":["Episode x: not found"],"episodes":[],"records":null}""";
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("POST", $"/api/station/1/podcast/{BatchPodcastId}/batch", MediaTypeNames.Application.Json, Failed);
        AzuraCastPodcastBatchRequest request = new() { Do = AzuraCastPodcastBatchAction.Delete, Episodes = ["x"] };

        AzuraCastApiException exception = await Assert.ThrowsAsync<AzuraCastApiException>(async () => await recorded.Client.Station(1).Podcasts.RunBatchAsync(BatchPodcastId, request, TestContext.Current.CancellationToken));

        Assert.Contains("Episode x: not found", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionOfEveryMethodThatNamesAPodcastAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();
        AzuraCastPodcastUpdateRequest update = new();
        AzuraCastPodcastEpisodeUpdateRequest updateEpisode = new();
        AzuraCastPodcastEpisodeCreateRequest createEpisode = new() { Title = "episode" };
        AzuraCastPodcastBatchRequest batch = new() { Do = AzuraCastPodcastBatchAction.Delete, Episodes = [] };

        await CallAssert.RejectsMissingAsync("station-1-podcast-put-not-found", async client => await client.Station(1).Podcasts.UpdateAsync(MissingPodcastId, update, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-delete-not-found", async client => await client.Station(1).Podcasts.DeleteAsync(MissingPodcastId, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-art-post-not-found", async client => await client.Station(1).Podcasts.UploadArtAsync(MissingPodcastId, content, "art.png", cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-art-delete-not-found", async client => await client.Station(1).Podcasts.DeleteArtAsync(MissingPodcastId, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episodes-get-not-found", async client => await client.Station(1).Podcasts.ListEpisodesAsync(MissingPodcastId, cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episode-get-not-found", async client => await client.Station(1).Podcasts.GetEpisodeAsync(MissingPodcastId, MissingEpisodeId, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episodes-post-not-found", async client => await client.Station(1).Podcasts.CreateEpisodeAsync(MissingPodcastId, createEpisode, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episode-put-not-found", async client => await client.Station(1).Podcasts.UpdateEpisodeAsync(MissingPodcastId, MissingEpisodeId, updateEpisode, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episode-delete-not-found", async client => await client.Station(1).Podcasts.DeleteEpisodeAsync(MissingPodcastId, MissingEpisodeId, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episode-art-post-not-found", async client => await client.Station(1).Podcasts.UploadEpisodeArtAsync(MissingPodcastId, MissingEpisodeId, content, "art.png", cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episode-art-delete-not-found", async client => await client.Station(1).Podcasts.DeleteEpisodeArtAsync(MissingPodcastId, MissingEpisodeId, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episode-media-post-not-found", async client => await client.Station(1).Podcasts.UploadEpisodeMediaAsync(MissingPodcastId, MissingEpisodeId, content, "episode.mp3", cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-episode-media-delete-not-found", async client => await client.Station(1).Podcasts.DeleteEpisodeMediaAsync(MissingPodcastId, MissingEpisodeId, token));
        await CallAssert.RejectsMissingAsync("station-1-podcast-batch-post-not-found", async client => await client.Station(1).Podcasts.RunBatchAsync(MissingPodcastId, batch, token));
    }

    [Fact]
    public async Task APodcastIdThatIsNullEmptyOrADotSegmentIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationPodcastsApi podcasts = recorded.Client.Station(1).Podcasts;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();
        AzuraCastPodcastUpdateRequest update = new();
        AzuraCastPodcastEpisodeUpdateRequest updateEpisode = new();
        AzuraCastPodcastEpisodeCreateRequest createEpisode = new() { Title = "episode" };
        AzuraCastPodcastBatchRequest batch = new() { Do = AzuraCastPodcastBatchAction.Delete, Episodes = [] };

        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.GetAsync(podcastId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.UpdateAsync(podcastId, update, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DeleteAsync(podcastId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.UploadArtAsync(podcastId, content, "art.png", cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DeleteArtAsync(podcastId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.ListEpisodesAsync(podcastId, cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.GetEpisodeAsync(podcastId, RecordedKit.EpisodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.CreateEpisodeAsync(podcastId, createEpisode, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.UpdateEpisodeAsync(podcastId, RecordedKit.EpisodeId, updateEpisode, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DeleteEpisodeAsync(podcastId, RecordedKit.EpisodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.UploadEpisodeArtAsync(podcastId, RecordedKit.EpisodeId, content, "art.png", cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DeleteEpisodeArtAsync(podcastId, RecordedKit.EpisodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.UploadEpisodeMediaAsync(podcastId, RecordedKit.EpisodeId, content, "episode.mp3", cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DeleteEpisodeMediaAsync(podcastId, RecordedKit.EpisodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DownloadArtAsync(podcastId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DownloadEpisodeArtAsync(podcastId, RecordedKit.EpisodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.DownloadEpisodeMediaAsync(podcastId, RecordedKit.EpisodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "podcastId", async podcastId => await podcasts.RunBatchAsync(podcastId, batch, token));
    }

    [Fact]
    public async Task AnEpisodeIdThatIsNullEmptyOrADotSegmentIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationPodcastsApi podcasts = recorded.Client.Station(1).Podcasts;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();
        AzuraCastPodcastEpisodeUpdateRequest updateEpisode = new();

        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.GetEpisodeAsync(RecordedKit.PodcastId, episodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.UpdateEpisodeAsync(RecordedKit.PodcastId, episodeId, updateEpisode, token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.DeleteEpisodeAsync(RecordedKit.PodcastId, episodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.UploadEpisodeArtAsync(RecordedKit.PodcastId, episodeId, content, "art.png", cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.DeleteEpisodeArtAsync(RecordedKit.PodcastId, episodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.UploadEpisodeMediaAsync(RecordedKit.PodcastId, episodeId, content, "episode.mp3", cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.DeleteEpisodeMediaAsync(RecordedKit.PodcastId, episodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.DownloadEpisodeArtAsync(RecordedKit.PodcastId, episodeId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "episodeId", async episodeId => await podcasts.DownloadEpisodeMediaAsync(RecordedKit.PodcastId, episodeId, token));
    }

    [Fact]
    public async Task ABodyOrStreamThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationPodcastsApi podcasts = recorded.Client.Station(1).Podcasts;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await podcasts.CreateAsync(NullArgument.Of<AzuraCastPodcastCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await podcasts.UpdateAsync(RecordedKit.PodcastId, NullArgument.Of<AzuraCastPodcastUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await podcasts.UploadArtAsync(RecordedKit.PodcastId, NullArgument.Of<Stream>(), "art.png", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await podcasts.CreateEpisodeAsync(RecordedKit.PodcastId, NullArgument.Of<AzuraCastPodcastEpisodeCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await podcasts.UpdateEpisodeAsync(RecordedKit.PodcastId, RecordedKit.EpisodeId, NullArgument.Of<AzuraCastPodcastEpisodeUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await podcasts.UploadEpisodeArtAsync(RecordedKit.PodcastId, RecordedKit.EpisodeId, NullArgument.Of<Stream>(), "art.png", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await podcasts.UploadEpisodeMediaAsync(RecordedKit.PodcastId, RecordedKit.EpisodeId, NullArgument.Of<Stream>(), "episode.mp3", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await podcasts.RunBatchAsync(RecordedKit.PodcastId, NullArgument.Of<AzuraCastPodcastBatchRequest>(), token));
    }
}
