using System.Text.Json.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The values of a <see cref="FlavourHolder"/>.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<Flavour>))]
internal enum Flavour
{
    Sweet,
    Sour
}
