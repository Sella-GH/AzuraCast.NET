using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Stations;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The media type that every public upload method passes to the file part of its request, on both target frameworks.
/// </summary>
public sealed class HttpUploadMediaTypeTests
{
    private const string MediaType = "application/x-media-type-test";
    private static readonly string[] InvalidMediaTypes = [string.Empty, " ", "audio", "audio/", "not a media type"];

    public static TheoryData<string, Func<IAzuraCastClient, Stream, string?, CancellationToken, Task>> UploadCalls
        => new()
        {
            { "Admin.UploadShoutcastAsync", static async (client, file, mediaType, token) => await client.Admin.UploadShoutcastAsync(file, "sc_serv.tar.gz", mediaType, cancellationToken: token) },
            { "Admin.UploadRsasAsync", static async (client, file, mediaType, token) => await client.Admin.UploadRsasAsync(file, "rsas.tar.gz", mediaType, cancellationToken: token) },
            { "Admin.UploadRsasLicenseAsync", static async (client, file, mediaType, token) => await client.Admin.UploadRsasLicenseAsync(file, "license.key", mediaType, cancellationToken: token) },
            { "Admin.UploadStereoToolAsync", static async (client, file, mediaType, token) => await client.Admin.UploadStereoToolAsync(file, "libStereoTool.so", mediaType, cancellationToken: token) },
            { "Admin.UploadCustomAssetAsync", static async (client, file, mediaType, token) => await client.Admin.UploadCustomAssetAsync("background", file, "background.png", mediaType, cancellationToken: token) },
            { "Station.UploadCustomAssetAsync", static async (client, file, mediaType, token) => await client.Station(1).UploadCustomAssetAsync("background", file, "background.png", mediaType, cancellationToken: token) },
            { "Station.UploadFallbackAsync", static async (client, file, mediaType, token) => await client.Station(1).UploadFallbackAsync(file, "fallback.mp3", mediaType, cancellationToken: token) },
            { "Broadcasting.ImportLiquidsoapConfigAsync", static async (client, file, mediaType, token) => await client.Station(1).Broadcasting.ImportLiquidsoapConfigAsync(file, "liquidsoap.liq", mediaType, cancellationToken: token) },
            { "Broadcasting.UploadStereoToolConfigAsync", static async (client, file, mediaType, token) => await client.Station(1).Broadcasting.UploadStereoToolConfigAsync(file, "stereotool.sts", mediaType, cancellationToken: token) },
            { "Media.UploadAsync", static async (client, file, mediaType, token) => await client.Station(1).Media.UploadAsync(file, "song.mp3", mediaType: mediaType, cancellationToken: token) },
            { "Media.UploadArtAsync", static async (client, file, mediaType, token) => await client.Station(1).Media.UploadArtAsync("unique", file, "cover.png", mediaType, cancellationToken: token) },
            { "Media.PreviewBulkImportAsync", static async (client, file, mediaType, token) => await client.Station(1).Media.PreviewBulkImportAsync(file, "media.csv", mediaType, cancellationToken: token) },
            { "Media.ImportBulkAsync", static async (client, file, mediaType, token) => await client.Station(1).Media.ImportBulkAsync(file, "media.csv", mediaType, cancellationToken: token) },
            { "MountPoints.UploadIntroAsync", static async (client, file, mediaType, token) => await client.Station(1).MountPoints.UploadIntroAsync(2, file, "intro.mp3", mediaType, cancellationToken: token) },
            { "Playlists.ImportAsync", static async (client, file, mediaType, token) => await client.Station(1).Playlists.ImportAsync(3, file, "list.pls", mediaType, token) },
            { "Playlists.ImportConfigurationAsync", static async (client, file, mediaType, token) => await client.Station(1).Playlists.ImportConfigurationAsync(file, "config.json", mediaType: mediaType, cancellationToken: token) },
            { "Podcasts.UploadArtAsync", static async (client, file, mediaType, token) => await client.Station(1).Podcasts.UploadArtAsync("podcast", file, "cover.png", mediaType, cancellationToken: token) },
            { "Podcasts.UploadEpisodeArtAsync", static async (client, file, mediaType, token) => await client.Station(1).Podcasts.UploadEpisodeArtAsync("podcast", "episode", file, "cover.png", mediaType, cancellationToken: token) },
            { "Podcasts.UploadEpisodeMediaAsync", static async (client, file, mediaType, token) => await client.Station(1).Podcasts.UploadEpisodeMediaAsync("podcast", "episode", file, "episode.mp3", mediaType, cancellationToken: token) },
            { "Streamers.UploadArtAsync", static async (client, file, mediaType, token) => await client.Station(1).Streamers.UploadArtAsync(4, file, "avatar.png", mediaType, cancellationToken: token) }
        };

    [Theory]
    [MemberData(nameof(UploadCalls))]
    public async Task AGivenMediaTypeIsTheContentTypeOfTheFilePartAsync(string method, Func<IAzuraCastClient, Stream, string?, CancellationToken, Task> upload)
    {
        ArgumentNullException.ThrowIfNull(upload);
        Assert.NotEmpty(method);
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(HttpChunkedUploadTestKit.ImportAnswer));
        await using ServiceProvider provider = CreateProvider(mockServer);
        await using MemoryStream file = new([1, 2, 3]);

        await upload(CreateClient(provider), file, MediaType, TestContext.Current.CancellationToken);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        Assert.Contains($"Content-Type: {MediaType}", Encoding.Latin1.GetString(request.Body), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(UploadCalls))]
    public async Task AMediaTypeThatIsNotValidIsRejectedBeforeAnythingIsSentAsync(string method, Func<IAzuraCastClient, Stream, string?, CancellationToken, Task> upload)
    {
        ArgumentNullException.ThrowIfNull(upload);
        Assert.NotEmpty(method);
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(HttpChunkedUploadTestKit.ImportAnswer));
        await using ServiceProvider provider = CreateProvider(mockServer);
        IAzuraCastClient client = CreateClient(provider);
        await using MemoryStream file = new([1, 2, 3]);

        await Assert.AllAsync(InvalidMediaTypes, async invalid =>
        {
            ArgumentException exception = await Assert.ThrowsAnyAsync<ArgumentException>(async () => await upload(client, file, invalid, TestContext.Current.CancellationToken));

            Assert.Equal("mediaType", exception.ParamName);
        });
        Assert.Empty(mockServer.Seen);
        Assert.True(file.CanRead);
    }

    [Fact]
    public void EveryPublicMethodThatTakesAStreamTakesAMediaTypeBeforeTheTokenAndAnOptionalProgress()
    {
        ParameterInfo[][] uploads = [.. ClientMethods().Select(static method => method.GetParameters()).Where(static parameters => parameters.Any(static parameter => parameter.ParameterType == typeof(Stream)))];

        Assert.Equal(UploadCalls.Count, uploads.Length);
        Assert.All(uploads, static parameters =>
        {
            // The imports of a playlist never go in chunks, so they take no progress object.
            ParameterInfo[] beforeProgress = (parameters[^1].ParameterType == typeof(IProgress<long>))
                ? parameters[..^1]
                : parameters;

            ParameterInfo mediaType = beforeProgress[^2];
            Assert.Equal("mediaType", mediaType.Name);
            Assert.Equal(typeof(string), mediaType.ParameterType);
            Assert.True(mediaType.HasDefaultValue);
            Assert.Null(mediaType.DefaultValue);
            Assert.Equal(typeof(CancellationToken), beforeProgress[^1].ParameterType);
        });
    }

    private static IEnumerable<MethodInfo> ClientMethods()
        => typeof(IAzuraCastClient).Assembly.GetExportedTypes()
            .Where(static type => type == typeof(IAzuraCastStation) || (type.IsInterface && type.Name.StartsWith("IAzuraCast", StringComparison.Ordinal) && type.Name.EndsWith("Api", StringComparison.Ordinal)))
            .SelectMany(static type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));

    private static ServiceProvider CreateProvider(FakeHttpHandler server)
    {
        ServiceCollection services = [];
        services.AddAzuraCastClientFactory(RootTestKit.Server(server));
        return services.BuildServiceProvider();
    }

    private static IAzuraCastClient CreateClient(ServiceProvider provider)
        => provider.GetRequiredService<IAzuraCastClientFactory>().Create(new AzuraCastConnection(RecordedAzuraCastClient.BaseAddress, RecordedAzuraCastClient.Key));
}
