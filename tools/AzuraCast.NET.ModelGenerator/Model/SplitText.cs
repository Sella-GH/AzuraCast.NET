using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// A text of the document split into the sentence of a summary and the sentences that go to the remarks, each with a full stop.
/// </summary>
internal sealed record class SplitText
{
    /// <summary>
    /// The first sentence.
    /// </summary>
    public required string Summary { get; init; }

    /// <summary>
    /// The other sentences, in order.
    /// </summary>
    public required IReadOnlyList<string> Remarks { get; init; }
}
