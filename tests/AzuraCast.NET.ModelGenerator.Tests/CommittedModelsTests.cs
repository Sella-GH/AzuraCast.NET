using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The committed generated files are what the generator writes from the committed snapshot and patches.
/// A failure means that a generated file was edited by hand, or that a rule or a patch changed without a regeneration: run the generator.
/// </summary>
public sealed class CommittedModelsTests
{
    private static readonly string Committed = Path.Join(AppContext.BaseDirectory, "Committed");

    [Fact]
    public async Task EveryCommittedModelFileIsWhatTheGeneratorWritesAsync()
    {
        (_, GenerationResult result) = await PatchedDocument.LoadAsync();

        IReadOnlyList<string> problems = await OutputWriter.CompareAsync(Path.Join(Committed, "Library"), result.Files, TestContext.Current.CancellationToken);

        Assert.Empty(problems);
    }

    [Fact]
    public async Task TheCommittedContractMapIsWhatTheGeneratorWritesAsync()
    {
        (_, GenerationResult result) = await PatchedDocument.LoadAsync();

        IReadOnlyList<string> problems = await OutputWriter.CompareAsync(Path.Join(Committed, "Tests"), [result.ContractMap], TestContext.Current.CancellationToken);

        Assert.Empty(problems);
    }
}
