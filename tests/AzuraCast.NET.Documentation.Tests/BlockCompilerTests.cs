using System;
using System.Collections.Generic;

using Xunit;

namespace AzuraCast.NET.Documentation.Tests;

public sealed class BlockCompilerTests
{
    private static IReadOnlyList<string> CompileMarkdown(string markdown)
        => BlockCompiler.Compile(Assert.Single(MarkdownBlockExtractor.Extract("docs/x.md", markdown)));

    [Fact]
    public void ABrokenBlockReportsTheMarkdownFileAndLine()
    {
        string finding = Assert.Single(CompileMarkdown("Text.\n\n```csharp\nint a = 1;\nint b = missing + a;\n```\n"));

        Assert.StartsWith("docs/x.md(5,9): error CS0103: ", finding, StringComparison.Ordinal);
        Assert.Contains("'missing'", finding, StringComparison.Ordinal);
    }

    [Fact]
    public void ABlockThatUsesTheLibraryAndTheImplicitUsingsCompiles()
        => Assert.Empty(CompileMarkdown("```csharp\nusing AzuraCast.Api;\n\nList<string> names = [];\nawait client.PublicApi.Stations.ListAsync(cancellationToken);\nWebApplication app = WebApplication.CreateBuilder().Build();\n```\n"));

    [Fact]
    public void ABlockWithTopLevelStatementsAndATypeCompiles()
        => Assert.Empty(CompileMarkdown("```csharp\nint a = 1;\nConsole.WriteLine(a);\n\npublic sealed class Radio;\n```\n"));

    [Fact]
    public void ALocalShadowsAPlaceholder()
        => Assert.Empty(CompileMarkdown("```csharp\nstring client = \"x\";\nConsole.WriteLine(client.Length);\n```\n"));

    [Fact]
    public void AnUnreadPrimaryConstructorParameterIsAllowedButAnotherWarningFails()
    {
        Assert.Empty(CompileMarkdown("```csharp\npublic sealed class Radio(AzuraCast.Api.IAzuraCastClient other) { }\n```\n"));

        string finding = Assert.Single(CompileMarkdown("```csharp\nstring? text = null;\nConsole.WriteLine(text.Length);\n```\n"));

        Assert.Contains("warning CS8602", finding, StringComparison.Ordinal);
    }

    [Fact]
    public void ASourceGeneratedJsonContextCompiles()
        => Assert.Empty(CompileMarkdown("```csharp\nusing System.Text.Json.Serialization;\n\n[JsonSerializable(typeof(Item))]\ninternal sealed partial class ItemContext : JsonSerializerContext;\n\ninternal sealed record class Item(string Name);\n```\n"));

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
}
