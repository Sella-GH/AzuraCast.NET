using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using CodeRules.GuideBlocks;

using Xunit;

namespace Documentation.Tests;

public sealed class GuideBlockTests
{
    private const string BreakingChangesDirectory = "docs/site/breaking-changes";
    private const string Readme = "src/AzuraCast.NET/README.md";

    /// <summary>
    /// Every guide, every page about breaking changes and the package readme, and the tab ids of the target frameworks of the project.
    /// </summary>
    private static readonly GuideFiles Guides = new([.. GuideFiles.PathsIn(GuideFiles.GuidesDirectory), .. GuideFiles.PathsIn(BreakingChangesDirectory), Readme], ["net10", "net11"]);
    private static readonly BlockCompiler Compiler = new(Placeholders.Source);

    public static async Task<IEnumerable<TheoryDataRow<string, int>>> BlocksAsync()
    {
        IReadOnlyList<MarkdownCodeBlock> blocks = await Guides.BlocksAsync(TestContext.Current.CancellationToken);
        return [.. blocks.Where(GuideFiles.CompilesHere).Select(static block => new TheoryDataRow<string, int>(block.Path, block.Line) { TestDisplayName = block.Name })];
    }

    [Fact]
    public async Task TheGuidesHoldCSharpBlocksAsync()
    {
        IReadOnlyList<MarkdownCodeBlock> blocks = await Guides.BlocksAsync(TestContext.Current.CancellationToken);

        Assert.Contains(blocks, static block => string.Equals(block.Path, Readme, StringComparison.Ordinal));
        Assert.Contains(blocks, static block => block.Path.EndsWith("/call-the-api.md", StringComparison.Ordinal));
        Assert.Contains(blocks, static block => block.Path.EndsWith("/receive-webhooks.md", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(BlocksAsync))]
    public async Task TheBlockCompilesAsync(string path, int line)
    {
        IReadOnlyList<MarkdownCodeBlock> blocks = await Guides.BlocksAsync(TestContext.Current.CancellationToken);
        MarkdownCodeBlock block = blocks.Single(candidate => string.Equals(candidate.Path, path, StringComparison.Ordinal) && candidate.Line == line);

        IReadOnlyList<string> findings = Compiler.Compile(block, TestContext.Current.CancellationToken);

        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
    }
}
