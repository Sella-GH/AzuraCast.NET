namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Where a schema stands in the model, which decides how the <see cref="TypeResolver"/> reads it.
/// </summary>
internal enum SchemaPosition
{
    /// <summary>
    /// A whole body.
    /// </summary>
    Body,

    /// <summary>
    /// The type of a property.
    /// </summary>
    Property,

    /// <summary>
    /// The item of a list, the value of a dictionary or a case of a union.
    /// </summary>
    Element
}
