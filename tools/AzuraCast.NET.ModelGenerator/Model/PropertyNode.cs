namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// One property of a generated record.
/// </summary>
internal sealed record class PropertyNode
{
    /// <summary>
    /// The name in the JSON.
    /// </summary>
    public required string WireName { get; init; }

    /// <summary>
    /// The C# name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The C# type without the nullable mark.
    /// </summary>
    public required string TypeName { get; init; }

    /// <summary>
    /// Whether the property is written <c language="csharp">T?</c>.
    /// </summary>
    public required bool IsNullable { get; init; }

    /// <summary>
    /// Whether the property holds a password, a key or a token, which the text of the record leaves out.
    /// </summary>
    public required bool IsSecret { get; init; }

    /// <summary>
    /// Whether the property is a C# <see langword="required"/> member.
    /// </summary>
    public required bool IsRequiredMember { get; init; }

    /// <summary>
    /// The converter of the property, written as a type expression, or <see langword="null"/>.
    /// </summary>
    public required string? Converter { get; init; }

    /// <summary>
    /// Whether the property hides a property of the base record with <see langword="new"/>.
    /// </summary>
    public required bool HidesBase { get; init; }

    /// <summary>
    /// The text of the documentation comment.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// The sample value of the document as XML text, or <see langword="null"/>.
    /// </summary>
    public required string? Example { get; init; }

    /// <summary>
    /// The initial value of the property, or <see langword="null"/> when it has none.
    /// </summary>
    public required string? Initializer { get; init; }
}
