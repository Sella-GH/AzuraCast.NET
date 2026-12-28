using System;
using System.Collections.Generic;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// One recorded call: the request that selects it and the response it serves.
/// </summary>
public sealed class RecordedFixture
{
    /// <summary>
    /// Gets the HTTP method of the request, such as GET.
    /// </summary>
    public required string Method { get; init; }

    /// <summary>
    /// Gets the absolute path of the request with its query, without scheme and host, such as /api/stations.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>
    /// Gets the HTTP status code of the response.
    /// </summary>
    public required int Status { get; init; }

    /// <summary>
    /// Gets the content type of the response, or <see langword="null"/> when the response has none.
    /// </summary>
    public string? ContentType { get; init; }

    /// <summary>
    /// Gets the response headers a test needs, such as Retry-After.
    /// </summary>
    public IReadOnlyDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// Gets the raw response text, which keeps the quirks of the server such as [] for an empty object, or <see langword="null"/> when the response has no body.
    /// </summary>
    public string? Body { get; init; }

    /// <summary>
    /// Creates a fixture for a test that needs no recording.
    /// </summary>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="path">The absolute path of the request with its query.</param>
    /// <param name="status">The HTTP status code of the response.</param>
    /// <param name="contentType">The content type of the response, or <see langword="null"/>.</param>
    /// <param name="body">The raw response text, or <see langword="null"/>.</param>
    /// <returns>The fixture.</returns>
    public static RecordedFixture Create(string method, string path, int status, string? contentType = null, string? body = null)
        => new() { Method = method, Path = path, Status = status, ContentType = contentType, Body = body };
}
