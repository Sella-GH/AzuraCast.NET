namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// One part of a multipart body.
/// </summary>
internal sealed record class FormPartNode
{
    /// <summary>
    /// The name of the part.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Whether the part is a file.
    /// </summary>
    public required bool IsFile { get; init; }

    /// <summary>
    /// Whether the schema requires it.
    /// </summary>
    public required bool IsRequired { get; init; }
}
