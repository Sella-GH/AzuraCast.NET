using System.Text.Json.Serialization;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// The source-generated JSON metadata of <see cref="RecordedFixture"/>, because reflection-based JSON is off.
/// </summary>
[JsonSourceGenerationOptions(RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(RecordedFixture))]
internal sealed partial class RecordedFixtureContext : JsonSerializerContext;
