using System.Text.Json.Serialization;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// The source-generated JSON context of the messages of the live feed, which the OpenAPI document does not describe.
/// </summary>
/// <remarks>
/// The messages are Centrifugo's, not AzuraCast's, so they have a context of their own and the model generator never touches it.
/// Properties that the library does not read are skipped.
/// </remarks>
[JsonSourceGenerationOptions
(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    AllowDuplicateProperties = false
)]
[JsonSerializable(typeof(AzuraCastLiveMessage))]
[JsonSerializable(typeof(AzuraCastLiveConnectRequest))]
internal sealed partial class AzuraCastLiveJsonContext : JsonSerializerContext;
