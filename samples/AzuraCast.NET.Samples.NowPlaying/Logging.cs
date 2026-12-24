using System.Collections.Generic;
using System.Net;

using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Samples.NowPlaying;

/// <summary>
/// The log events of the sample, which carry no key and no host.
/// </summary>
internal static partial class Logging
{
    [LoggerMessage(EventId = 100, EventName = "WatchStarted", Level = LogLevel.Information, Message = "Watching {StationCount} station(s), stop with Ctrl+C")]
    public static partial void WatchStarted(this ILogger<WatchService> logger, int stationCount);

    [LoggerMessage(EventId = 101, EventName = "Updated", Level = LogLevel.Information, Message = "Station {Station} plays {Song} (triggers: {Triggers})")]
    public static partial void Updated(this ILogger<WatchService> logger, string station, string? song, IReadOnlyList<string> triggers);

    [LoggerMessage(EventId = 102, EventName = "WatchStopped", Level = LogLevel.Information, Message = "The watch has stopped")]
    public static partial void WatchStopped(this ILogger<WatchService> logger);

    [LoggerMessage(EventId = 200, EventName = "WatchFailed", Level = LogLevel.Error, Message = "The watch failed (status {StatusCode}, error type {ErrorType})")]
    public static partial void WatchFailed(this ILogger<WatchService> logger, HttpStatusCode? statusCode, string? errorType);
}
