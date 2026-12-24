using System;
using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// A generated record: a response, a request or a part of one.
/// </summary>
internal sealed class ObjectNode
{
    public required string TypeName { get; init; }

    /// <summary>
    /// What the record was built from. Two records of one name must have one source, or the generator stops.
    /// </summary>
    public required string SourceKey { get; init; }
    public required string Description { get; init; }

    /// <summary>
    /// Whether the record is a request: its properties track whether they were set.
    /// </summary>
    public required bool IsRequest { get; init; }

    /// <summary>
    /// The record this one derives from, or <see langword="null"/>.
    /// </summary>
    public string? BaseTypeName { get; init; }

    /// <summary>
    /// The discriminator property of a polymorphic base, or <see langword="null"/>.
    /// </summary>
    public string? DiscriminatorProperty { get; init; }
    public IReadOnlyList<DerivedType> DerivedTypes { get; set; } = [];
    public IReadOnlyList<PropertyNode> Properties { get; set; } = [];

    /// <summary>
    /// The names of the types this record uses, for the areas.
    /// </summary>
    public IReadOnlySet<string> Dependencies { get; set; } = new HashSet<string>(StringComparer.Ordinal);

    /// <summary>
    /// The folder of the record, relative to the library project. It is set when the areas are planned.
    /// </summary>
    public string Folder { get; set; } = string.Empty;
}
