using System;
using System.Collections.Generic;

using Xunit;

namespace CodeRules.GuideBlocks.Tests;

public sealed class BlockCompilerTests
{
    private static readonly BlockCompiler Compiler = new(TestPlaceholders.Source);

    private static IReadOnlyList<string> CompileMarkdown(string markdown)
        => Compiler.Compile(Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", markdown, ["net10", "net11"])), TestContext.Current.CancellationToken);

    [Fact]
    public void ABrokenBlockReportsTheMarkdownFileAndLine()
    {
        // The redundant using draws a hidden diagnostic ahead of the error, and the error spans two lines.
        string finding = Assert.Single(CompileMarkdown("Text.\n\n```csharp\nusing System;\nint a = string.Concat(\"b\",\n    \"c\");\n```\n"));

        Assert.StartsWith("docs/x.md(5,9): error CS0029: ", finding, StringComparison.Ordinal);
        Assert.Contains("'string'", finding, StringComparison.Ordinal);
    }

    [Fact]
    public void ABlockThatUsesTheLibraryAndTheImplicitUsingsCompiles()
        => Assert.Empty(CompileMarkdown("```csharp\nusing CodeRules.GuideBlocks;\n\nList<string> names = [];\nIReadOnlyList<MarkdownCodeBlock> blocks = await client.BlocksAsync(cancellationToken);\nWebApplication app = WebApplication.CreateBuilder().Build();\nType[] types = [typeof(FileInfo), typeof(Enumerable), typeof(HttpClient), typeof(JsonContent), typeof(SemaphoreSlim), typeof(TaskScheduler), typeof(IWebHostEnvironment), typeof(HttpContext), typeof(IEndpointRouteBuilder), typeof(IConfiguration), typeof(IServiceCollection), typeof(IHostedService), typeof(ILogger)];\n```\n"));

    [Fact]
    public void ABlockWithTopLevelStatementsAndATypeCompiles()
        => Assert.Empty(CompileMarkdown("```csharp\nint a = 1;\nConsole.WriteLine(a);\n\npublic sealed class Radio;\n```\n"));

    [Fact]
    public void AnUnreadPrimaryConstructorParameterIsAllowedButAnotherWarningFails()
    {
        Assert.Empty(CompileMarkdown("```csharp\npublic sealed class Radio(CodeRules.GuideBlocks.GuideFiles other) { }\n```\n"));

        string finding = Assert.Single(CompileMarkdown("```csharp\nstring? text = null;\nConsole.WriteLine(text.Length);\n```\n"));

        Assert.Contains("warning CS8602", finding, StringComparison.Ordinal);
    }

    [Fact]
    public void AnErrorInABlockWithAJsonContextStillReportsFileAndLine()
    {
        IReadOnlyList<string> findings = CompileMarkdown("Text.\n```csharp\nusing System.Text.Json.Serialization;\n\n[JsonSerializable(typeof(Item))]\ninternal sealed partial class ItemContext : JsonSerializerContext;\n\ninternal sealed record class Item(string Name, Missing Other);\n```\n");

        Assert.Contains(findings, static finding => finding.StartsWith("docs/x.md(8,48): error CS0246: ", StringComparison.Ordinal));
        Assert.All(findings, static finding => Assert.StartsWith("docs/x.md(", finding, StringComparison.Ordinal));
    }

    [Fact]
    public void AFindingOfTheExtractorIsReportedWithoutCompiling()
    {
        string finding = Assert.Single(CompileMarkdown("```cs\nint a = 1;\n```\n"));

        Assert.StartsWith("docs/x.md(1,1): error DOC0001:", finding, StringComparison.Ordinal);
    }

    [Fact]
    public void AnErrorThatOnlyTheGeneratedJsonCodeHasIsReported()
    {
        // The unused using draws a hidden diagnostic on the block, which is no error of the block.
        IReadOnlyList<string> findings = CompileMarkdown("```csharp\nusing System.Text;\nusing System.Text.Json.Serialization;\n\n[JsonSerializable(typeof(Item))]\ninternal sealed partial class ItemContext : JsonSerializerContext\n{\n    public int Item => 1;\n}\n\ninternal sealed record class Item(string Name);\n```\n");

        Assert.Contains(findings, static finding => finding.Contains("error CS0102: ", StringComparison.Ordinal));
    }

    [Fact]
    public void AWarningOfTheSourceGeneratorIsReported()
    {
        IReadOnlyList<string> findings = CompileMarkdown("```csharp\nusing System.Text.Json.Serialization;\n\n[JsonSerializable(typeof(First.Item))]\n[JsonSerializable(typeof(Second.Item))]\ninternal sealed partial class ItemContext : JsonSerializerContext;\n\nnamespace First\n{\n    internal sealed record class Item(string Name);\n}\n\nnamespace Second\n{\n    internal sealed record class Item(string Name);\n}\n```\n");

        Assert.Contains(findings, static finding => finding.Contains("warning SYSLIB1031: ", StringComparison.Ordinal));
    }

    [Fact]
    public void AnErrorInThePlaceholdersIsReported()
    {
        BlockCompiler compiler = new("internal static class Broken { public static Missing client => default!; }");
        MarkdownCodeBlock block = new() { Path = "docs/x.md", Line = 1, Text = "int a = missing;" };

        IReadOnlyList<string> findings = compiler.Compile(block, TestContext.Current.CancellationToken);

        Assert.Contains(findings, static finding => finding.StartsWith("Placeholders.g.cs(1,46): error CS0246: ", StringComparison.Ordinal));
    }
}
