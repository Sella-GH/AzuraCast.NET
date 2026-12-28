using System;
using System.Collections.Generic;
using System.Linq;

using Xunit;

namespace CodeRules.GuideBlocks.Tests;

public sealed class MarkdownBlockExtractorTests
{
    private static readonly string[] FrameworkTabs = ["net10", "net11"];

    [Fact]
    public void ACSharpBlockKeepsItsFileAndTheLineOfItsFirstCodeLine()
    {
        const string Markdown = "# Title\n\nText.\n\n```csharp\nint a = 1;\nint b = 2;\n```\n";

        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs));

        Assert.Equal("docs/x.md", block.Path);
        Assert.Equal(6, block.Line);
        Assert.Equal("int a = 1;\nint b = 2;", block.Text);
        Assert.Null(block.Problem);
        Assert.Equal("docs/x.md:6", block.Name);
    }

    [Theory]
    [InlineData("bash")]
    [InlineData("powershell")]
    [InlineData("json")]
    [InlineData("xml")]
    [InlineData("text")]
    [InlineData("nginx")]
    [InlineData("")]
    public void ABlockOfAnotherLanguageIsSkipped(string tag)
        => Assert.Empty(MarkdownBlockExtractor.Extract("docs/x.md", $"```{tag}\nnot c# at all\n```\n", FrameworkTabs));

    [Theory]
    [InlineData("cs")]
    [InlineData("c#")]
    [InlineData("csx")]
    [InlineData("C#")]
    public void AFenceTagOtherThanCSharpFailsSoNoBlockSlipsPast(string tag)
    {
        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", $"Text.\n```{tag}\nint a = 1;\n```\n", FrameworkTabs));

        Assert.StartsWith("docs/x.md(2,1): error DOC0001:", block.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void AMarkerWithAReasonLeavesTheBlockOut()
    {
        const string Markdown = "<!-- not compiled: shows a fragment of a file -->\n```csharp\nnot code\n```\n\n```csharp\nint a = 1;\n```\n";

        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs));

        Assert.Equal(7, block.Line);
    }

    [Theory]
    [InlineData("<!-- not compiled -->")]
    [InlineData("<!-- not compiled: -->")]
    public void AMarkerWithoutAReasonFails(string marker)
    {
        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", $"{marker}\n```csharp\nint a = 1;\n```\n", FrameworkTabs));

        Assert.StartsWith("docs/x.md(1,1): error DOC0001:", block.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void AMarkerThatIsNotDirectlyBeforeTheFenceDoesNotCount()
    {
        const string Markdown = "<!-- not compiled: reason -->\n\n```csharp\nint a = 1;\n```\n";

        Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs));
    }

    [Fact]
    public void AnIndentedFenceInAListItemKeepsTheLineAndLosesTheIndent()
    {
        const string Markdown = "1. Step:\n\n   ```csharp\n   int a = 1;\n     int b = 2;\n   ```\n2. Next\n";

        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs));

        Assert.Equal(4, block.Line);
        Assert.Equal("int a = 1;\n  int b = 2;", block.Text);
    }

    [Theory]
    [InlineData("- ", "  ")]
    [InlineData("1. ", "   ")]
    [InlineData("  * ", "    ")]
    public void AFenceOnTheLineOfAListMarkerIsReadAndClosed(string marker, string indent)
    {
        string markdown = $"{marker}```csharp\n{indent}int a = 1;\n{indent}  int b = 2;\n{indent}```\n\n```csharp\nint c = 3;\n```\n";

        IReadOnlyList<MarkdownCodeBlock> blocks = MarkdownBlockExtractor.Extract("docs/x.md", markdown, FrameworkTabs);

        Assert.Equal(["int a = 1;\n  int b = 2;", "int c = 3;"], blocks.Select(static block => block.Text), StringComparer.Ordinal);
        Assert.All(blocks, static block => Assert.Null(block.Problem));
    }

    [Theory]
    [InlineData("> ```csharp")]
    [InlineData(">```cs")]
    [InlineData("  > ~~~csharp")]
    [InlineData("> > ```csharp")]
    [InlineData("> - ```csharp")]
    [InlineData("- > ```csharp")]
    public void ACSharpFenceInAQuoteFailsSoNoBlockSlipsPast(string fence)
    {
        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", $"> [!NOTE]\n{fence}\n> int a = 1;\n> ```\n", FrameworkTabs));

        Assert.StartsWith("docs/x.md(2,1): error DOC0001: A C# block in a quote", block.Problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("> ```bash\n> ls\n> ```\n")]
    [InlineData("> Text with a `csharp` word.\n")]
    [InlineData("> ```csharp x``` is inline code.\n")]
    public void AQuoteWithoutACSharpFenceIsSkipped(string markdown)
        => Assert.Empty(MarkdownBlockExtractor.Extract("docs/x.md", markdown, FrameworkTabs));

    [Theory]
    [InlineData("- ```dotnet build``` builds it.")]
    [InlineData("```dotnet build``` builds it.")]
    public void InlineCodeAtTheStartOfALineHidesNoBlockBelowIt(string line)
    {
        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", $"{line}\n\n```csharp\nint a = 1;\n```\n", FrameworkTabs));

        Assert.Equal("int a = 1;", block.Text);
        Assert.Null(block.Problem);
    }

    [Fact]
    public void AFenceInsideAnotherFenceIsText()
    {
        const string Markdown = "````text\n```csharp\nint a = 1;\n```\n````\n";

        Assert.Empty(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs));
    }

    [Fact]
    public void AFenceThatNeverClosesFails()
    {
        IReadOnlyList<MarkdownCodeBlock> blocks = MarkdownBlockExtractor.Extract("docs/x.md", "```csharp\nint a = 1;\n", FrameworkTabs);

        Assert.Equal("docs/x.md(1,1): error DOC0001: The fence never closes.", Assert.Single(blocks).Problem);
    }

    [Fact]
    public void ABlockInAFrameworkTabIsForThatFrameworkUntilTheGroupCloses()
    {
        const string Markdown = "# [.NET 10](#tab/net10)\n\n```csharp\nint a = 1;\n```\n\n# [.NET 11](#tab/net11)\n\n```csharp\nint b = 2;\n```\n\n---\n\n```csharp\nint c = 3;\n```\n";

        IReadOnlyList<MarkdownCodeBlock> blocks = MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs);

        Assert.Equal(["net10", "net11", null], blocks.Select(static block => block.Framework), StringComparer.Ordinal);
        Assert.All(blocks, static block => Assert.Null(block.Problem));
    }

    [Fact]
    public void ABlockInATabOfAnotherKindIsForEveryFramework()
    {
        const string Markdown = "# [Code](#tab/code)\n\n```csharp\nint a = 1;\n```\n\n---\n";

        Assert.Null(Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs)).Framework);
    }

    [Fact]
    public void ATabOfAFrameworkThatTheTestsDoNotTargetFails()
    {
        const string Markdown = "# [.NET 9](#tab/net9)\n\n```csharp\nint a = 1;\n```\n\n---\n";

        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, FrameworkTabs));

        Assert.StartsWith("docs/x.md(3,1): error DOC0001: The tab 'net9'", block.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void WindowsLineEndingsGiveTheSameBlock()
    {
        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", "Text.\r\n```csharp\r\nint a = 1;\r\n```\r\n", FrameworkTabs));

        Assert.Equal(3, block.Line);
        Assert.Equal("int a = 1;", block.Text);
    }

    [Fact]
    public void TheCallerSaysWhichTabIdsTheTestsCompileFor()
    {
        const string Markdown = "# [.NET 9](#tab/net9)\n\n```csharp\nint a = 1;\n```\n\n---\n";

        MarkdownCodeBlock block = Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", Markdown, ["net9"]));

        Assert.Null(block.Problem);
        Assert.Equal("net9", block.Framework);
    }
}
