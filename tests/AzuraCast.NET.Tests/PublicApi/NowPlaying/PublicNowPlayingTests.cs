using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.PublicApi.NowPlaying;

/// <summary>
/// The operations of <see cref="IAzuraCastPublicNowPlayingApi"/>.
/// </summary>
public sealed class PublicNowPlayingTests
{
    public static TheoryData<Func<IAzuraCastClient, Task>> NullStationCalls
        => new()
        {
            static async client => await client.PublicApi.NowPlaying.GetAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.NowPlaying.GetArtUriAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken),
            static async client => await client.PublicApi.NowPlaying.DownloadArtAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken)
        };

    [Fact]
    public async Task TheNormalCaseWorksAndTheListReadsEveryStationWithoutAKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("nowplaying");

        IReadOnlyList<AzuraCastNowPlaying> all = await recorded.Client.PublicApi.NowPlaying.ListAsync(TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Get, "/api/nowplaying");
        Assert.False(CallAssert.SentKey(sent));
        AzuraCastNowPlaying one = Assert.Single(all);
        Assert.False(string.IsNullOrEmpty(one.NowPlaying?.Song.Text));
    }

    [Fact]
    public async Task GetArtUriBuildsTheAddressWithoutARequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        Uri art = await recorded.Client.PublicApi.NowPlaying.GetArtUriAsync("my radio", TestContext.Current.CancellationToken);

        Assert.Equal("https://azuracast.example/api/nowplaying/my%20radio/art", art.AbsoluteUri);
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }

    [Fact]
    public async Task DownloadArtThrowsNotFoundForAStationThatDoesNotExistAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("nowplaying-art-not-found");

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await recorded.Client.PublicApi.NowPlaying.DownloadArtAsync(99999, TestContext.Current.CancellationToken));

        Assert.Equal("/api/nowplaying/99999/art", exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(NullStationCalls))]
    public async Task ANullStationIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "station", async () => await call(recorded.Client));
    }
}
