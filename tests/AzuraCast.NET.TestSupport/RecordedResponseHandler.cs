using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// Serves recorded responses by method and path and records every request it receives, so a test needs no server.
/// </summary>
public sealed class RecordedResponseHandler : HttpMessageHandler
{
    private readonly Dictionary<string, RecordedFixture> _fixtures = [with(StringComparer.Ordinal)];
    private readonly List<RecordedRequest> _requests = [];
    private readonly Lock _gate = new();

    /// <summary>
    /// Initialises a new instance of the <see cref="RecordedResponseHandler"/> class.
    /// </summary>
    /// <param name="fixtures">The responses to serve, where two fixtures must not share a method and path.</param>
    public RecordedResponseHandler(IEnumerable<RecordedFixture> fixtures)
    {
        ArgumentNullException.ThrowIfNull(fixtures);

        foreach (RecordedFixture fixture in fixtures)
        {
            string key = CreateKey(fixture.Method, fixture.Path);
            if (!_fixtures.TryAdd(key, fixture))
                throw new ArgumentException($"Two fixtures answer {key}.", nameof(fixtures));
        }
    }

    /// <summary>
    /// Gets a snapshot of the requests received so far, in order.
    /// </summary>
    /// <returns>The requests.</returns>
    public IReadOnlyList<RecordedRequest> ReceivedRequests()
    {
        lock (_gate)
        {
            return [.. _requests];
        }
    }

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return SendCoreAsync(request, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendCoreAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string? body = (request.Content is null) ? null : await request.Content.ReadAsStringAsync(cancellationToken);

        Dictionary<string, IReadOnlyList<string>> headers = [with(StringComparer.OrdinalIgnoreCase)];
        CopyHeaders(request.Headers, headers);
        if (request.Content is not null)
            CopyHeaders(request.Content.Headers, headers);

        lock (_gate)
        {
            _requests.Add(new RecordedRequest(request.Method, request.RequestUri, headers, body));
        }

        string path = (request.RequestUri is { IsAbsoluteUri: true } uri)
            ? uri.PathAndQuery
            : (request.RequestUri?.OriginalString ?? string.Empty);

        string key = CreateKey(request.Method.Method, path);

        // The message names the method and the path only: a header can carry a key.
        return (_fixtures.TryGetValue(key, out RecordedFixture? fixture))
            ? CreateResponse(fixture, request)
            : throw new InvalidOperationException($"No recorded response for {key}.");
    }

    private static string CreateKey(string method, string path)
        => $"{method.ToUpperInvariant()} {path}";

    private static void CopyHeaders(HttpHeaders source, Dictionary<string, IReadOnlyList<string>> target)
    {
        foreach (KeyValuePair<string, IEnumerable<string>> header in source)
        {
            target[header.Key] = [.. header.Value];
        }
    }

    private static void AddHeader(HttpResponseMessage response, string name, string value)
    {
        // A content header such as Content-Language does not belong to the response headers.
        if (response.Headers.TryAddWithoutValidation(name, value))
            return;

        response.Content.Headers.TryAddWithoutValidation(name, value);
    }

    private static HttpResponseMessage CreateResponse(RecordedFixture fixture, HttpRequestMessage request)
    {
#pragma warning disable MA0181 // The status of a fixture is the number of the HttpStatusCode (2026-12-14).
        HttpResponseMessage response = new((HttpStatusCode)fixture.Status) { RequestMessage = request };
#pragma warning restore MA0181
        if (fixture.Body is not null)
        {
            response.Content = new StringContent(fixture.Body, Encoding.UTF8);
            response.Content.Headers.ContentType = (fixture.ContentType is null)
                ? null
                : MediaTypeHeaderValue.Parse(fixture.ContentType);
        }
        else if (fixture.ContentType is not null)
        {
            response.Content = new ByteArrayContent([]);
            response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(fixture.ContentType);
        }

        foreach (KeyValuePair<string, string> header in fixture.Headers)
        {
            AddHeader(response, header.Key, header.Value);
        }

        return response;
    }
}
