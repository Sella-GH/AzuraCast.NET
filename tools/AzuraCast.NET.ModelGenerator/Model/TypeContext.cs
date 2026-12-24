using System;
using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// Where a schema is resolved: the owner it belongs to, for names, and the callback that takes the generated types it uses.
/// </summary>
internal sealed record class TypeContext
{
    /// <summary>
    /// The component schema or operation the property belongs to. It keys the tables of the rules.
    /// </summary>
    public required string OwnerKey { get; init; }

    /// <summary>
    /// The type name that inline enums and inline records are named after.
    /// </summary>
    public required string OwnerTypeName { get; init; }

    /// <summary>
    /// The wire name of the property, or an empty string for the whole body.
    /// </summary>
    public required string PropertyName { get; init; }

    /// <summary>
    /// Whether references resolve to request types.
    /// </summary>
    public required bool ForRequest { get; init; }

    /// <summary>
    /// Takes the name of each generated type that the schema uses.
    /// </summary>
    public required Action<string> AddDependency { get; init; }

    /// <summary>
    /// The schemas without a record that the resolving went through, so that it stops when one of them holds itself.
    /// </summary>
    public IReadOnlyList<string> Aliases { get; init; } = [];
}
