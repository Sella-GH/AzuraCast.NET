using System;

using AzuraCast.Api.PublicApi.NowPlaying;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// A record of an application that holds a model of the library.
/// </summary>
internal sealed record class ApplicationCacheEntry
{
    public required DateTimeOffset StoredAt { get; init; }
    public required AzuraCastNowPlaying NowPlaying { get; init; }
}
