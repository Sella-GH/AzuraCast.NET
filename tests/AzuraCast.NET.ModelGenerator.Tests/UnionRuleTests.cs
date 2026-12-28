using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rule that types a property of several kinds of value as a C# 15 union, when System.Text.Json can tell the cases apart, and leaves it a <see cref="System.Text.Json.JsonElement"/> otherwise.
/// </summary>
public sealed class UnionRuleTests
{
    private const string Paths = """
        /things:
          get:
            operationId: getThings
            tags: ['Public: Miscellaneous']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Thing'}
          post:
            operationId: postThing
            tags: ['Public: Miscellaneous']
            requestBody:
              content:
                application/json:
                  schema: {$ref: '#/components/schemas/Thing'}
            responses:
              '200': {description: ok}
        """;

    private const string Schemas = """
        Member:
          type: object
          properties:
            id: {type: integer}
            name: {type: string, readOnly: true}
        Shape:
          type: object
          discriminator:
            propertyName: kind
            mapping:
              round: '#/components/schemas/Round'
          properties:
            kind: {type: string}
        Round:
          allOf:
            - {$ref: '#/components/schemas/Shape'}
            - type: object
              properties:
                radius: {type: number}
        Thing:
          type: object
          required: [required_value]
          properties:
            required_value:
              oneOf:
                - {type: string}
                - {type: integer}
            optional_value:
              anyOf:
                - {type: string}
                - {type: integer}
                - {type: object, nullable: true, enum: [null]}
            members:
              type: array
              items:
                oneOf:
                  - {$ref: '#/components/schemas/Member'}
                  - {type: integer, writeOnly: true}
            peaks:
              type: array
              items:
                oneOf:
                  - {type: number}
                  - {type: array, items: {type: number}}
            same_cases:
              oneOf:
                - {type: string}
                - {type: integer}
            numbers:
              oneOf:
                - {type: integer}
                - {type: number}
            two_objects:
              oneOf:
                - {$ref: '#/components/schemas/Member'}
                - {type: object, additionalProperties: {type: string}}
            shapes:
              oneOf:
                - {$ref: '#/components/schemas/Shape'}
                - {type: integer}
            nested:
              oneOf:
                - {type: string}
                - oneOf:
                    - {type: integer}
                    - {type: boolean}
            by_name:
              type: object
              additionalProperties:
                oneOf:
                  - {type: string}
                  - {type: integer}
            single:
              oneOf:
                - {type: string}
                - {type: object, nullable: true, enum: [null]}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths);

    [Fact]
    public void ASchemaOfTwoKindsOfValueIsAUnionOfItsCases()
    {
        string source = Generated.Source("AzuraCastStringOrInt64");

        Assert.Contains("public readonly union AzuraCastStringOrInt64(string, long);", source, StringComparison.Ordinal);
        Assert.Contains("""A value of the AzuraCast API that is <see cref="string"/> or <see cref="long"/>""", source, StringComparison.Ordinal);
        Assert.Contains("AzuraCast sends and accepts this case.", source, StringComparison.Ordinal);
        Assert.Contains("Thing.required_value -> AzuraCastStringOrInt64", Generated.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void AUnionFileHasNoCondition()
    {
        string source = Generated.Source("AzuraCastStringOrInt64");

        Assert.DoesNotContain("#if", source, StringComparison.Ordinal);
        Assert.DoesNotContain("#else", source, StringComparison.Ordinal);
        Assert.DoesNotContain("#endif", source, StringComparison.Ordinal);
        Assert.EndsWith("public readonly union AzuraCastStringOrInt64(string, long);\r\n", source, StringComparison.Ordinal);
    }

    [Fact]
    public void TheDocumentationOfAUnionNamesEachCaseAndWhenAzuraCastSendsIt()
    {
        string source = Generated.Source("AzuraCastMemberOrInt64");

        Assert.Contains("""The case <see cref="AzuraCastMember"/> is read from a JSON object.""", source, StringComparison.Ordinal);
        Assert.Contains("""The case <see cref="long"/> is read from a JSON number.""", source, StringComparison.Ordinal);
        Assert.Contains("AzuraCast sends this case in a response.", source, StringComparison.Ordinal);
        Assert.Contains("AzuraCast accepts this case in a request and never sends it.", source, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("post", "AzuraCast accepts this case in a request.")]
    [InlineData("get", "AzuraCast sends this case in a response.")]
    public void AUnionThatOnlyOneDirectionUsesNamesThatDirection(string method, string expected)
    {
        const string Holder = """
            Holder:
              type: object
              properties:
                value:
                  oneOf:
                    - {type: string}
                    - {type: integer}
            """;
        const string Schema = "{application/json: {schema: {$ref: '#/components/schemas/Holder'}}}";
        string paths = (string.Equals(method, "post", StringComparison.Ordinal))
            ? "/a:\n  post:\n    operationId: postA\n    tags: ['Public: Miscellaneous']\n    requestBody: {content: " + Schema + "}\n    responses:\n      '200': {description: ok}\n"
            : "/a:\n  get:\n    operationId: getA\n    tags: ['Public: Miscellaneous']\n    responses:\n      '200': {description: ok, content: " + Schema + "}\n";

        string source = GeneratorHarness.Run(Holder, paths).Source("AzuraCastStringOrInt64");

        Assert.Contains(expected, source, StringComparison.Ordinal);
        Assert.DoesNotContain("sends and accepts", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ARequiredPropertyOfAUnionIsRequired()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("    public required AzuraCastStringOrInt64 RequiredValue { get; init; }\r\n", source, StringComparison.Ordinal);
        Assert.DoesNotContain("JsonElement? RequiredValue", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ASchemaThatAlsoAllowsNullIsANullableUnion()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("    public AzuraCastStringOrInt64? OptionalValue { get; init; }\r\n", source, StringComparison.Ordinal);
        Assert.DoesNotContain("JsonElement? OptionalValue", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AListOfUnionsIsAListOfTheUnionAndKeepsItsEmptyDefault()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("    public IReadOnlyList<AzuraCastMemberOrInt64> Members\r\n    {\r\n        get;\r\n        init => field = value ?? [];\r\n    } = [];", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AListOfItemsThatCanBeNullHasAWordOfItsOwnInTheNameOfTheUnion()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                value:
                  oneOf:
                    - {type: integer}
                    - {type: array, items: {type: string, nullable: true}}
            """);

        string source = harness.Source("AzuraCastInt64OrNullableStringList");

        Assert.Contains("public readonly union AzuraCastInt64OrNullableStringList(long, IReadOnlyList<string?>);", source, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{$ref: '#/components/schemas/Mode'}")]
    [InlineData("{$ref: '#/components/schemas/Part'}")]
    [InlineData("{type: string, enum: [fast, slow, null]}")]
    public void ASchemaThatAllowsNullIsNoCaseOfAUnion(string enumCase)
    {
        string schemas = $$"""
            Mode: {type: string, enum: [fast, slow, null]}
            Part:
              type: object
              nullable: true
              properties:
                id: {type: integer}
            Thing:
              type: object
              properties:
                value:
                  oneOf:
                    - {type: integer}
                    - {{enumCase}}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(schemas, enumTexts: GeneratorHarness.Texts("AzuraCastMode", "AzuraCastMode.fast", "AzuraCastMode.slow"));

        Assert.Contains("public JsonElement? Value", harness.Source("AzuraCastThing"), StringComparison.Ordinal);
        Assert.Contains("a case allows null", harness.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void ANumberOrAnArrayOfNumbersIsAUnionOfTheNumberAndItsList()
    {
        string source = Generated.Source("AzuraCastDoubleOrDoubleList");

        Assert.Contains("public readonly union AzuraCastDoubleOrDoubleList(double, IReadOnlyList<double>);", source, StringComparison.Ordinal);
        Assert.Contains("using System.Collections.Generic;", source, StringComparison.Ordinal);
    }

    [Fact]
    public void PropertiesWithTheSameCasesShareOneUnion()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("public AzuraCastStringOrInt64 SameCases", source, StringComparison.Ordinal);
        Assert.Contains("Thing.same_cases -> AzuraCastStringOrInt64", Generated.Result.Report.Render(), StringComparison.Ordinal);
        Assert.Single(Generated.Result.Files, static file => file.RelativePath.EndsWith("/AzuraCastStringOrInt64.g.cs", StringComparison.Ordinal));
    }

    [Fact]
    public void AUnionLivesInTheFolderOfTheOperationsThatUseIt()
    {
        Assert.Equal("PublicApi/AzuraCastStringOrInt64.g.cs", Generated.PathOf("AzuraCastStringOrInt64"));
        Assert.Contains("namespace AzuraCast.Api.PublicApi;", Generated.Source("AzuraCastStringOrInt64"), StringComparison.Ordinal);
    }

    [Fact]
    public void TheContextRegistersEveryUnionWithoutACondition()
    {
        string context = Generated.Context;

        Assert.Contains("[JsonSerializable(typeof(AzuraCastDoubleOrDoubleList))]\r\n", context, StringComparison.Ordinal);
        Assert.Contains("[JsonSerializable(typeof(AzuraCastStringOrInt64))]\r\n", context, StringComparison.Ordinal);
        Assert.DoesNotContain("#if", context, StringComparison.Ordinal);
    }

    [Fact]
    public void ARequestPropertyOfAUnionStillMarksItselfWhenItIsSet()
    {
        string source = Generated.Source("AzuraCastThingCreateRequest");

        Assert.Contains("    public IReadOnlyList<AzuraCastMemberRequestOrInt64>? Members", source, StringComparison.Ordinal);
        Assert.DoesNotContain("IReadOnlyList<JsonElement>? Members", source, StringComparison.Ordinal);
        Assert.Contains("_setProperties.Mark(", source, StringComparison.Ordinal);
        Assert.Contains("public readonly union AzuraCastMemberRequestOrInt64(AzuraCastMemberRequest, long);", Generated.Source("AzuraCastMemberRequestOrInt64"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Thing.numbers: two cases are read from the same kind of JSON token (Number)")]
    [InlineData("Thing.two_objects: two cases are read from the same kind of JSON token (Object)")]
    [InlineData("Thing.shapes: the case Shape is polymorphic")]
    [InlineData("Thing.nested: a case is itself a combination of schemas")]
    [InlineData("Thing.by_name: the schema is the root of a body or the value of a dictionary")]
    public void ACompositionThatSystemTextJsonCannotReadAsAUnionStaysAJsonElementWithTheReasonInTheReport(string line)
        => Assert.Contains(line, Generated.Result.Report.Render(), StringComparison.Ordinal);

    [Fact]
    public void AFallbackPropertyIsAJsonElement()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("public JsonElement? Numbers { get; init; }", source, StringComparison.Ordinal);
        Assert.Contains("public JsonElement? TwoObjects { get; init; }", source, StringComparison.Ordinal);
        Assert.Contains("public JsonElement? Shapes { get; init; }", source, StringComparison.Ordinal);
        Assert.Contains("public JsonElement? Nested { get; init; }", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ADictionaryValueOfSeveralKindsStaysAJsonElement()
        => Assert.Contains("IReadOnlyDictionary<string, JsonElement> ByName", Generated.Source("AzuraCastThing"), StringComparison.Ordinal);

    [Fact]
    public void ASchemaThatIsOneKindOfValueOrNullIsNotAUnion()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("public string? Single { get; init; }", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AFileWithoutAUnionWritesNoCondition()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Plain:
              type: object
              properties:
                numbers:
                  oneOf:
                    - {type: integer}
                    - {type: number}
            """);

        Assert.DoesNotContain("#if", harness.Source("AzuraCastPlain"), StringComparison.Ordinal);
        Assert.DoesNotContain("#if", harness.Context, StringComparison.Ordinal);
    }
}
