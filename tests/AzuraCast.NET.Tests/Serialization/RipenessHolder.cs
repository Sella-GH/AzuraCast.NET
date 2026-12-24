using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// A record with one value and one list of an enum that has no converter of its own.
/// </summary>
internal sealed record class RipenessHolder
{
    [JsonConverter(typeof(AzuraCastLenientEnumConverter<Ripeness>))]
    public Ripeness One { get; init; }

    [JsonConverter(typeof(AzuraCastLenientEnumListConverter<Ripeness>))]
    public IReadOnlyList<Ripeness> Many { get; init; } = [];
}
