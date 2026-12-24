using System;
using System.Globalization;
using System.Net.Http;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Operations;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.Logging;

/// <summary>
/// The log events of the library, in the fixed category <see cref="CategoryName"/>: the IDs 1000 to 1099 for <c language="text">Warning</c> and the mapped error answer at <c language="text">Debug</c>, 2000 to 2999 for <c language="text">Debug</c> and 3000 to 3999 for <c language="text">Trace</c>.
/// </summary>
/// <remarks>
/// No event at <c language="text">Debug</c> or above carries a host, a query, a header, a body or an API key: a request appears as its method and path only.
/// The <c language="text">Trace</c> events carry the raw data, which <see cref="AzuraCastClientOptions.LogSensitiveData"/>, or <see cref="AzuraCastSharedClientOptions.LogSensitiveData"/> for a shared client, decides, and the caller builds their text only after it has asked whether <c language="text">Trace</c> is enabled.
/// </remarks>
internal static partial class AzuraCastLog
{
    /// <summary>
    /// The category of every log event of the library.
    /// </summary>
    internal const string CategoryName = "AzuraCast.Api";
    private const string NoErrorType = "none";
    private const string NoStation = "none";
    private const string NoLength = "no length";
    private const string NoOffset = "none";
    private const string NoPing = "unknown";

    extension(ILogger logger)
    {
        internal void ErrorResponseReceived(HttpMethod method, string requestPath, int statusCode, string? errorType)
            => logger.LogErrorResponseReceived(method, requestPath, statusCode, errorType ?? NoErrorType);

        internal void ConnectionResolved(AzuraCastOperationScope scope, AzuraCastStationRef? station)
        {
            if (logger.IsEnabled(LogLevel.Debug))
                logger.LogConnectionResolved(scope, station?.PathValue ?? NoStation);
        }

        internal void DownloadOpened(HttpMethod method, string requestPath, string? contentType, long? contentLength)
        {
            if (logger.IsEnabled(LogLevel.Debug))
                logger.LogDownloadOpened(method, requestPath, contentType ?? AzuraCastMediaType.NoContentType, DescribeLength(contentLength));
        }

        internal void UploadStarted(HttpMethod method, string requestPath, string? contentType, long? contentLength)
        {
            if (logger.IsEnabled(LogLevel.Debug))
                logger.LogUploadStarted(method, requestPath, contentType ?? AzuraCastMediaType.NoContentType, DescribeLength(contentLength));
        }

        internal void LiveConnected(string requestPath, int? pingSeconds, int recovered)
        {
            if (!logger.IsEnabled(LogLevel.Debug))
                return;

            string ping = (pingSeconds is { } seconds)
                ? TimeSpan.FromSeconds(seconds).ToString("c", CultureInfo.InvariantCulture)
                : NoPing;

            logger.LogLiveConnected(requestPath, ping, recovered);
        }

        internal void LivePublicationReceived(string channel, long? offset)
        {
            if (logger.IsEnabled(LogLevel.Debug))
                logger.LogLivePublicationReceived(channel, DescribeOffset(offset));
        }

        internal void LiveDuplicateDropped(string channel, long? offset)
        {
            if (logger.IsEnabled(LogLevel.Debug))
                logger.LogLiveDuplicateDropped(channel, DescribeOffset(offset));
        }
    }

    private static string DescribeLength(long? length)
        => (length is { } bytes) ? string.Create(CultureInfo.InvariantCulture, $"{bytes} bytes") : NoLength;

    private static string DescribeOffset(long? offset)
        => (offset is { } number) ? number.ToString(CultureInfo.InvariantCulture) : NoOffset;

    [LoggerMessage(EventId = 3000, EventName = "RequestSending", Level = LogLevel.Trace, Message = "{Method} {Url} sends {Headers} and {Body}", SkipEnabledCheck = true)]
    internal static partial void RequestSending(this ILogger logger, HttpMethod method, string url, string headers, string body);

    [LoggerMessage(EventId = 3001, EventName = "ResponseHeadersReceived", Level = LogLevel.Trace, Message = "{Method} {Url} answered {StatusCode} HTTP/{Version} after {Duration} with {Headers}", SkipEnabledCheck = true)]
    internal static partial void ResponseHeadersReceived(this ILogger logger, HttpMethod method, string url, int statusCode, Version version, TimeSpan duration, string headers);

    [LoggerMessage(EventId = 3002, EventName = "ResponseBodyReceived", Level = LogLevel.Trace, Message = "The answer {StatusCode} of {Method} {Url} is {Body}", SkipEnabledCheck = true)]
    internal static partial void ResponseBodyReceived(this ILogger logger, int statusCode, HttpMethod method, string url, string body);

    [LoggerMessage(EventId = 3300, EventName = "RedirectTarget", Level = LogLevel.Trace, Message = "Hop {Hop} of {Method} {RequestPath} goes to {Target}", SkipEnabledCheck = true)]
    internal static partial void RedirectTarget(this ILogger logger, int hop, HttpMethod method, string requestPath, string target);

    [LoggerMessage(EventId = 3500, EventName = "LiveFrameReceived", Level = LogLevel.Trace, Message = "The now-playing stream {Url} received {Frame}", SkipEnabledCheck = true)]
    internal static partial void LiveFrameReceived(this ILogger logger, string url, string frame);

    [LoggerMessage(EventId = 1000, EventName = "ErrorResponseReceived", Level = LogLevel.Debug, Message = "{Method} {RequestPath} answered {StatusCode}, error type {ErrorType}")]
    private static partial void LogErrorResponseReceived(this ILogger logger, HttpMethod method, string requestPath, int statusCode, string errorType);

    [LoggerMessage(EventId = 2000, EventName = "RequestStarting", Level = LogLevel.Debug, Message = "{OperationId} sends {Method} {RequestPath} on the client {ClientName}")]
    internal static partial void RequestStarting(this ILogger logger, string operationId, HttpMethod method, string requestPath, string clientName);

    [LoggerMessage(EventId = 2001, EventName = "ResponseReceived", Level = LogLevel.Debug, Message = "{Method} {RequestPath} answered {StatusCode} after {Duration}")]
    internal static partial void ResponseReceived(this ILogger logger, HttpMethod method, string requestPath, int statusCode, TimeSpan duration);

    [LoggerMessage(EventId = 2100, EventName = "ConnectionResolved", Level = LogLevel.Debug, Message = "The resolver gave the connection for the scope {Scope} and station {Station}", SkipEnabledCheck = true)]
    private static partial void LogConnectionResolved(this ILogger logger, AzuraCastOperationScope scope, string station);

    [LoggerMessage(EventId = 2101, EventName = "InstanceOptionsReloaded", Level = LogLevel.Debug, Message = "The options of the instance {InstanceName} changed, so the next call uses them")]
    internal static partial void InstanceOptionsReloaded(this ILogger logger, string instanceName);

    [LoggerMessage(EventId = 2200, EventName = "RetryScheduled", Level = LogLevel.Debug, Message = "{Method} {RequestPath} is retried in {Delay} as attempt {Attempt} after {Cause}", SkipEnabledCheck = true)]
    internal static partial void RetryScheduled(this ILogger logger, HttpMethod method, string requestPath, TimeSpan delay, int attempt, string cause);

    [LoggerMessage(EventId = 2201, EventName = "CircuitOpened", Level = LogLevel.Debug, Message = "The circuit opened for {BreakDuration} after {Method} {RequestPath} failed with {Cause}", SkipEnabledCheck = true)]
    internal static partial void CircuitOpened(this ILogger logger, TimeSpan breakDuration, HttpMethod method, string requestPath, string cause);

    [LoggerMessage(EventId = 2202, EventName = "CircuitHalfOpened", Level = LogLevel.Debug, Message = "The circuit is half open, so {Method} {RequestPath} tests it", SkipEnabledCheck = true)]
    internal static partial void CircuitHalfOpened(this ILogger logger, HttpMethod method, string requestPath);

    [LoggerMessage(EventId = 2203, EventName = "CircuitClosed", Level = LogLevel.Debug, Message = "The circuit closed after {Method} {RequestPath} succeeded", SkipEnabledCheck = true)]
    internal static partial void CircuitClosed(this ILogger logger, HttpMethod method, string requestPath);

    [LoggerMessage(EventId = 2204, EventName = "TimeoutElapsed", Level = LogLevel.Debug, Message = "{Method} {RequestPath} ran out of the {TimeoutName} of {Timeout}", SkipEnabledCheck = true)]
    internal static partial void TimeoutElapsed(this ILogger logger, HttpMethod method, string requestPath, string timeoutName, TimeSpan timeout);

    [LoggerMessage(EventId = 2300, EventName = "ApiKeyDecision", Level = LogLevel.Debug, Message = "{Method} {RequestPath} goes {KeyDecision}", SkipEnabledCheck = true)]
    internal static partial void ApiKeyDecision(this ILogger logger, HttpMethod method, string requestPath, string keyDecision);

    [LoggerMessage(EventId = 2301, EventName = "RedirectFollowed", Level = LogLevel.Debug, Message = "{Method} {RequestPath} answered {StatusCode}, so hop {Hop} of at most {MaxRedirects} follows it without the API key", SkipEnabledCheck = true)]
    internal static partial void RedirectFollowed(this ILogger logger, HttpMethod method, string requestPath, int statusCode, int hop, int maxRedirects);

    [LoggerMessage(EventId = 2400, EventName = "DownloadOpened", Level = LogLevel.Debug, Message = "{Method} {RequestPath} opened a download of {ContentType}, {ContentLength} announced", SkipEnabledCheck = true)]
    private static partial void LogDownloadOpened(this ILogger logger, HttpMethod method, string requestPath, string contentType, string contentLength);

    [LoggerMessage(EventId = 2401, EventName = "DownloadClosed", Level = LogLevel.Debug, Message = "The download of {Method} {RequestPath} closed after {Bytes} bytes in {Duration}")]
    internal static partial void DownloadClosed(this ILogger logger, HttpMethod method, string requestPath, long bytes, TimeSpan duration);

    [LoggerMessage(EventId = 2402, EventName = "UploadStarted", Level = LogLevel.Debug, Message = "{Method} {RequestPath} uploads {ContentType}, {ContentLength} announced", SkipEnabledCheck = true)]
    private static partial void LogUploadStarted(this ILogger logger, HttpMethod method, string requestPath, string contentType, string contentLength);

    [LoggerMessage(EventId = 2403, EventName = "UploadSent", Level = LogLevel.Debug, Message = "{Method} {RequestPath} sent {Bytes} bytes of its upload in {Duration}")]
    internal static partial void UploadSent(this ILogger logger, HttpMethod method, string requestPath, long bytes, TimeSpan duration);

    [LoggerMessage(EventId = 2500, EventName = "LiveConnecting", Level = LogLevel.Debug, Message = "The now-playing stream {RequestPath} connects to {Channels}", SkipEnabledCheck = true)]
    internal static partial void LiveConnecting(this ILogger logger, string requestPath, string channels);

    [LoggerMessage(EventId = 2501, EventName = "LiveConnected", Level = LogLevel.Debug, Message = "The now-playing stream {RequestPath} is connected with a ping every {PingInterval} and {Recovered} recovered publications", SkipEnabledCheck = true)]
    private static partial void LogLiveConnected(this ILogger logger, string requestPath, string pingInterval, int recovered);

    [LoggerMessage(EventId = 2502, EventName = "LivePublicationReceived", Level = LogLevel.Debug, Message = "The channel {Channel} published at offset {Offset}", SkipEnabledCheck = true)]
    private static partial void LogLivePublicationReceived(this ILogger logger, string channel, string offset);

    [LoggerMessage(EventId = 2503, EventName = "LivePingReceived", Level = LogLevel.Debug, Message = "The now-playing stream {RequestPath} received a ping", SkipEnabledCheck = true)]
    internal static partial void LivePingReceived(this ILogger logger, string requestPath);

    [LoggerMessage(EventId = 2504, EventName = "LiveDuplicateDropped", Level = LogLevel.Debug, Message = "The channel {Channel} repeats its last update at offset {Offset}, so it is dropped", SkipEnabledCheck = true)]
    private static partial void LogLiveDuplicateDropped(this ILogger logger, string channel, string offset);

    [LoggerMessage(EventId = 2505, EventName = "LiveStreamEnded", Level = LogLevel.Debug, Message = "The now-playing stream {RequestPath} ended with {EndType} after a {Health} run, failure {Failures} in a row", SkipEnabledCheck = true)]
    internal static partial void LiveStreamEnded(this ILogger logger, string requestPath, string endType, string health, int failures);

    [LoggerMessage(EventId = 1001, EventName = "ResponseNotJson", Level = LogLevel.Warning, Message = "{Method} {RequestPath} answered {StatusCode} with the content type {ContentType} instead of JSON")]
    internal static partial void ResponseNotJson(this ILogger logger, HttpMethod method, string requestPath, int statusCode, string? contentType);

    [LoggerMessage(EventId = 1002, EventName = "DeserialisationFailed", Level = LogLevel.Warning, Message = "The answer {StatusCode} of {Method} {RequestPath} does not fit the model {ModelName}")]
    internal static partial void DeserialisationFailed(this ILogger logger, HttpMethod method, string requestPath, int statusCode, string modelName, Exception exception);

    [LoggerMessage(EventId = 1003, EventName = "KeyWithheldFromAnotherOrigin", Level = LogLevel.Warning, Message = "The API key was withheld from {Method} {RequestPath}, because the request's origin differs from its connection's")]
    internal static partial void KeyWithheldFromAnotherOrigin(this ILogger logger, HttpMethod method, string requestPath);

    [LoggerMessage(EventId = 1004, EventName = "RedirectToAnotherOriginNotFollowed", Level = LogLevel.Warning, Message = "{Method} {RequestPath} answered with a redirect to another origin than its connection's, which is not followed")]
    internal static partial void RedirectToAnotherOriginNotFollowed(this ILogger logger, HttpMethod method, string requestPath);

    [LoggerMessage(EventId = 1005, EventName = "NowPlayingStreamDropped", Level = LogLevel.Warning, Message = "The now-playing stream {RequestPath} dropped with {FailureType}, so it reconnects in {Delay} as attempt {Attempt} of {MaxAttempts}")]
    internal static partial void NowPlayingStreamDropped(this ILogger logger, string requestPath, string failureType, TimeSpan delay, int attempt, int maxAttempts);

    [LoggerMessage(EventId = 1006, EventName = "SensitiveDataLoggingEnabled", Level = LogLevel.Warning, Message = "Sensitive data logging is on for the instance {InstanceName}: Trace records carry the API key, the host, the headers and the bodies, so use it in development only", SkipEnabledCheck = true)]
    internal static partial void SensitiveDataLoggingEnabled(this ILogger logger, string instanceName);

    [LoggerMessage(EventId = 1007, EventName = "SharedSensitiveDataLoggingEnabled", Level = LogLevel.Warning, Message = "Sensitive data logging is on for a client of a connection or a resolver: Trace records carry the API key, the host, the headers and the bodies, so use it in development only", SkipEnabledCheck = true)]
    internal static partial void SharedSensitiveDataLoggingEnabled(this ILogger logger);

    [LoggerMessage(EventId = 1008, EventName = "UploadProgressFailed", Level = LogLevel.Warning, Message = "The progress object of the upload {Method} {RequestPath} threw {FailureType}, which does not affect the upload")]
    internal static partial void UploadProgressFailed(this ILogger logger, HttpMethod method, string requestPath, string failureType);
}
