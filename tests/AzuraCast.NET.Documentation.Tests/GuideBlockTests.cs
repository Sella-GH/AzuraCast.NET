using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Documentation.Tests;

public sealed class GuideBlockTests
{
    public static async Task<IEnumerable<TheoryDataRow<string, int>>> BlocksAsync()
        => await GuideFiles.BlockRowsAsync();

    [Fact]
    public async Task TheGuidesHoldCSharpBlocksAsync()
    {
        IReadOnlyList<MarkdownCodeBlock> blocks = await GuideFiles.BlocksAsync(TestContext.Current.CancellationToken);

        Assert.NotEmpty(blocks);
        Assert.Contains(blocks, static block => string.Equals(block.Path, GuideFiles.Readme, StringComparison.Ordinal));
        Assert.Contains(blocks, static block => block.Path.EndsWith("/call-the-api.md", StringComparison.Ordinal));
        Assert.Contains(blocks, static block => block.Path.EndsWith("/receive-webhooks.md", StringComparison.Ordinal));
    }

    [Fact]
    public void ABlockOfAFrameworkTabCompilesOnlyOnItsFramework()
    {
        int major = Environment.Version.Major;
        string running = string.Create(CultureInfo.InvariantCulture, $"net{major}");
        string other = (major is 10) ? "net11" : "net10";

        MarkdownCodeBlock everywhere = new() { Path = "docs/x.md", Line = 1, Text = string.Empty };
        MarkdownCodeBlock onRunning = everywhere with { Framework = running };
        MarkdownCodeBlock onOther = everywhere with { Framework = other };
        MarkdownCodeBlock onUnknown = everywhere with { Framework = "net9", Problem = "docs/x.md(1,1): error DOC0001: The tab 'net9'" };

        Assert.True(GuideFiles.CompilesHere(everywhere));
        Assert.True(GuideFiles.CompilesHere(onRunning));
        Assert.False(GuideFiles.CompilesHere(onOther));
        Assert.True(GuideFiles.CompilesHere(onUnknown));
    }

    [Theory]
    [MemberData(nameof(BlocksAsync))]
    public async Task TheBlockCompilesAsync(string path, int line)
    {
        IReadOnlyList<MarkdownCodeBlock> blocks = await GuideFiles.BlocksAsync(TestContext.Current.CancellationToken);
        MarkdownCodeBlock block = blocks.Single(candidate => string.Equals(candidate.Path, path, StringComparison.Ordinal) && candidate.Line == line);

        IReadOnlyList<string> findings = BlockCompiler.Compile(block);

        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
    }
}
