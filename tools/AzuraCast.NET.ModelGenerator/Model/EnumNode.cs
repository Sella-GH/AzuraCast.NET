using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// A generated enum.
/// </summary>
internal sealed class EnumNode
{
    public required string TypeName { get; init; }

    /// <summary>
    /// The description of the document as XML documentation text, or <see langword="null"/> where the document gives none and <see cref="EnumTexts.All"/> holds the summary.
    /// </summary>
    public required string? Description { get; init; }
    public required bool IsInteger { get; init; }
    public required IReadOnlyList<EnumMember> Members { get; init; }

    /// <summary>
    /// The folder of the enum, relative to the library project. It is set when the areas are planned.
    /// </summary>
    public string Folder { get; set; } = string.Empty;
}
