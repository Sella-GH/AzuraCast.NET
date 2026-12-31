using System;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.PublicApi.NowPlaying.Live;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The event stream of the server: a GET request without the key that prefers HTTP/2, an answer that must be an event stream, and the errors of the tree.
/// </summary>
public sealed class HttpEventStreamTests
{
    private const string Events = "data: first\n\ndata: second\n\n";
    private static readonly Uri Address = new($"https://{ResponseAnonymiser.Host}{FakeLiveFeedHandler.FeedPath}?{AzuraCastNowPlayingWatcher.ConnectKey}=%7B%7D");
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task TheStreamIsAGetRequestWithoutTheKeyThatPrefersHttp2Async()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, Events));
        using HttpTestHost host = new(mockServer);

        await using AzuraCastDownload stream = await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(HttpVersion.Version20, request.Version);
        Assert.Equal(HttpVersionPolicy.RequestVersionOrLower, request.VersionPolicy);
        Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Equal(MediaTypeNames.Text.EventStream, request.Header("Accept"));
        Assert.Equal(Address.PathAndQuery, request.Uri.PathAndQuery);
    }

    [Fact]
    public async Task TheMediaTypeIsComparedWithoutCaseAndWithoutParametersAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, "TEXT/Event-Stream", Events);
        using HttpTestHost host = new(stubServer);

        await using AzuraCastDownload stream = await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken);

        Assert.NotNull(stream.Stream);
    }

    [Fact]
    public async Task AnAnswerThatIsNoEventStreamIsAResponseFormatErrorAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.Html, "<html></html>");
        using HttpTestHost host = new(stubServer);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken));

        Assert.Equal($"GET {FakeLiveFeedHandler.FeedPath} answered 200 with text/html instead of an event stream.", exception.Message);
        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Equal(FakeLiveFeedHandler.FeedPath, exception.RequestPath);
    }

    [Fact]
    public async Task HeadersThatTakeLongerThanTheConnectTimeoutAreATransportErrorAsync()
    {
        FakeHttpTimerClock stubClock = new();
        TimeSpan connectTimeout = TimeSpan.FromMilliseconds(100);
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        using HttpTestHost host = new(stubServer, timeProvider: stubClock);

        Task<Exception?> failure = Record.ExceptionAsync(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, connectTimeout, TestContext.Current.CancellationToken)).AsTask();
        await stubClock.WaitForTimerAsync(connectTimeout);
        stubClock.Advance(connectTimeout);

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.Equal("The connect timeout elapsed.", exception.InnerException?.Message);
    }

    [Fact]
    public async Task ACancelledTokenIsNotWrappedAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, Events));
        using HttpTestHost host = new(stubServer);
        CancellationToken cancelled = new(canceled: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, cancelled));
    }

    [Fact]
    public async Task TheArgumentsAreCheckedAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, Events);
        using HttpTestHost host = new(stubServer);

        await Assert.ThrowsAsync<ArgumentNullException>(async () => await host.Sender.SendEventStreamAsync(NullArgument.Of<AzuraCastConnection>(), Address, ConnectTimeout, TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentNullException>(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), NullArgument.Of<Uri>(), ConnectTimeout, TestContext.Current.CancellationToken));
    }
}
