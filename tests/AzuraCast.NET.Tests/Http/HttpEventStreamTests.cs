using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Public.NowPlaying.Live;
using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The event stream of the server: a GET request without the key that prefers HTTP/2, an answer that must be an event stream, and the errors of the tree.
/// </summary>
public sealed class HttpEventStreamTests
{
    private const string Events = "data: first\n\ndata: second\n\n";
    private static readonly Uri Address = new($"https://{ResponseAnonymiser.Host}{LiveFeedHandler.FeedPath}?{AzuraCastNowPlayingWatcher.ConnectKey}=%7B%7D");
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public async Task TheStreamIsAGetRequestWithoutTheKeyThatPrefersHttp2Async()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, Events));
        using HttpTestHost host = new(server);

        await using AzuraCastDownload stream = await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken);

        HttpSeenRequest request = Assert.Single(server.Seen);
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal(HttpVersion.Version20, request.Version);
        Assert.Equal(HttpVersionPolicy.RequestVersionOrLower, request.VersionPolicy);
        Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Equal(MediaTypeNames.Text.EventStream, request.Header("Accept"));
        Assert.Equal(Address.PathAndQuery, request.Uri.PathAndQuery);
    }

    [Fact]
    public async Task TheEventsCanBeReadFromTheStreamAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, Events));
        using HttpTestHost host = new(server);

        await using AzuraCastDownload stream = await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken);
        using StreamReader reader = new(stream.Stream);
        string? first = await reader.ReadLineAsync(TestContext.Current.CancellationToken);
        await reader.ReadLineAsync(TestContext.Current.CancellationToken);
        string? second = await reader.ReadLineAsync(TestContext.Current.CancellationToken);

        Assert.Equal("data: first", first);
        Assert.Equal("data: second", second);
        Assert.Equal(MediaTypeNames.Text.EventStream, stream.ContentType);
    }

    [Theory]
    [InlineData(LiveFeedHandler.EventStream)]
    [InlineData("TEXT/Event-Stream")]
    public async Task TheMediaTypeIsComparedWithoutCaseAndWithoutParametersAsync(string contentType)
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(HttpStatusCode.OK, contentType, Events);
        using HttpTestHost host = new(server);

        await using AzuraCastDownload stream = await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken);

        Assert.NotNull(stream.Stream);
    }

    [Fact]
    public async Task AnAnswerThatIsNoEventStreamIsAResponseFormatErrorAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.Html, "<html></html>");
        using HttpTestHost host = new(server);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken));

        Assert.Equal($"GET {LiveFeedHandler.FeedPath} answered 200 with text/html instead of an event stream.", exception.Message);
        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Equal(LiveFeedHandler.FeedPath, exception.RequestPath);
    }

    [Fact]
    public async Task AnErrorStatusIsMappedLikeAnyOtherErrorAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, """{"code":404,"type":"NotFoundException","message":"No such stream.","formatted_message":"No such stream.","extra_data":[],"success":false}""");
        using HttpTestHost host = new(server);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, TestContext.Current.CancellationToken));

        Assert.Equal($"GET {LiveFeedHandler.FeedPath} answered 404 (NotFoundException): No such stream.", exception.Message);
        Assert.DoesNotContain(AzuraCastNowPlayingWatcher.ConnectKey, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task HeadersThatTakeLongerThanTheConnectTimeoutAreATransportErrorAsync()
    {
        HttpTimerClock clock = new();
        TimeSpan connectTimeout = TimeSpan.FromMilliseconds(100);
        using HttpFakeHandler server = HttpFakeHandler.NeverAnswering();
        using HttpTestHost host = new(server, timeProvider: clock);

        Task<Exception?> failure = Record.ExceptionAsync(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, connectTimeout, TestContext.Current.CancellationToken)).AsTask();
        await clock.WaitForTimerAsync(connectTimeout);
        clock.Advance(connectTimeout);

        AzuraCastTransportException exception = Assert.IsType<AzuraCastTransportException>(await failure);
        Assert.Contains("timed out", exception.Message, StringComparison.Ordinal);
        Assert.Equal("The connect timeout elapsed.", exception.InnerException?.Message);
    }

    [Fact]
    public async Task ACancelledTokenIsNotWrappedAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Respond(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, Events));
        using HttpTestHost host = new(server);
        CancellationToken cancelled = new(canceled: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), Address, ConnectTimeout, cancelled));
    }

    [Fact]
    public async Task TheArgumentsAreCheckedAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, Events);
        using HttpTestHost host = new(server);

        await Assert.ThrowsAsync<ArgumentNullException>(async () => await host.Sender.SendEventStreamAsync(NullArgument.Of<AzuraCastConnection>(), Address, ConnectTimeout, TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentNullException>(async () => await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), NullArgument.Of<Uri>(), ConnectTimeout, TestContext.Current.CancellationToken));
    }
}
