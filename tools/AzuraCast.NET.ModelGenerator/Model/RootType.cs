using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// The type of a whole response or request body, with the types it uses.
/// </summary>
internal sealed record class RootType
{
    /// <summary>
    /// The C# type.
    /// </summary>
    public required string TypeName { get; init; }

    /// <summary>
    /// The generated types it uses.
    /// </summary>
    public required IReadOnlySet<string> Dependencies { get; init; }
}
