using System.Text.Json;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// Holds the JSON options of the library, with which an application serialises a model without a context of its own.
/// </summary>
/// <remarks>
/// A <see cref="System.Text.Json.Serialization.JsonSerializerContext"/> of the application may list a model instead, because the converters that the models name are public.
/// Such a context needs <see cref="System.Text.Json.Serialization.JsonKnownNamingPolicy.SnakeCaseLower"/> and <see cref="System.Text.Json.Serialization.JsonSourceGenerationOptionsAttribute.UseStringEnumConverter"/> to read the JSON of AzuraCast.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/publish-with-native-aot.html">Publish with native AOT and trimming</seealso>
public static class AzuraCastJson
{
    /// <summary>
    /// Gets the read-only options with which the library reads and writes the models and the request records.
    /// </summary>
    /// <remarks>
    /// Their resolver knows every model, enum and request record of the library and no other type, and it needs no reflection.
    /// Pass the <see cref="System.Text.Json.Serialization.Metadata.JsonTypeInfo{T}"/> that <see cref="System.Text.Json.JsonSerializerOptions.GetTypeInfo(System.Type)"/> returns to <see cref="System.Text.Json.JsonSerializer"/>, because its overloads that take options use reflection.
    /// A request record writes only the properties that were set, as it does in a call.
    /// </remarks>
    public static JsonSerializerOptions Options
        => AzuraCastJsonContext.TrackedOptions;
}
