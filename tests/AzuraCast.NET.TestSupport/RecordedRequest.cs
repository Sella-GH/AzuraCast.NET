using System;
using System.Collections.Generic;
using System.Net.Http;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// A request that a <see cref="RecordedResponseHandler"/> received.
/// </summary>
/// <param name="method">The HTTP method.</param>
/// <param name="uri">The request URI as the client sent it.</param>
/// <param name="headers">The request headers and the content headers by name.</param>
/// <param name="body">The request body as text, or <see langword="null"/> when the request had none.</param>
public sealed class RecordedRequest(HttpMethod method, Uri? uri, IReadOnlyDictionary<string, IReadOnlyList<string>> headers, string? body)
{
    /// <summary>
    /// Gets the HTTP method.
    /// </summary>
    public HttpMethod Method { get; } = method;

    /// <summary>
    /// Gets the request URI as the client sent it.
    /// </summary>
    public Uri? Uri { get; } = uri;

    /// <summary>
    /// Gets the request headers and the content headers by name, compared without regard to case.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Headers { get; } = headers;

    /// <summary>
    /// Gets the request body as text, or <see langword="null"/> when the request had none.
    /// </summary>
    public string? Body { get; } = body;
}
