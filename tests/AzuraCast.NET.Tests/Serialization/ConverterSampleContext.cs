using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The source-generated context of the records that carry the converters of the library.
/// </summary>
[JsonSourceGenerationOptions
(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(UnixHolder))]
[JsonSerializable(typeof(DictionaryHolder))]
[JsonSerializable(typeof(ObjectHolder))]
[JsonSerializable(typeof(StoredSettingsHolder))]
[JsonSerializable(typeof(IReadOnlyDictionary<string, string>))]
[JsonSerializable(typeof(HeldConfig))]
[JsonSerializable(typeof(FlavourHolder))]
[JsonSerializable(typeof(SingleFlavourHolder))]
[JsonSerializable(typeof(Flavour))]
[JsonSerializable(typeof(RipenessHolder))]
[JsonSerializable(typeof(Ripeness))]
internal sealed partial class ConverterSampleContext : JsonSerializerContext;
