namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// One case of a generated union.
/// </summary>
internal sealed record class UnionCase
{
    /// <summary>
    /// The C# type of the case.
    /// </summary>
    public required string TypeName { get; init; }

    /// <summary>
    /// The kind of JSON token the case is read from.
    /// </summary>
    public required JsonTokenKind Kind { get; init; }

    /// <summary>
    /// The description of the case in the document as XML text, or <see langword="null"/> for none.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The text that says when AzuraCast sends the case, or <see langword="null"/> when the document does not mark it, so that the use of the union says it.
    /// </summary>
    public string? Direction { get; init; }
}
