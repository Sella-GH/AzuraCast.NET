using System.Collections.Generic;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// The anonymised text and how often each rule replaced something.
/// </summary>
/// <param name="text">The anonymised text.</param>
/// <param name="counts">The number of replacements per rule name. A rule that replaced nothing is absent.</param>
public sealed class AnonymisationResult(string text, IReadOnlyDictionary<string, int> counts)
{
    /// <summary>
    /// Gets the anonymised text.
    /// </summary>
    public string Text { get; } = text;

    /// <summary>
    /// Gets the number of replacements per rule name. A rule that replaced nothing is absent.
    /// </summary>
    public IReadOnlyDictionary<string, int> Counts { get; } = counts;
}
