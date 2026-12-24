using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// The source-generated JSON metadata of the operations list, because reflection-based JSON is off.
/// </summary>
[JsonSourceGenerationOptions
(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    ReadCommentHandling = JsonCommentHandling.Skip,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(List<RecorderOperation>))]
internal sealed partial class RecorderJsonContext : JsonSerializerContext;
