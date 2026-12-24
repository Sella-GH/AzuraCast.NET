using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// A generated C# 15 union.
/// </summary>
internal sealed class UnionNode
{
    public required string TypeName { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<UnionCase> Cases { get; init; }

    /// <summary>
    /// The names of the generated types the cases use, for the areas.
    /// </summary>
    public required IReadOnlySet<string> Dependencies { get; init; }

    /// <summary>
    /// Whether a response holds the union.
    /// </summary>
    public bool IsSent { get; set; }

    /// <summary>
    /// Whether a request holds the union.
    /// </summary>
    public bool IsAccepted { get; set; }

    /// <summary>
    /// The folder of the union, relative to the library project, which is set when the areas are planned.
    /// </summary>
    public string Folder { get; set; } = string.Empty;
}
