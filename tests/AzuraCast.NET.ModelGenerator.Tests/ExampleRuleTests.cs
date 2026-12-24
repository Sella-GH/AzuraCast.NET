using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rule that a sample value of the document becomes an <c language="xml">&lt;example&gt;</c> of the property.
/// </summary>
public sealed class ExampleRuleTests
{
    private const string Schemas = """
        Sample:
          type: object
          properties:
            name: {type: string, example: 'Radio <One> & Co'}
            count: {type: integer, example: 500}
            ratio: {type: number, example: 0.5}
            enabled: {type: boolean, example: true}
            plain: {type: string}
            nested: {type: object, example: {a: 1}}
            list: {type: array, items: {type: string}, example: [a, b]}
            joined: {type: array, items: {type: string}, example: 'a,b'}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas);

    private static string Sample
        => Generated.Source("AzuraCastSample");

    [Fact]
    public void AStringExampleIsWrittenAsItIsAndEscapedForXml()
        => Assert.Contains("/// <example>Radio &lt;One&gt; &amp; Co</example>", Sample, StringComparison.Ordinal);

    [Fact]
    public void ANumberAndABooleanExampleAreWrittenAsJsonText()
    {
        Assert.Contains("/// <example>500</example>", Sample, StringComparison.Ordinal);
        Assert.Contains("/// <example>0.5</example>", Sample, StringComparison.Ordinal);
        Assert.Contains("/// <example>true</example>", Sample, StringComparison.Ordinal);
    }

    [Fact]
    public void AnObjectOrArrayExampleOrAListWithATextExampleAndAMissingExampleWriteNoTag()
        => Assert.Equal(4, Sample.Split("<example>", StringSplitOptions.None).Length - 1);
}
