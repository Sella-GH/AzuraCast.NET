using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// Which uploads of the client go in chunks: every one except the two imports of a playlist, whose server side reads no field of a chunk.
/// </summary>
public sealed class HttpChunkedOperationTests
{
    private const int ChunkSize = 64 * 1024;

    private static readonly Dictionary<string, Func<IAzuraCastClient, Stream, CancellationToken, IProgress<long>?, Task>> Chunked = new(StringComparer.Ordinal)
    {
        ["postShoutcast"] = static async (client, file, token, progress) => await client.Admin.UploadShoutcastAsync(file, "a.bin", cancellationToken: token, progress: progress),
        ["postRsas"] = static async (client, file, token, progress) => await client.Admin.UploadRsasAsync(file, "a.bin", cancellationToken: token, progress: progress),
        ["postRsasLicense"] = static async (client, file, token, progress) => await client.Admin.UploadRsasLicenseAsync(file, "a.bin", cancellationToken: token, progress: progress),
        ["postStereoTool"] = static async (client, file, token, progress) => await client.Admin.UploadStereoToolAsync(file, "a.bin", cancellationToken: token, progress: progress),
        ["postAdminCustomAsset"] = static async (client, file, token, progress) => await client.Admin.UploadCustomAssetAsync("background", file, "a.png", cancellationToken: token, progress: progress),
        ["postStationCustomAsset"] = static async (client, file, token, progress) => await Station(client).UploadCustomAssetAsync("background", file, "a.png", cancellationToken: token, progress: progress),
        ["postStationFallback"] = static async (client, file, token, progress) => await Station(client).UploadFallbackAsync(file, "a.mp3", cancellationToken: token, progress: progress),
        ["importStationLiquidsoapConfig"] = static async (client, file, token, progress) => await Station(client).Broadcasting.ImportLiquidsoapConfigAsync(file, "a.liq", cancellationToken: token, progress: progress),
        ["postStereoToolConfiguration"] = static async (client, file, token, progress) => await Station(client).Broadcasting.UploadStereoToolConfigAsync(file, "a.sts", cancellationToken: token, progress: progress),
        ["postUploadFile"] = static async (client, file, token, progress) => await Station(client).Media.UploadAsync(file, "a.mp3", cancellationToken: token, progress: progress),
        ["postMediaArt"] = static async (client, file, token, progress) => await Station(client).Media.UploadArtAsync("abc", file, "a.png", cancellationToken: token, progress: progress),
        ["postStationBulkMediaPreview"] = static async (client, file, token, progress) => await Station(client).Media.PreviewBulkImportAsync(file, "a.csv", cancellationToken: token, progress: progress),
        ["postStationBulkMediaUpload"] = static async (client, file, token, progress) => await Station(client).Media.ImportBulkAsync(file, "a.csv", cancellationToken: token, progress: progress),
        ["postMountIntro"] = static async (client, file, token, progress) => await Station(client).MountPoints.UploadIntroAsync(1, file, "a.mp3", cancellationToken: token, progress: progress),
        ["postPodcastArt"] = static async (client, file, token, progress) => await Station(client).Podcasts.UploadArtAsync("p", file, "a.png", cancellationToken: token, progress: progress),
        ["postPodcastEpisodeArt"] = static async (client, file, token, progress) => await Station(client).Podcasts.UploadEpisodeArtAsync("p", "e", file, "a.png", cancellationToken: token, progress: progress),
        ["postPodcastEpisodeMedia"] = static async (client, file, token, progress) => await Station(client).Podcasts.UploadEpisodeMediaAsync("p", "e", file, "a.mp3", cancellationToken: token, progress: progress),
        ["postStreamerArt"] = static async (client, file, token, progress) => await Station(client).Streamers.UploadArtAsync(1, file, "a.png", cancellationToken: token, progress: progress)
    };

    private static readonly Dictionary<string, Func<IAzuraCastClient, Stream, CancellationToken, Task>> Plain = new(StringComparer.Ordinal)
    {
        ["postStationPlaylistImport"] = static async (client, file, token) => await Station(client).Playlists.ImportAsync(1, file, "a.m3u", cancellationToken: token),
        ["postStationPlaylistsImportConfig"] = static async (client, file, token) => await Station(client).Playlists.ImportConfigurationAsync(file, "a.json", cancellationToken: token)
    };

    public static TheoryData<string> ChunkedOperations { get; } = [.. Chunked.Keys];
    public static TheoryData<string> PlainOperations { get; } = [.. Plain.Keys];

    [Theory]
    [MemberData(nameof(ChunkedOperations))]
    public async Task AnUploadOverTheChunkSizeGoesInChunksAsync(string operation)
    {
        FakeHttpUploadProgressRecorder mockProgress = new();

        IReadOnlyList<HttpSeenRequest> requests = await SendAsync(async (client, file, token) => await Chunked[operation](client, file, token, mockProgress));

        Assert.Equal(2, requests.Count);
        Assert.All(requests, static request => Assert.True(HttpFormBody.Read(request).HasFlowFields));
        // The server confirms the first chunk and refuses the last, so only the first is reported.
        Assert.Equal([ChunkSize], mockProgress.Values);
    }

    [Theory]
    [MemberData(nameof(PlainOperations))]
    public async Task AnImportOfAPlaylistOverTheChunkSizeStaysOnePlainRequestAsync(string operation)
    {
        IReadOnlyList<HttpSeenRequest> requests = await SendAsync(Plain[operation]);

        HttpFormBody body = HttpFormBody.Read(Assert.Single(requests));
        Assert.False(body.HasFlowFields);
        Assert.Equal(ChunkSize + 2, body.File.Data.Length);
    }

    [Fact]
    public void TheCasesAreEveryOperationWithAMultipartBody()
    {
        string[] uploads = [.. RequestDescriptionList.Collect().Where(static description => description.BodyKind is AzuraCastBodyKind.Multipart).Select(static description => description.OperationId).Order(StringComparer.Ordinal)];

        Assert.Equal(uploads, Chunked.Keys.Concat(Plain.Keys).Order(StringComparer.Ordinal), StringComparer.Ordinal);
    }

    private static IAzuraCastStation Station(IAzuraCastClient client)
        => client.Station(1L);

    private static async Task<IReadOnlyList<HttpSeenRequest>> SendAsync(Func<IAzuraCastClient, Stream, CancellationToken, Task> upload)
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request =>
        {
            HttpFormBody body = HttpFormBody.Read(request);
            return (body.HasFlowFields && !string.Equals(body.Field("flowChunkNumber"), body.Field("flowTotalChunks"), StringComparison.Ordinal))
                ? new HttpResponseMessage(HttpStatusCode.OK)
                : FakeHttpHandler.Respond(HttpStatusCode.BadRequest, MediaTypeNames.Text.Plain, "end");
        });
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCast
        (
            "main",
            static options =>
            {
                options.BaseAddress = new Uri(RootTestKit.Address);
                options.UploadChunkSize = ChunkSize;
            },
            RootTestKit.Server(mockServer)
        );
        await using ServiceProvider provider = services.BuildServiceProvider();
        await using MemoryStream file = new(new byte[ChunkSize + 2]);

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await upload(provider.GetRequiredKeyedService<IAzuraCastClient>("main"), file, TestContext.Current.CancellationToken));

        return mockServer.Seen;
    }
}
