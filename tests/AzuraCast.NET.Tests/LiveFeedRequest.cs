using System;
using System.Net.Http;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A request to the live feed as the fake server saw it.
/// </summary>
internal sealed record class LiveFeedRequest
{
    /// <summary>
    /// Gets the absolute URI with the query.
    /// </summary>
    public required Uri Uri { get; init; }

    /// <summary>
    /// Gets the HTTP version that the request asked for.
    /// </summary>
    public required Version Version { get; init; }

    /// <summary>
    /// Gets what the request allows when the server cannot serve that version.
    /// </summary>
    public required HttpVersionPolicy VersionPolicy { get; init; }

    /// <summary>
    /// Gets the Accept header.
    /// </summary>
    public required string Accept { get; init; }

    /// <summary>
    /// Gets a value indicating whether the request carried a key header.
    /// </summary>
    public required bool SentKey { get; init; }
}
