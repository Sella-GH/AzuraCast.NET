using System;
using System.Collections.Generic;
using System.Linq;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules that keep the generated code free of analyser warnings, as hand-written code is.
/// </summary>
public sealed class GeneratedStyleRuleTests
{
    private const string Schemas = """
        Gadget:
          type: object
          required: [id]
          properties:
            id: {type: string}
            listen_url: {type: string}
            guid: {type: string}
            class: {type: string}
            count: {type: integer}
        Stream:
          type: object
          properties:
            id: {type: string}
        Steps:
          type: integer
          enum: [1, 2]
          x-enumNames: [First, Second]
        Levels:
          type: integer
          enum: [0, 1]
          x-enumNames: [Zero, One]
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts("AzuraCastStep", "AzuraCastStep.1", "AzuraCastStep.2", "AzuraCastLevel", "AzuraCastLevel.0", "AzuraCastLevel.1"));

    [Fact]
    public void TheFileCarriesNoGeneratedCodeHeaderAndNoNullableDirective()
    {
        string source = Generated.Source("AzuraCastGadget");

        Assert.StartsWith("// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.", source, StringComparison.Ordinal);
        Assert.DoesNotContain("auto-generated", source, StringComparison.Ordinal);
        Assert.DoesNotContain("#nullable", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AUrlStringAndAPropertyNamedAfterATypeCarryANarrowSuppressionWithAJustification()
    {
        string source = Generated.Source("AzuraCastGadget");

        Assert.Contains("""[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = """, source, StringComparison.Ordinal);
        Assert.Contains("""[SuppressMessage("Naming", "CA1720:Identifiers should not contain type names", Justification = """, source, StringComparison.Ordinal);
        Assert.Contains("using System.Diagnostics.CodeAnalysis;", source, StringComparison.Ordinal);
        Assert.DoesNotContain("#pragma warning disable CA1056", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ATypeNameWithAReservedSuffixAndAnEnumWithoutAZeroCarryASuppression()
    {
        Assert.Contains("[SuppressMessage(\"Naming\", \"CA1711:Identifiers should not have incorrect suffix\"", Generated.Source("AzuraCastStream"), StringComparison.Ordinal);
        Assert.Contains("[SuppressMessage(\"Design\", \"CA1008:Enums should have zero value\"", Generated.Source("AzuraCastStep"), StringComparison.Ordinal);
        Assert.DoesNotContain("CA1008", Generated.Source("AzuraCastLevel"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("AzuraCastGadget")]
    [InlineData("AzuraCastStream")]
    [InlineData("AzuraCastStep")]
    public void EverySuppressionEndsWithTheDayOnWhichItWasAdded(string typeName)
    {
        List<string> suppressions = [.. Generated.Source(typeName).Split("\r\n").Where(static line => line.Contains("[SuppressMessage(", StringComparison.Ordinal))];

        Assert.NotEmpty(suppressions);
        Assert.All(suppressions, static line => Assert.EndsWith(""" (2026-12-13).")]""", line, StringComparison.Ordinal));
    }

    [Fact]
    public void AKeywordIsDocumentedWithLangwordAndOtherCodeWithALanguage()
    {
        string source = Generated.Source("AzuraCastGadget");

        Assert.Contains("""The <see langword="class"/> property of the AzuraCast API.""", source, StringComparison.Ordinal);
        Assert.Contains("""The <c language="text">count</c> property of the AzuraCast API.""", source, StringComparison.Ordinal);
        Assert.DoesNotContain("<c>", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AStringDictionaryDefaultNamesItsComparer()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Holder:
              type: object
              properties:
                links:
                  type: object
                  additionalProperties: {type: string}
            """);

        string source = harness.Source("AzuraCastHolder");

        Assert.Contains("new Dictionary<string, string>(StringComparer.Ordinal)", source, StringComparison.Ordinal);
        Assert.Contains("using System;", source, StringComparison.Ordinal);
    }
}
