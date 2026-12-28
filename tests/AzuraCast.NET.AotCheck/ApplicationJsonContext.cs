using System.Text.Json.Serialization;

using AzuraCast.Api;
using AzuraCast.Api.PublicApi.NowPlaying;

namespace AzuraCast.NET.AotCheck;

/// <summary>
/// A context of the application that lists models of the library, as a consumer writes one to cache or forward them.
/// </summary>
[JsonSourceGenerationOptions
(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    UseStringEnumConverter = true,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(AzuraCastSong))]
[JsonSerializable(typeof(AzuraCastNowPlayingLive))]
internal sealed partial class ApplicationJsonContext : JsonSerializerContext;
