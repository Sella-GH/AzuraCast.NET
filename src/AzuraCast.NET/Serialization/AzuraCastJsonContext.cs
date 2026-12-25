using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// The source-generated JSON context of the models of the library.
/// </summary>
/// <remarks>
/// The registrations and the type-info properties of the request types are in <c language="text">AzuraCastJsonContext.g.cs</c>.
/// A source-generated type-info property is created from the options of the context and cannot be changed afterwards, so a contract modifier does not reach it.
/// The properties of the request types are therefore written by the generator and resolve through <see cref="TrackedOptions"/>, whose resolver is this context with the modifier that makes a request record write only the properties that were set.
/// </remarks>
[JsonSourceGenerationOptions
(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    UseStringEnumConverter = true,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    AllowOutOfOrderMetadataProperties = true,
    AllowDuplicateProperties = false
)]
[SuppressMessage("Maintainability", "CA1506:Avoid excessive class coupling", Justification = "A source-generated JSON context names every type that it serialises, and a second context would give the models a second set of options (2026-12-25).")]
internal sealed partial class AzuraCastJsonContext : JsonSerializerContext
{
    private static readonly Lazy<JsonSerializerOptions> TrackedOptionsHolder = new(CreateTrackedOptions);

    /// <summary>
    /// The options whose resolver is the context with the modifier of the request records.
    /// </summary>
    /// <remarks>
    /// The options copy the naming policy and the four settings of the attribute that change how a record is read or written: the nullable annotations, the required constructor parameters, the out-of-order metadata properties and the refusal of duplicate properties.
    /// They set no counterpart to <see cref="System.Text.Json.Serialization.JsonSourceGenerationOptionsAttribute.UseStringEnumConverter"/>, because the metadata that the context generates for each enum already carries its converter, so a request record writes an enum as text with these options too.
    /// They are read-only, because <see cref="AzuraCastJson.Options"/> hands them to applications.
    /// </remarks>
    internal static JsonSerializerOptions TrackedOptions
        => TrackedOptionsHolder.Value;

    private static JsonTypeInfo<T> GetTrackedTypeInfo<T>()
        => TrackedOptions.GetTypeInfo<T>();

    private static JsonSerializerOptions CreateTrackedOptions()
    {
        JsonSerializerOptions options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
            AllowOutOfOrderMetadataProperties = true,
            AllowDuplicateProperties = false,
            TypeInfoResolver = JsonTypeInfoResolver.Combine(Default).WithAddedModifier(WriteOnlyPropertiesThatWereSet)
        };

        options.MakeReadOnly();
        return options;
    }

    private static void WriteOnlyPropertiesThatWereSet(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind is not JsonTypeInfoKind.Object || !RequestBodyTypes.Contains(typeInfo.Type))
            return;

        foreach (JsonPropertyInfo property in typeInfo.Properties)
        {
            string name = property.Name;
            property.ShouldSerialize = (instance, _) => instance is not IAzuraCastRequestBody body || body.IsPropertySet(name);
        }
    }
}
