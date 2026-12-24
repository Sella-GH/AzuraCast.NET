using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Samples.Webhooks;

/// <summary>
/// The log events of the sample, which carry no URL and no secret.
/// </summary>
internal static partial class Logging
{
    [LoggerMessage(EventId = 100, EventName = "WebhookReceived", Level = LogLevel.Information, Message = "Station {Station} is online: {IsOnline}, live: {IsLive}")]
    public static partial void WebhookReceived(this ILogger logger, string station, bool isOnline, bool isLive);

    [LoggerMessage(EventId = 200, EventName = "BodyRejected", Level = LogLevel.Warning, Message = "A call carried a body that could not be read as a now-playing object")]
    public static partial void BodyRejected(this ILogger logger);

    [LoggerMessage(EventId = 201, EventName = "SecretMissing", Level = LogLevel.Error, Message = "The setting Webhook:Secret is missing, so the receiver does not start")]
    public static partial void SecretMissing(this ILogger logger);
}
