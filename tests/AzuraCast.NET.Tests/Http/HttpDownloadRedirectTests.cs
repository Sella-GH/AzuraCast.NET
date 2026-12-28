using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A download of a GET or HEAD request follows a redirect to its own origin without the key and nothing else, within one budget, and every error names the request that the caller made.
/// </summary>
public sealed class HttpDownloadRedirectTests
{
    private const string ArtPath = "/api/station/1/art/abc";
    private const string RedirectedPath = "/static/a.png";

    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(303)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task EveryRedirectStatusIsFollowedAsync(int status)
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedKit.Redirect(ArtPath, $"https://{ResponseAnonymiser.Host}{RedirectedPath}", status), RecordedKit.CreateImage(RedirectedPath));

        await using AzuraCastDownload download = await recorded.Client.PublicApi.Stations.DownloadMediaArtAsync(1, "abc", TestContext.Current.CancellationToken);

        Assert.Equal("PNG-BYTES", await StreamText.ReadAsync(download.Stream));
    }

    [Theory]
    [InlineData("https://cdn.example/a.png")]
    [InlineData($"http://{ResponseAnonymiser.Host}/a.png")]
    [InlineData("//evil.example/a.png")]
    [InlineData($"https://{ResponseAnonymiser.Host}:8443/a.png")]
    public async Task ARedirectToAnotherOriginIsNotFollowedAsync(string location)
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedKit.Redirect(ArtPath, location));

        AzuraCastApiException exception = await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await recorded.Client.PublicApi.Stations.DownloadMediaArtAsync(1, "abc", TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.Found, exception.StatusCode);
        Assert.Single(recorded.Handler.ReceivedRequests());
    }

    [Fact]
    public async Task ARedirectLoopStopsAfterTheLimitAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedKit.Redirect(ArtPath, ArtPath));

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await recorded.Client.PublicApi.Stations.DownloadMediaArtAsync(1, "abc", TestContext.Current.CancellationToken));

        Assert.Equal(AzuraCastRedirectFollower.MaxRedirects + 1, recorded.Handler.ReceivedRequests().Count);
    }

    [Fact]
    public async Task AnAnswerWithARedirectStatusAndNoLocationIsAnErrorAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedFixture.Create("GET", ArtPath, 302, RecordedKit.HtmlType, "Found"));

        AzuraCastApiException exception = await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await recorded.Client.PublicApi.Stations.DownloadMediaArtAsync(1, "abc", TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.Found, exception.StatusCode);
        Assert.Single(recorded.Handler.ReceivedRequests());
    }

    [Fact]
    public async Task ARedirectToAnotherOriginIsLoggedWithoutItsLocationAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => Moved("https://cdn.example/secret-name.png"));
        using HttpTestHost host = new(stubServer);

        await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await DownloadAsync(host, TestContext.Current.CancellationToken));

        FakeLogRecord record = Assert.Single(host.Logs.GetSnapshot(), static record => record.Id.Id is 1004);
        Assert.Equal(LogLevel.Warning, record.Level);
        Assert.Contains($"GET {HttpTestHost.DownloadPath}", record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("cdn.example", record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("secret-name", record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("secret.mp3", record.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ASameOriginHopIsFollowedWithoutTheKeyAndTheNextHopToAnotherOriginIsNotAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request =>
        {
            string target = (IsAt(request, RedirectedPath)) ? "https://cdn.example/b.png" : RedirectedPath;

            return Moved(target);
        });
        using HttpTestHost host = new(mockServer);

        AzuraCastApiException exception = await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await DownloadAsync(host, TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.Found, exception.StatusCode);
        Assert.Equal(2, mockServer.Seen.Count);
        Assert.Equal(HttpTestHost.Key, mockServer.Seen[0].Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Null(mockServer.Seen[1].Header(RecordedAzuraCastClient.KeyHeader));
    }

    [Fact]
    public async Task ExactlyTheLimitOfRedirectsIsFollowedWithoutTheKeyAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request =>
        {
            int hop = (request.Uri.AbsolutePath.StartsWith("/hop", StringComparison.Ordinal))
                ? int.Parse(request.Uri.AbsolutePath.AsSpan(4), CultureInfo.InvariantCulture)
                : 0;

            return (hop == AzuraCastRedirectFollower.MaxRedirects)
                ? FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Image.Png, "PNG")
                : Moved(string.Create(CultureInfo.InvariantCulture, $"/hop{hop + 1}"));
        });
        using HttpTestHost host = new(mockServer);

        await using AzuraCastDownload download = await DownloadAsync(host, TestContext.Current.CancellationToken);

        Assert.Equal(AzuraCastRedirectFollower.MaxRedirects + 1, mockServer.Seen.Count);
        Assert.Equal(HttpTestHost.Key, mockServer.Seen[0].Header(RecordedAzuraCastClient.KeyHeader));
        Assert.All(mockServer.Seen.Skip(1), static request => Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader)));
        Assert.Equal("PNG", await StreamText.ReadAsync(download.Stream));
    }

    [Fact]
    public async Task AnInsecureConnectionKeepsTheHopWithoutTheKeyAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request => (IsAt(request, RedirectedPath))
            ? FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Image.Png, "PNG")
            : Moved(RedirectedPath));

        using HttpTestHost host = new(mockServer);
        AzuraCastConnection connection = new(new Uri($"http://{ResponseAnonymiser.Host}/"), HttpTestHost.Key, allowInsecureHttp: true);

        await using AzuraCastDownload download = await DownloadAsync(host, connection, TestContext.Current.CancellationToken);

        Assert.Equal(2, mockServer.Seen.Count);
        Assert.Equal(HttpTestHost.Key, mockServer.Seen[0].Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Equal("http", mockServer.Seen[1].Uri.Scheme);
        Assert.Null(mockServer.Seen[1].Header(RecordedAzuraCastClient.KeyHeader));
    }

    [Fact]
    public async Task AnInternationalHostIsFollowedToItsPunycodeFormAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request => (IsAt(request, RedirectedPath))
            ? FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Image.Png, "PNG")
            : Moved("https://xn--bcher-kva.example/static/a.png"));

        using HttpTestHost host = new(mockServer);
        AzuraCastConnection connection = HttpTestHost.CreateConnection(host: "b\u00fccher.example", apiKey: HttpTestHost.Key);

        await using AzuraCastDownload download = await DownloadAsync(host, connection, TestContext.Current.CancellationToken);

        Assert.Equal(2, mockServer.Seen.Count);
        Assert.Null(mockServer.Seen[1].Header(RecordedAzuraCastClient.KeyHeader));
    }

    [Fact]
    public async Task ARequestThatIsNeitherGetNorHeadIsNotRedirectedAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => Moved(RedirectedPath));
        using HttpTestHost host = new(mockServer);
        AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> description = HttpTestDescriptions.Describe<AzuraCastBinaryContent>("export", HttpMethod.Post, "/export", AzuraCastResponseKind.Binary);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> request = new(description);

        AzuraCastApiException exception = await Assert.ThrowsAnyAsync<AzuraCastApiException>(async () => await host.Sender.SendDownloadAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.Found, exception.StatusCode);
        Assert.Equal(HttpMethod.Post, exception.Method);
        Assert.Single(mockServer.Seen);
    }

    [Fact]
    public async Task AHeadRequestFollowsARedirectAsAHeadRequestAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request => (IsAt(request, RedirectedPath))
            ? FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Image.Png, "PNG")
            : Moved(RedirectedPath));

        using HttpTestHost host = new(mockServer);
        AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastBinaryContent> description = HttpTestDescriptions.Describe<AzuraCastBinaryContent>("probe", HttpMethod.Head, "/probe", AzuraCastResponseKind.Binary);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> request = new(description);

        await using AzuraCastDownload download = await host.Sender.SendDownloadAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.Equal(2, mockServer.Seen.Count);
        Assert.All(mockServer.Seen, static request => Assert.Equal(HttpMethod.Head, request.Method));
    }

    [Fact]
    public async Task AnErrorAfterAHopNamesTheRequestTheCallerMadeAndRedactsItsQueryAsync()
    {
        using FakeHttpDisposeTrackingContent mockFirst = new();
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(request => (IsAt(request, RedirectedPath))
            ? FakeHttpHandler.Respond(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, """{"code":404,"type":"NotFoundException","message":"No file at ?file=secret.mp3 here.","formatted_message":"No file at ?file=secret.mp3 here.","extra_data":[],"success":false}""")
            : Moved(RedirectedPath, mockFirst));

        using HttpTestHost host = new(stubServer);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await DownloadAsync(host, TestContext.Current.CancellationToken));

        AssertNamesTheCallersRequest(exception);
        Assert.DoesNotContain("secret.mp3", exception.Message, StringComparison.Ordinal);
        Assert.True(mockFirst.IsDisposed);
    }

    [Fact]
    public async Task AStalledErrorBodyAfterAHopNamesTheRequestTheCallerMadeAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(StallTheErrorBodyAfterAHop);
        using HttpTestHost host = new(stubServer, bodyTimeout: TimeSpan.FromMilliseconds(150));

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await DownloadAsync(host, TestContext.Current.CancellationToken));

        AssertNamesTheCallersRequest(exception);
    }

    [Fact]
    public async Task ATransportFailureOnAHopNamesTheRequestTheCallerMadeAndDisposesTheAnswerBeforeAsync()
    {
        using FakeHttpDisposeTrackingContent mockFirst = new();
        using FakeHttpHandler stubServer = new((request, _) => Task.FromResult((IsAt(request, RedirectedPath))
            ? throw new IOException("The connection was reset.")
            : Moved(RedirectedPath, mockFirst)));

        using HttpTestHost host = new(stubServer);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await DownloadAsync(host, TestContext.Current.CancellationToken));

        AssertNamesTheCallersRequest(exception);
        Assert.True(mockFirst.IsDisposed);
    }

    [Fact]
    public async Task TheCallersCancellationOnAHopPassesThroughAndDisposesTheAnswerBeforeAsync()
    {
        using CancellationTokenSource cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        using FakeHttpDisposeTrackingContent mockFirst = new();
        using FakeHttpHandler stubServer = new(async (request, cancellationToken) => await CancelOnTheHopAsync(request, mockFirst, cancellation, cancellationToken));
        using HttpTestHost host = new(stubServer);

        Exception? exception = await Record.ExceptionAsync(async () => await DownloadAsync(host, HttpTestHost.CreateConnection(apiKey: HttpTestHost.Key), cancellation.Token));

        Assert.IsType<OperationCanceledException>(exception, exactMatch: false);
        Assert.True(mockFirst.IsDisposed);
    }

    [Fact]
    public async Task EveryAnswerOfTheChainButTheLastIsDisposedWhenTheDownloadReturnsAsync()
    {
        using FakeHttpDisposeTrackingContent mockFirst = new();
        using FakeHttpDisposeTrackingContent mockSecond = new();
        using FakeHttpDisposeTrackingContent mockLast = new([1, 2, 3]);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(request => AnswerTheChain(request, mockFirst, mockSecond, mockLast));
        using HttpTestHost host = new(stubServer);

        await using (await DownloadAsync(host, TestContext.Current.CancellationToken))
        {
            Assert.True(mockFirst.IsDisposed);
            Assert.True(mockSecond.IsDisposed);
            Assert.False(mockLast.IsDisposed);
        }

        Assert.True(mockLast.IsDisposed);
    }

    [Fact]
    public async Task TheWholeChainSharesOneTransferTimeoutAsync()
    {
        FakeTimeProvider stubClock = new(DateTimeOffset.UnixEpoch);
        using FakeHttpDisposeTrackingContent mockFirst = new();
        using FakeHttpHandler mockServer = new(async (request, cancellationToken) =>
        {
            stubClock.Advance(TimeSpan.FromSeconds(40));
            return (IsAt(request, RedirectedPath))
                ? await FakeHttpHandler.StallAsync(cancellationToken)
                : Moved(RedirectedPath, mockFirst);
        });
        using HttpTestHost host = new(mockServer, timeProvider: stubClock, transferTimeout: TimeSpan.FromSeconds(60));

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await DownloadAsync(host, TestContext.Current.CancellationToken));

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        AssertNamesTheCallersRequest(exception);
        Assert.Equal(2, mockServer.Seen.Count);
        Assert.True(mockFirst.IsDisposed);
    }

    private static HttpResponseMessage StallTheErrorBodyAfterAHop(HttpSeenRequest request)
    {
        if (!IsAt(request, RedirectedPath))
            return Moved(RedirectedPath);

        HttpResponseMessage response = HttpTestHost.CreateStalledAnswer();
        response.StatusCode = HttpStatusCode.NotFound;
        return response;
    }

    private static async Task<HttpResponseMessage> CancelOnTheHopAsync(HttpSeenRequest request, HttpContent first, CancellationTokenSource cancellation, CancellationToken cancellationToken)
    {
        if (!IsAt(request, RedirectedPath))
            return Moved(RedirectedPath, first);

        await cancellation.CancelAsync();
        return await FakeHttpHandler.StallAsync(cancellationToken);
    }

    private static HttpResponseMessage AnswerTheChain(HttpSeenRequest request, HttpContent first, HttpContent second, HttpContent last)
    {
        if (IsAt(request, "/last"))
        {
            HttpResponseMessage response = new(HttpStatusCode.OK) { Content = last };
            response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(MediaTypeNames.Image.Png);
            return response;
        }

        return (IsAt(request, RedirectedPath)) ? Moved("/last", second) : Moved(RedirectedPath, first);
    }

    private static void AssertNamesTheCallersRequest(AzuraCastException exception)
    {
        Assert.Equal(HttpMethod.Get, exception.Method);
        Assert.Equal(HttpTestHost.DownloadPath, exception.RequestPath);
    }

    private static HttpResponseMessage Moved(string location, HttpContent? content = null)
        => FakeHttpHandler.Redirect(new Uri(location, UriKind.RelativeOrAbsolute), content);

    private static bool IsAt(HttpSeenRequest request, string path)
        => string.Equals(request.Uri.AbsolutePath, path, StringComparison.Ordinal);

    private static async Task<AzuraCastDownload> DownloadAsync(HttpTestHost host, CancellationToken cancellationToken)
        => await DownloadAsync(host, HttpTestHost.CreateConnection(apiKey: HttpTestHost.Key), cancellationToken);

    private static async Task<AzuraCastDownload> DownloadAsync(HttpTestHost host, AzuraCastConnection connection, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> request = new(StationsMediaOperations.GetStationFileDownload);
        request.With("station_id", 1).With("file", "secret.mp3");
        return await host.Sender.SendDownloadAsync(connection, request, cancellationToken);
    }
}
