using System.Text.Json.Serialization;

using AzuraCast.Api.PublicApi.NowPlaying;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The JSON context of an application that lists models of the library.
/// </summary>
[JsonSourceGenerationOptions
(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    UseStringEnumConverter = true,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true
)]
[JsonSerializable(typeof(AzuraCastNowPlaying))]
[JsonSerializable(typeof(AzuraCastNowPlayingWithLinks))]
[JsonSerializable(typeof(ApplicationCacheEntry))]
internal sealed partial class ApplicationContext : JsonSerializerContext;
