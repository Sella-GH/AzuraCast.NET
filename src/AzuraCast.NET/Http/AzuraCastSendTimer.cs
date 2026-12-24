using System;
using System.Threading;

namespace AzuraCast.Api.Http;

/// <summary>
/// The timer that limits a part of a call, with its name for the failure and its name and limit for the log event.
/// </summary>
internal sealed record class AzuraCastSendTimer
{
    public required string Name { get; init; }
    public required TimeSpan Limit { get; init; }
    public required CancellationToken Token { get; init; }
}
