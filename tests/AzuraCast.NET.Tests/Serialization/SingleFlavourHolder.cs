using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// A record with one value that the converter under test reads.
/// </summary>
internal sealed record class SingleFlavourHolder
{
    [JsonConverter(typeof(AzuraCastLenientEnumConverter<Flavour>))]
    public Flavour Flavour { get; init; }
}
