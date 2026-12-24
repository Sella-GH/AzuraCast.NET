using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// A record with a list of enum values that PHP splits from a string.
/// </summary>
internal sealed record class FlavourHolder
{
    [JsonConverter(typeof(AzuraCastLenientEnumListConverter<Flavour>))]
    public IReadOnlyList<Flavour> Flavours { get; init; } = [];
}
