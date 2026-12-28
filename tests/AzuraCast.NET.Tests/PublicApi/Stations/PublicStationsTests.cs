using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.PublicApi.Stations;
using AzuraCast.Api.Stations.Podcasts;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.PublicApi.Stations;

/// <summary>
/// The operations of <see cref="IAzuraCastPublicStationsApi"/>.
/// </summary>
public sealed class PublicStationsTests
{
    private const string MediaId = "6b329e3b351ea0588d973e29";

    public static TheoryData<string, Func<IAzuraCastClient, string, Task>> PathCalls
        => new()
        {
            { "requestId", static async (client, value) => await client.PublicApi.Stations.SubmitSongRequestAsync(1, value, TestContext.Current.CancellationToken) },
            { "mediaId", static async (client, value) => await client.PublicApi.Stations.DownloadOnDemandAsync(1, value, TestContext.Current.CancellationToken) },
            { "podcastId", static async (client, value) => await client.PublicApi.Stations.GetPodcastAsync(1, value, TestContext.Current.CancellationToken) },
            { "podcastId", static async (client, value) => await client.PublicApi.Stations.ListPodcastEpisodesAsync(1, value, cancellationToken: TestContext.Current.CancellationToken) },
            { "podcastId", static async (client, value) => await client.PublicApi.Stations.GetPodcastEpisodeAsync(1, value, RecordedKit.EpisodeId, TestContext.Current.CancellationToken) },
            { "episodeId", static async (client, value) => await client.PublicApi.Stations.GetPodcastEpisodeAsync(1, RecordedKit.PodcastId, value, TestContext.Current.CancellationToken) },
            { "mediaId", static async (client, value) => await client.PublicApi.Stations.GetMediaArtUriAsync(1, value, TestContext.Current.CancellationToken) },
            { "mediaId", static async (client, value) => await client.PublicApi.Stations.DownloadMediaArtAsync(1, value, TestContext.Current.CancellationToken) }
        };

    public static TheoryData<Func<IAzuraCastClient, Task>> NullStationCalls
        => new()
        {
            static async client => await client.PublicApi.Stations.GetAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.ListScheduleAsync(NullArgument.Of<AzuraCastStationRef>(), cancellationToken: TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.ListRequestableSongsAsync(NullArgument.Of<AzuraCastStationRef>(), cancellationToken: TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.SubmitSongRequestAsync(NullArgument.Of<AzuraCastStationRef>(), MediaId, TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.ListOnDemandAsync(NullArgument.Of<AzuraCastStationRef>(), cancellationToken: TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.DownloadOnDemandAsync(NullArgument.Of<AzuraCastStationRef>(), MediaId, TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.ListPodcastsAsync(NullArgument.Of<AzuraCastStationRef>(), cancellationToken: TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.GetPodcastAsync(NullArgument.Of<AzuraCastStationRef>(), RecordedKit.PodcastId, TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.ListPodcastEpisodesAsync(NullArgument.Of<AzuraCastStationRef>(), RecordedKit.PodcastId, cancellationToken: TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.GetPodcastEpisodeAsync(NullArgument.Of<AzuraCastStationRef>(), RecordedKit.PodcastId, RecordedKit.EpisodeId, TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.GetMediaArtUriAsync(NullArgument.Of<AzuraCastStationRef>(), MediaId, TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.DownloadMediaArtAsync(NullArgument.Of<AzuraCastStationRef>(), MediaId, TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.GetStreamerArtUriAsync(NullArgument.Of<AzuraCastStationRef>(), 7, TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.Stations.DownloadStreamerArtAsync(NullArgument.Of<AzuraCastStationRef>(), 7, TestContext.Current.CancellationToken)
        };

    public static TheoryData<string, string, Func<IAzuraCastClient, Task>> UnknownStationCalls
        => new()
        {
            { "station-not-found", "/api/station/99999", static async client => await client.PublicApi.Stations.GetAsync(99999, TestContext.Current.CancellationToken) },
            { "station-schedule-not-found", "/api/station/99999/schedule", static async client => await client.PublicApi.Stations.ListScheduleAsync(99999, cancellationToken: TestContext.Current.CancellationToken) },
            { "station-public-podcasts-not-found", "/api/station/99999/public/podcasts", static async client => await client.PublicApi.Stations.ListPodcastsAsync(99999, cancellationToken: TestContext.Current.CancellationToken) }
        };

    public static TheoryData<string, string, Func<IAzuraCastClient, Task>> UnsupportedStationCalls
        => new()
        {
            { "station-9-requests-unsupported", "/api/station/9/requests", static async client => await client.PublicApi.Stations.ListRequestableSongsAsync(9, cancellationToken: TestContext.Current.CancellationToken) },
            { "station-9-ondemand-unsupported", "/api/station/9/ondemand", static async client => await client.PublicApi.Stations.ListOnDemandAsync(9, cancellationToken: TestContext.Current.CancellationToken) },
            { "station-9-request-unsupported", "/api/station/9/request/rw88-unknown", static async client => await client.PublicApi.Stations.SubmitSongRequestAsync(9, "rw88-unknown", TestContext.Current.CancellationToken) }
        };

    [Fact]
    public async Task ListReadsThePublicStationsWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("stations");

        IReadOnlyList<AzuraCastNowPlayingStation> stations = await recorded.Client.PublicApi.Stations.ListAsync(TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/stations")));
        Assert.Equal(7, stations.Count);
        Assert.Equal("station_1", Assert.Single(stations, static station => station.Id is 1).Shortcode);
    }

    [Fact]
    public async Task GetReadsOneStationWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1");

        AzuraCastNowPlayingStation station = await recorded.Client.PublicApi.Stations.GetAsync(1, TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1")));
        Assert.Equal("Station 1", station.Name);
    }

    [Fact]
    public async Task ListScheduleWithoutAQueryAsksForTheDefaultsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("public-schedule");

        IReadOnlyList<AzuraCastStationScheduleEntry> entries = await recorded.Client.PublicApi.Stations.ListScheduleAsync(1, cancellationToken: TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/schedule")));
        Assert.NotEmpty(entries);
        Assert.All(entries, static entry =>
        {
            Assert.True(string.Equals(entry.Name, "Morning show", StringComparison.Ordinal) || string.Equals(entry.Name, "Scheduled DJ", StringComparison.Ordinal));
            Assert.True(entry.EndTimestamp > entry.StartTimestamp);
        });
    }

    [Fact]
    public async Task ListScheduleSendsARangeInUtcAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("public-schedule-range");
        AzuraCastPublicStationsListScheduleQuery query = new() { Start = new DateTimeOffset(2026, 12, 14, 2, 0, 0, TimeSpan.FromHours(2)), End = new DateTimeOffset(2026, 12, 21, 0, 0, 0, TimeSpan.Zero) };

        IReadOnlyList<AzuraCastStationScheduleEntry> entries = await recorded.Client.PublicApi.Stations.ListScheduleAsync(1, query, TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/schedule?start=2026-12-14T00%3A00%3A00.0000000Z&end=2026-12-21T00%3A00%3A00.0000000Z")));
        Assert.NotEmpty(entries);
        Assert.All(entries, static entry =>
        {
            Assert.True(string.Equals(entry.Name, "Morning show", StringComparison.Ordinal) || string.Equals(entry.Name, "Scheduled DJ", StringComparison.Ordinal));
            Assert.True(entry.EndTimestamp > entry.StartTimestamp);
        });
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task ARangeOfTheScheduleWithNowOrRowsIsRefusedBeforeARequestIsSentAsync(bool withNow, bool withRows)
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([]);
        DateTimeOffset start = new(2026, 12, 14, 0, 0, 0, TimeSpan.Zero);
        AzuraCastPublicStationsListScheduleQuery query = new()
        {
            Start = start,
            Now = (withNow) ? start : null,
            Rows = (withRows) ? 2 : null
        };

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await recorded.Client.PublicApi.Stations.ListScheduleAsync(1, query, TestContext.Current.CancellationToken));

        Assert.Equal("query", exception.ParamName);
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }

    [Fact]
    public async Task ListScheduleSendsTheQueryInUtcAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("public-schedule-query");
        AzuraCastPublicStationsListScheduleQuery query = new() { Now = new DateTimeOffset(2026, 12, 10, 14, 0, 0, TimeSpan.FromHours(2)), Rows = 2 };

        IReadOnlyList<AzuraCastStationScheduleEntry> entries = await recorded.Client.PublicApi.Stations.ListScheduleAsync(1, query, TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/schedule?now=2026-12-10T12%3A00%3A00.0000000Z&rows=2")));
        Assert.Equal(2, entries.Count);
        Assert.Equal(["Morning show", "Scheduled DJ"], [.. entries.Select(static entry => entry.Name)]);
    }

    [Fact]
    public async Task ListRequestableSongsReadsTheSongsWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-requests");

        IReadOnlyList<AzuraCastStationRequest> songs = await recorded.Client.PublicApi.Stations.ListRequestableSongsAsync(1, cancellationToken: TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/requests")));
        Assert.Equal(RecordedKit.FirstTrackId, songs[0].RequestId);
    }

    [Fact]
    public async Task SubmitSongRequestPostsTheRequestIdInThePathWithoutABodyOrAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-request-create");

        await recorded.Client.PublicApi.Stations.SubmitSongRequestAsync(1, RecordedKit.UniqueId, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, $"/api/station/1/request/{RecordedKit.UniqueId}");
        Assert.False(CallAssert.SentKey(sent));
        Assert.Null(sent.Body);
    }

    [Fact]
    public async Task SubmitSongRequestEscapesTheRequestIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedKit.Status("POST", "/api/station/1/request/a%2Fb"));

        await recorded.Client.PublicApi.Stations.SubmitSongRequestAsync(1, "a/b", TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/request/a%2Fb");
    }

    [Fact]
    public async Task SubmitSongRequestForAnUnknownSongThrowsNotFoundAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-request-not-found");

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await recorded.Client.PublicApi.Stations.SubmitSongRequestAsync(1, "rw55-unknown", TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.NotFound, exception.StatusCode);
    }

    [Fact]
    public async Task ListOnDemandReadsTheTracksWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-ondemand");

        IReadOnlyList<AzuraCastStationOnDemand> tracks = await recorded.Client.PublicApi.Stations.ListOnDemandAsync(1, cancellationToken: TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/ondemand")));
        Assert.Equal(RecordedKit.FirstTrackId, tracks[0].TrackId);
    }

    [Fact]
    public async Task DownloadOnDemandReturnsTheFileWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", $"/api/station/1/ondemand/download/{MediaId}", RecordedKit.AudioType, "MP3-BYTES", "attachment; filename=\"rock__roll_1.mp3\"");

        await using AzuraCastDownload download = await recorded.Client.PublicApi.Stations.DownloadOnDemandAsync(1, MediaId, TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"/api/station/1/ondemand/download/{MediaId}")));
        Assert.Equal(RecordedKit.AudioType, download.ContentType);
        Assert.Equal("rock__roll_1.mp3", download.FileName);
        Assert.Equal("MP3-BYTES", await StreamText.ReadAsync(download.Stream));
    }

    [Fact]
    public async Task ListPodcastsReadsThePublicPodcastsWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("public-podcasts");

        IReadOnlyList<AzuraCastPodcast> podcasts = await recorded.Client.PublicApi.Stations.ListPodcastsAsync(1, cancellationToken: TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/public/podcasts")));
        Assert.Equal("rw88 podcast", Assert.Single(podcasts, static candidate => string.Equals(candidate.Id, RecordedKit.PodcastId, StringComparison.Ordinal)).Title);
    }

    [Fact]
    public async Task GetPodcastReadsOnePodcastWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("public-podcast");

        AzuraCastPodcast podcast = await recorded.Client.PublicApi.Stations.GetPodcastAsync(1, RecordedKit.PodcastId, TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"/api/station/1/public/podcast/{RecordedKit.PodcastId}")));
        Assert.Equal("rw88 podcast", podcast.Title);
    }

    [Fact]
    public async Task ListPodcastEpisodesReadsTheEpisodesWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("public-podcast-episodes");

        IReadOnlyList<AzuraCastPodcastEpisode> episodes = await recorded.Client.PublicApi.Stations.ListPodcastEpisodesAsync(1, RecordedKit.PodcastId, cancellationToken: TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"/api/station/1/public/podcast/{RecordedKit.PodcastId}/episodes")));
        Assert.Equal("rw88 episode", Assert.Single(episodes).Title);
    }

    [Fact]
    public async Task GetPodcastEpisodeReadsOneEpisodeWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("public-podcast-episode");

        AzuraCastPodcastEpisode episode = await recorded.Client.PublicApi.Stations.GetPodcastEpisodeAsync(1, RecordedKit.PodcastId, RecordedKit.EpisodeId, TestContext.Current.CancellationToken);

        Assert.False(CallAssert.SentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"/api/station/1/public/podcast/{RecordedKit.PodcastId}/episode/{RecordedKit.EpisodeId}")));
        Assert.Equal("rw88 episode", episode.Title);
    }

    [Fact]
    public async Task GetMediaArtUriBuildsTheAddressWithoutARequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        Uri art = await recorded.Client.PublicApi.Stations.GetMediaArtUriAsync(1, MediaId, TestContext.Current.CancellationToken);

        Assert.Equal($"https://azuracast.example/api/station/1/art/{MediaId}", art.AbsoluteUri);
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }

    [Fact]
    public async Task DownloadMediaArtFollowsTheRedirectWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create(["station-1-media-art"], RecordedKit.CreateImage());

        await using AzuraCastDownload download = await recorded.Client.PublicApi.Stations.DownloadMediaArtAsync(1, MediaId, TestContext.Current.CancellationToken);

        IReadOnlyList<RecordedRequest> sent = recorded.Handler.ReceivedRequests();
        Assert.Equal("PNG-BYTES", await StreamText.ReadAsync(download.Stream));
        Assert.Equal([$"/api/station/1/art/{MediaId}", RecordedKit.StaticArt], [.. sent.Select(static request => request.Uri?.AbsolutePath)]);
        Assert.All(sent, static request => Assert.False(CallAssert.SentKey(request)));
    }

    [Fact]
    public async Task GetStreamerArtUriBuildsTheAddressWithoutARequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        Uri art = await recorded.Client.PublicApi.Stations.GetStreamerArtUriAsync(1, 7, TestContext.Current.CancellationToken);

        Assert.Equal("https://azuracast.example/api/station/1/streamer/7/art", art.AbsoluteUri);
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }

    [Fact]
    public async Task DownloadStreamerArtFollowsTheRedirectWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create(["station-1-streamer-1-art"], RecordedKit.CreateImage());

        await using AzuraCastDownload download = await recorded.Client.PublicApi.Stations.DownloadStreamerArtAsync(1, 1, TestContext.Current.CancellationToken);

        IReadOnlyList<RecordedRequest> sent = recorded.Handler.ReceivedRequests();
        Assert.Equal("PNG-BYTES", await StreamText.ReadAsync(download.Stream));
        Assert.Equal(["/api/station/1/streamer/1/art", RecordedKit.StaticArt], [.. sent.Select(static request => request.Uri?.AbsolutePath)]);
        Assert.All(sent, static request => Assert.False(CallAssert.SentKey(request)));
    }

    [Theory]
    [MemberData(nameof(UnknownStationCalls))]
    public async Task AStationThatDoesNotExistThrowsNotFoundAsync(string recorded, string path, Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient client = RecordedAzuraCastClient.FromFixtures(recorded);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await call(client.Client));

        Assert.Equal(path, exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(UnsupportedStationCalls))]
    public async Task AStationThatDoesNotOfferTheFeatureThrowsStationUnsupportedAsync(string recorded, string path, Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient client = RecordedAzuraCastClient.FromFixtures(recorded);

        AzuraCastStationUnsupportedException exception = await Assert.ThrowsAsync<AzuraCastStationUnsupportedException>(async () => await call(client.Client));

        Assert.Equal(path, exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(PathCalls))]
    public async Task APathValueThatCannotBeASegmentIsRejectedBeforeAnyRequestAsync(string paramName, Func<IAzuraCastClient, string, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsPathValueAsync(recorded, paramName, async value => await call(recorded.Client, value));
    }

    [Theory]
    [MemberData(nameof(NullStationCalls))]
    public async Task ANullStationIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "station", async () => await call(recorded.Client));
    }
}
