using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A fake server with recorded answers for the ordinary calls and a script of connections for the live feed, which records how each connection was asked for.
/// </summary>
internal sealed class FakeLiveFeedHandler : DelegatingHandler
{
    public const string FeedPath = "/api/live/nowplaying/sse";
    public const string EventStream = $"{MediaTypeNames.Text.EventStream}; charset=utf-8";

    private readonly Queue<Func<CancellationToken, Task<HttpResponseMessage>>> _connections = [];
    private readonly List<LiveFeedRequest> _requests = [];
    private readonly Lock _gate = new();

    public FakeLiveFeedHandler(IEnumerable<RecordedFixture> fixtures)
    {
        ArgumentNullException.ThrowIfNull(fixtures);

        InnerHandler = new RecordedResponseHandler(fixtures);
    }

    /// <summary>
    /// Gets the requests to the live feed so far.
    /// </summary>
    public IReadOnlyList<LiveFeedRequest> Requests
    {
        get
        {
            lock (_gate)
            {
                return [.. _requests];
            }
        }
    }

    /// <summary>
    /// Scripts the next connection, which answers with a stream that the test writes into and disposes.
    /// </summary>
    public void Enqueue(FakeLiveFeedStream stream)
        => Enqueue(_ => Task.FromResult(Streaming(stream, EventStream)));

    /// <summary>
    /// Scripts the next connection with a function of the test.
    /// </summary>
    public void Enqueue(Func<CancellationToken, Task<HttpResponseMessage>> connection)
    {
        lock (_gate)
        {
            _connections.Enqueue(connection);
        }
    }

    /// <summary>
    /// Scripts the next connection, which answers with a text and ends the stream.
    /// </summary>
    public void EnqueueEnding(string text)
        => Enqueue(_ => Task.FromResult(Streaming(FakeLiveFeedStream.Ending(text), EventStream)));

    /// <summary>
    /// Scripts the next connection, which sends its headers after a time on the clock and then answers with a text and ends the stream.
    /// </summary>
    public void EnqueueEndingAfter(TimeProvider clock, TimeSpan delay, string text)
        => Enqueue(async cancellationToken =>
        {
            await Task.Delay(delay, clock, cancellationToken);
            return Streaming(FakeLiveFeedStream.Ending(text), EventStream);
        });

    /// <summary>
    /// Scripts the next connection, which answers with a text of another media type than an event stream.
    /// </summary>
    public void EnqueueOther(string contentType, string text)
        => Enqueue(_ => Task.FromResult(Streaming(FakeLiveFeedStream.Ending(text), contentType)));

    /// <summary>
    /// Scripts the next connection, which answers with an error status, no body and, when given, a <c language="text">Retry-After</c> header.
    /// </summary>
    public void EnqueueStatus(HttpStatusCode status, TimeSpan? retryAfter = null)
        => Enqueue(_ =>
        {
            HttpResponseMessage response = new(status);
            if (retryAfter is { } wait)
                response.Headers.RetryAfter = new RetryConditionHeaderValue(wait);

            return Task.FromResult(response);
        });

#pragma warning disable CA2000 // The response owns its content, and the client that receives it disposes both (2026-12-13).
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Uri uri = request.RequestUri ?? throw new InvalidOperationException("The request has no URI.");
        return (string.Equals(uri.AbsolutePath, FeedPath, StringComparison.Ordinal))
            ? await ServeFeedAsync(request, uri, cancellationToken)
            : await base.SendAsync(request, cancellationToken);
    }
#pragma warning restore CA2000

#pragma warning disable CA2000 // The response owns its content, and the client that receives it disposes both (2026-12-13).
    private static HttpResponseMessage Streaming(FakeLiveFeedStream stream, string contentType)
    {
        HttpResponseMessage response = new(HttpStatusCode.OK) { Content = new StreamContent(stream) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        return response;
    }
#pragma warning restore CA2000

#pragma warning disable CA2000 // The response owns its content, and the client that receives it disposes both (2026-12-13).
    private async Task<HttpResponseMessage> ServeFeedAsync(HttpRequestMessage request, Uri uri, CancellationToken cancellationToken)
    {
        LiveFeedRequest seen = new()
        {
            Uri = uri,
            Version = request.Version,
            VersionPolicy = request.VersionPolicy,
            Accept = request.Headers.Accept.ToString(),
            SentKey = request.Headers.Contains(RecordedAzuraCastClient.KeyHeader)
        };
        Func<CancellationToken, Task<HttpResponseMessage>>? connection;
        lock (_gate)
        {
            _requests.Add(seen);
            _ = _connections.TryDequeue(out connection);
        }

        HttpResponseMessage response = (connection is null)
            ? Streaming(FakeLiveFeedStream.Ending(string.Empty), EventStream)
            : await connection(cancellationToken);

        response.RequestMessage = request;
        return response;
    }
#pragma warning restore CA2000
}
