namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// One entry of the discriminator mapping of a polymorphic record.
/// </summary>
internal sealed record class DerivedType
{
    /// <summary>
    /// The value of the discriminator property.
    /// </summary>
    public required string WireValue { get; init; }

    /// <summary>
    /// The derived record.
    /// </summary>
    public required string TypeName { get; init; }
}
