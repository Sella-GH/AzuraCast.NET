using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// One property of a schema after its <c language="text">allOf</c> members are flattened.
/// </summary>
internal sealed record class FlatProperty
{
    /// <summary>
    /// The name in the JSON.
    /// </summary>
    public required string WireName { get; init; }

    /// <summary>
    /// The schema of the property.
    /// </summary>
    public required IOpenApiSchema Schema { get; init; }

    /// <summary>
    /// The component schema that declares the property, or the schema it was flattened from.
    /// </summary>
    public required string Origin { get; init; }

    /// <summary>
    /// Whether any schema of the flattening lists the property as required.
    /// </summary>
    public required bool IsRequired { get; init; }

    /// <summary>
    /// Whether any schema of the flattening lists the property in <c language="text">x-responseRequired</c>, the patches' way to say that the server always sends it (recorded evidence) without making a caller write it in a request.
    /// </summary>
    public required bool IsRequiredInResponse { get; init; }
}
