using System;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// A record with a point in time in Unix seconds.
/// </summary>
internal sealed record class UnixHolder
{
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset At { get; init; }
}
