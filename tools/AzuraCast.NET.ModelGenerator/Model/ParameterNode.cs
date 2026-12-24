namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// One path or query parameter of an operation.
/// </summary>
internal sealed record class ParameterNode
{
    /// <summary>
    /// The name as the document spells it.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Where the parameter goes.
    /// </summary>
    public required RequestParameterLocation Location { get; init; }

    /// <summary>
    /// Whether the document requires it, as it does for every path parameter.
    /// </summary>
    public required bool IsRequired { get; init; }

    /// <summary>
    /// The kind of value it takes.
    /// </summary>
    public required ParameterType Type { get; init; }
}
