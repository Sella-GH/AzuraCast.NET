using System.Net;

using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Samples.Console;

/// <summary>
/// The log events of the sample, which carry no key and no host.
/// </summary>
internal static partial class Logging
{
    [LoggerMessage(EventId = 100, EventName = "NowPlayingRead", Level = LogLevel.Information, Message = "Now playing: {StationCount} station(s)")]
    public static partial void NowPlayingRead(this ILogger<SampleService> logger, int stationCount);

    [LoggerMessage(EventId = 101, EventName = "StationNowPlaying", Level = LogLevel.Information, Message = "Station {StationId} {StationName} has {Listeners} listener(s), now playing {Song}")]
    public static partial void StationNowPlaying(this ILogger<SampleService> logger, long stationId, string stationName, long listeners, string? song);

    [LoggerMessage(EventId = 102, EventName = "AccountRead", Level = LogLevel.Information, Message = "The key belongs to user {UserId} with {RoleCount} role(s)")]
    public static partial void AccountRead(this ILogger<SampleService> logger, long userId, int roleCount);

    [LoggerMessage(EventId = 103, EventName = "StationRead", Level = LogLevel.Information, Message = "Station {StationId} {StationName} has {ScheduleCount} schedule entries and {MediaCount} media file(s)")]
    public static partial void StationRead(this ILogger<SampleService> logger, long stationId, string stationName, int scheduleCount, int mediaCount);

    [LoggerMessage(EventId = 104, EventName = "AdminRead", Level = LogLevel.Information, Message = "The installation has {UserCount} user(s)")]
    public static partial void AdminRead(this ILogger<SampleService> logger, int userCount);

    [LoggerMessage(EventId = 105, EventName = "DownloadRead", Level = LogLevel.Information, Message = "Downloaded a file of {ContentType} with the announced length {ContentLength} and dropped it")]
    public static partial void DownloadRead(this ILogger<SampleService> logger, long? contentLength, string? contentType);

    [LoggerMessage(EventId = 107, EventName = "NoMedia", Level = LogLevel.Information, Message = "Station {StationId} has no media file, so the download is skipped")]
    public static partial void NoMedia(this ILogger<SampleService> logger, long stationId);

    [LoggerMessage(EventId = 106, EventName = "NoStations", Level = LogLevel.Warning, Message = "The public now-playing list holds no station, so the station read and the download are skipped")]
    public static partial void NoStations(this ILogger<SampleService> logger);

    [LoggerMessage(EventId = 200, EventName = "PermissionDenied", Level = LogLevel.Warning, Message = "The key may not read the {Area}, so the sample goes on (status {StatusCode}, error type {ErrorType})")]
    public static partial void PermissionDenied(this ILogger<SampleService> logger, string area, HttpStatusCode? statusCode, string? errorType);

    [LoggerMessage(EventId = 203, EventName = "Cancelled", Level = LogLevel.Warning, Message = "The sample was cancelled")]
    public static partial void Cancelled(this ILogger<SampleService> logger);

    [LoggerMessage(EventId = 201, EventName = "AuthenticationFailed", Level = LogLevel.Error, Message = "The instance rejected the API key (status {StatusCode}, error type {ErrorType})")]
    public static partial void AuthenticationFailed(this ILogger<SampleService> logger, HttpStatusCode? statusCode, string? errorType);

    [LoggerMessage(EventId = 202, EventName = "CallFailed", Level = LogLevel.Error, Message = "The call {Method} {RequestPath} failed (status {StatusCode}, error type {ErrorType})")]
    public static partial void CallFailed(this ILogger<SampleService> logger, string? method, string? requestPath, HttpStatusCode? statusCode, string? errorType);

    [LoggerMessage(EventId = 204, EventName = "DownloadBroke", Level = LogLevel.Error, Message = "The download broke off while it was read")]
    public static partial void DownloadBroke(this ILogger<SampleService> logger);
}
