using System.Collections.Generic;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The output of one run: the files and the report of the listed rules that were applied.
/// </summary>
internal sealed record class GenerationResult
{
    /// <summary>
    /// The generated files, in path order.
    /// </summary>
    public required IReadOnlyList<GeneratedFile> Files { get; init; }

    /// <summary>
    /// The table of the records and their type information that the contract tests read. It belongs to the test project, not to the library.
    /// </summary>
    public required GeneratedFile ContractMap { get; init; }

    /// <summary>
    /// The decisions taken by a listed rule.
    /// </summary>
    public required GeneratorReport Report { get; init; }

    /// <summary>
    /// The request description of every operation of the document.
    /// </summary>
    public required IReadOnlyList<OperationNode> Operations { get; init; }

    /// <summary>
    /// The operations that a description cannot type correctly because the document is wrong about them. The list is empty when every description is right.
    /// </summary>
    public required IReadOnlyList<string> Defects { get; init; }
}
