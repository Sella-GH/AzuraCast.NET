namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// The C# type of a schema.
/// </summary>
internal sealed record class ResolvedType
{
    /// <summary>
    /// The type without the nullable mark.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Whether the schema allows <see langword="null"/>.
    /// </summary>
    public required bool IsNullable { get; init; }

    /// <summary>
    /// The converter a property of this type needs, or <see langword="null"/>.
    /// </summary>
    public string? Converter { get; init; }
}
