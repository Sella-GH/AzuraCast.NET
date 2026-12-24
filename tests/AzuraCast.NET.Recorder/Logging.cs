using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Recorder;

internal static partial class Logging
{
    [LoggerMessage(EventId = 200, EventName = "Collected", Level = LogLevel.Information, Message = "Collected {Names} names and {Origins} origins to anonymise.")]
    public static partial void Collected(this ILogger logger, int names, int origins);

    [LoggerMessage(EventId = 201, EventName = "CollectionSkipped", Level = LogLevel.Information, Message = "The collection {Operation} answered {Status}. Its names are skipped.")]
    public static partial void CollectionSkipped(this ILogger logger, string operation, int status);

    [LoggerMessage(EventId = 300, EventName = "Recorded", Level = LogLevel.Information, Message = "Recorded {Operation}: status {Status}, written to {File}.")]
    public static partial void Recorded(this ILogger logger, string operation, int status, string file);

    [LoggerMessage(EventId = 302, EventName = "Sent", Level = LogLevel.Information, Message = "Sent {Operation}: status {Status}, no fixture written.")]
    public static partial void Sent(this ILogger<FixtureRecorder> logger, string operation, int status);

    [LoggerMessage(EventId = 301, EventName = "Replaced", Level = LogLevel.Information, Message = "Anonymised {Operation}: {Rule} replaced {Count} times.")]
    public static partial void Replaced(this ILogger<FixtureRecorder> logger, string operation, string rule, int count);

    [LoggerMessage(EventId = 100, EventName = "MissingConfiguration", Level = LogLevel.Error, Message = "AzuraCast:BaseUrl (an absolute URL) and AzuraCast:ApiKey are required. Set them with user secrets or the environment variables AzuraCast__BaseUrl and AzuraCast__ApiKey.")]
    public static partial void MissingConfiguration(this ILogger<FixtureRecorder> logger);

    [LoggerMessage(EventId = 102, EventName = "MissingRepositoryRoot", Level = LogLevel.Error, Message = "The repository root was not found. Pass the folder for the fixtures as the first argument.")]
    public static partial void MissingRepositoryRoot(this ILogger<FixtureRecorder> logger);

    [LoggerMessage(EventId = 103, EventName = "InvalidArguments", Level = LogLevel.Error, Message = "The arguments are an optional folder for the fixtures, and --list with the file name of a list next to the recorder or --payloads with the folder of raw webhook bodies.")]
    public static partial void InvalidArguments(this ILogger<FixtureRecorder> logger);

    [LoggerMessage(EventId = 101, EventName = "MissingOperations", Level = LogLevel.Error, Message = "The operations list {File} is missing or empty.")]
    public static partial void MissingOperations(this ILogger<FixtureRecorder> logger, string file);

    [LoggerMessage(EventId = 400, EventName = "InvalidOperation", Level = LogLevel.Error, Message = "The operation {Operation} is invalid: {Reason}")]
    public static partial void InvalidOperation(this ILogger logger, string operation, string reason);

    [LoggerMessage(EventId = 401, EventName = "OperationFailed", Level = LogLevel.Error, Message = "The operation {Operation} failed: {Reason}")]
    public static partial void OperationFailed(this ILogger logger, string operation, string reason);

    [LoggerMessage(EventId = 402, EventName = "Unsafe", Level = LogLevel.Error, Message = "The operation {Operation} was not written: the anonymised answer still holds a key, a password or a host of the server.")]
    public static partial void Unsafe(this ILogger logger, string operation);
}
