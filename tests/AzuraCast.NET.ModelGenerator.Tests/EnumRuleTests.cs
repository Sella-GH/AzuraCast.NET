using System;
using System.Linq;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules that turn an enum schema into a C# enum.
/// </summary>
public sealed class EnumRuleTests
{
    private const string Schemas = """
        Kinds:
          type: string
          enum: [Plain, with_wire]
        Levels:
          type: integer
          enum: [0, 1]
          x-enumNames: [Low, High]
        Speeds:
          type: string
          description: 'How fast the thing plays'
          enum: [fast]
        """;

    private static readonly string[] TextKeys = ["AzuraCastKind", "AzuraCastKind.Plain", "AzuraCastKind.with_wire", "AzuraCastLevel", "AzuraCastLevel.0", "AzuraCastLevel.1", "AzuraCastSpeed.fast"];
    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts(TextKeys));

    [Fact]
    public void AMemberAndAnEnumThatTheDocumentDoesNotDescribeTakeTheirSummariesFromTheEnumTexts()
    {
        string source = Generated.Source("AzuraCastKind");

        Assert.Contains("/// Text of AzuraCastKind.\r\n", source, StringComparison.Ordinal);
        Assert.Contains("/// Text of AzuraCastKind.with_wire.\r\n    /// </summary>\r\n    [JsonStringEnumMemberName(\"with_wire\")]", source, StringComparison.Ordinal);
        Assert.Contains("/// Text of AzuraCastLevel.0.\r\n    /// </summary>\r\n    Low = 0,", Generated.Source("AzuraCastLevel"), StringComparison.Ordinal);
    }

    [Fact]
    public void AnEnumThatTheDocumentDescribesKeepsTheDescription()
    {
        string source = Generated.Source("AzuraCastSpeed");

        Assert.Contains("/// How fast the thing plays.\r\n", source, StringComparison.Ordinal);
        Assert.Contains("/// Text of AzuraCastSpeed.fast.\r\n", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AnEnumOrAValueWithoutATextStopsTheGenerator()
    {
        string[] keys = [.. TextKeys.Where(static key => key is not ("AzuraCastKind" or "AzuraCastKind.with_wire"))];

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts(keys)));

        Assert.Contains("EnumTexts.All has no summary for: AzuraCastKind, AzuraCastKind.with_wire. Add one for each.", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("that no enum needs", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ATextForAValueThatTheDocumentDoesNotListOrForAnEnumThatItDescribesStopsTheGenerator()
    {
        string[] keys = [.. TextKeys, "AzuraCastLevel.2", "AzuraCastSpeed"];

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts(keys)));

        Assert.Contains("that no enum needs, for a value the document does not list or an enum the document describes: AzuraCastLevel.2, AzuraCastSpeed. Remove them.", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("has no summary", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AStringEnumNamesTheWireValueOnlyWhereItDiffersFromTheMemberName()
    {
        string source = Generated.Source("AzuraCastKind");

        Assert.Contains("""[JsonStringEnumMemberName("with_wire")]""", source, StringComparison.Ordinal);
        Assert.DoesNotContain("""[JsonStringEnumMemberName("Plain")]""", source, StringComparison.Ordinal);
        Assert.Contains("WithWire", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AnEnumThatAllowsNullKeepsTheNameOfEachOtherValue()
    {
        const string schemas = """
            Levels:
              type: integer
              enum: [0, null, 1]
              x-enumNames: [Low, Unknown, High]
            """;

        string source = GeneratorHarness.Run(schemas, enumTexts: GeneratorHarness.Texts("AzuraCastLevel", "AzuraCastLevel.0", "AzuraCastLevel.1")).Source("AzuraCastLevel");

        Assert.Contains("Low = 0,", source, StringComparison.Ordinal);
        Assert.Contains("High = 1", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Unknown", source, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Mode: {type: string, nullable: true, enum: [null]}", "Mode")]
    [InlineData("Thing: {type: object, properties: {mode: {type: string, nullable: true, enum: [null]}}}", "Thing.mode")]
    public void AnEnumWithoutAValueButNullStopsTheGenerator(string schemas, string owner)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(schemas));

        Assert.Contains($"The enum {owner} lists no value but null.", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnIntegerEnumReadsAndWritesNumbers()
    {
        string source = Generated.Source("AzuraCastLevel");

        Assert.Contains("[JsonConverter(typeof(JsonNumberEnumConverter<AzuraCastLevel>))]", source, StringComparison.Ordinal);
        Assert.Contains("Low = 0,", source, StringComparison.Ordinal);
        Assert.DoesNotContain("JsonStringEnumMemberName", source, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Mode: {type: string, enum: ['', a]}", "Mode", "\"\"")]
    [InlineData("Mode: {type: string, enum: ['*']}", "Mode", "\"*\"")]
    [InlineData("Mode: {type: integer, enum: [1, auto]}", "Mode", "\"auto\"")]
    [InlineData("Mode: {type: string, enum: [auto, 1]}", "Mode", "1")]
    [InlineData("Mode: {type: number, enum: [1.5]}", "Mode", "1.5")]
    [InlineData("Thing: {type: object, properties: {mode: {type: string, enum: [a, '*']}}}", "Thing.mode", "\"*\"")]
    public void AValueThatGivesNoMemberStopsTheGenerator(string schemas, string owner, string value)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(schemas));

        Assert.Contains($"The enum {owner} lists the value {value}, which", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnEmptyTextTakesTheNameThatTheDocumentGivesIt()
    {
        GeneratorHarness harness = GeneratorHarness.Run("Mode: {type: string, enum: ['', a], x-enumNames: [NotSet, A]}", enumTexts: GeneratorHarness.Texts("AzuraCastMode", "AzuraCastMode.", "AzuraCastMode.a"));

        Assert.Contains("/// Text of AzuraCastMode..\r\n    /// </summary>\r\n    [JsonStringEnumMemberName(\"\")]\r\n    NotSet,", harness.Source("AzuraCastMode"), StringComparison.Ordinal);
    }

    [Fact]
    public void AValueWithoutALetterTakesTheNameThatTheDocumentGivesIt()
    {
        GeneratorHarness harness = GeneratorHarness.Run("Mode: {type: string, enum: ['*'], x-enumNames: [All]}", enumTexts: GeneratorHarness.Texts("AzuraCastMode", "AzuraCastMode.*"));

        Assert.Contains("[JsonStringEnumMemberName(\"*\")]\r\n    All", harness.Source("AzuraCastMode"), StringComparison.Ordinal);
    }
}
