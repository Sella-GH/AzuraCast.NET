using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// A record with an object that PHP writes as an array when it is empty.
/// </summary>
internal sealed record class ObjectHolder
{
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<HeldConfig>))]
    public HeldConfig? Config { get; init; }
}
