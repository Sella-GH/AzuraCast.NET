using System;
using System.Collections.Frozen;
using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The one way the generator builds a fixed set of names.
/// </summary>
internal static class FrozenSets
{
    /// <summary>
    /// Builds a set that compares its items by ordinal comparison.
    /// </summary>
    public static FrozenSet<string> Ordinal(IEnumerable<string> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        return items.ToFrozenSet(StringComparer.Ordinal);
    }
}
