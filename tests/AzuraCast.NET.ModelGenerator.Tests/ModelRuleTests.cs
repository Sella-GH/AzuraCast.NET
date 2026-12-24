using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules that turn a schema into a record, one test per rule.
/// </summary>
public sealed class ModelRuleTests
{
    private const string Schemas = """
        HasAutoIncrementId:
          type: object
          properties:
            id: {type: integer, readOnly: true}
        Owner:
          type: object
          required: [a]
          properties:
            a: {type: string}
        Thing:
          type: object
          required: [name, count, maybe]
          allOf:
            - {$ref: '#/components/schemas/HasAutoIncrementId'}
            - type: object
              properties:
                name: {type: string}
                maybe: {type: string, nullable: true}
                optional: {type: string}
                count: {type: integer}
                ratio: {type: number}
                when: {type: string, format: date-time}
                played_at: {type: integer}
                tags: {type: array, items: {type: string}}
                links: {type: object, additionalProperties: {type: string}}
                fields: {type: object, additionalProperties: {type: string, nullable: true}}
                notes: {type: array, items: {type: string, nullable: true}}
                clone: {type: array, items: {type: string}}
                locale: {$ref: '#/components/schemas/SupportedLocales'}
                owner:
                  oneOf:
                    - {$ref: '#/components/schemas/Owner'}
                    - {type: object, nullable: true, enum: [null]}
        SupportedLocales:
          type: string
          enum: [en_US, de_DE]
        Vue_Page:
          type: object
          properties: {x: {type: string}}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas);

    private static string Thing
        => Generated.Source("AzuraCastThing");

    private static TypeContext When()
    {
        HashSet<string> dependencies = [with(StringComparer.Ordinal)];

        return new()
        {
            OwnerKey = "Thing",
            OwnerTypeName = "AzuraCastThing",
            PropertyName = "when",
            ForRequest = false,
            Dependencies = dependencies
        };
    }

    [Fact]
    public void ARecordIsSealedAndItsPropertiesAreInitOnly()
    {
        Assert.Contains("public sealed record class AzuraCastThing", Thing, StringComparison.Ordinal);
        Assert.Contains("public required string Name { get; init; }", Thing, StringComparison.Ordinal);
    }

    [Fact]
    public void APropertyIsRequiredOnlyWhenTheDocumentRequiresItAndItIsNotNullable()
    {
        Assert.Contains("public required long Count { get; init; }", Thing, StringComparison.Ordinal);
        Assert.Contains("public string Optional\r\n    {\r\n        get;\r\n        init => field = value ?? string.Empty;\r\n    } = string.Empty;", Thing, StringComparison.Ordinal);
        Assert.Contains("public string? Maybe { get; init; }", Thing, StringComparison.Ordinal);
        Assert.DoesNotContain("required string? Maybe", Thing, StringComparison.Ordinal);
    }

    [Fact]
    public void ANumberIsADoubleAndAnIntegerIsALong()
    {
        Assert.Contains("public double Ratio { get; init; }", Thing, StringComparison.Ordinal);
        Assert.Contains("long Count", Thing, StringComparison.Ordinal);
    }

    [Fact]
    public void ADateTimeIsADateTimeOffset()
        => Assert.Contains("public DateTimeOffset When { get; init; }", Thing, StringComparison.Ordinal);

    [Fact]
    public void ASchemaThatResolvesToDateTimeStopsTheGenerator()
    {
        ResolvedType type = new() { Name = "DateTime", IsNullable = false };
        TypeContext context = When();

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => TypeResolver.RefuseDateTime(type, context));

        Assert.Contains("Thing.when resolves to DateTime", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ASchemaThatResolvesToDateTimeOffsetPassesTheDateTimeCheck()
    {
        ResolvedType type = new() { Name = "DateTimeOffset", IsNullable = true };

        Assert.Same(type, TypeResolver.RefuseDateTime(type, When()));
    }

    [Fact]
    public void AnIntegerWhoseNameMarksUnixSecondsIsADateTimeOffsetWithTheConverter()
    {
        Assert.Contains("[JsonConverter(typeof(AzuraCastUnixSecondsConverter))]", Thing, StringComparison.Ordinal);
        Assert.Contains("public DateTimeOffset PlayedAt { get; init; }", Thing, StringComparison.Ordinal);
    }

    [Fact]
    public void AnArrayIsAReadOnlyList()
        => Assert.Contains("public IReadOnlyList<string> Tags\r\n    {\r\n        get;\r\n        init => field = value ?? [];\r\n    } = [];", Thing, StringComparison.Ordinal);

    [Fact]
    public void ALinksObjectIsAReadOnlyDictionaryOfStringsThatReadsAnEmptyPhpArray()
    {
        Assert.Contains("[JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]", Thing, StringComparison.Ordinal);
        Assert.Contains("public IReadOnlyDictionary<string, string> Links\r\n    {\r\n        get;\r\n        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);\r\n    } = new Dictionary<string, string>(StringComparer.Ordinal);", Thing, StringComparison.Ordinal);
    }

    [Fact]
    public void ANullableItemOrDictionaryValueKeepsItsNullability()
    {
        Assert.Contains("public IReadOnlyDictionary<string, string?> Fields\r\n    {\r\n        get;\r\n        init => field = value ?? new Dictionary<string, string?>(StringComparer.Ordinal);\r\n    } = new Dictionary<string, string?>(StringComparer.Ordinal);", Thing, StringComparison.Ordinal);
        Assert.Contains("public IReadOnlyList<string?> Notes\r\n    {\r\n        get;\r\n        init => field = value ?? [];\r\n    } = [];", Thing, StringComparison.Ordinal);
    }

    [Fact]
    public void AnAllOfIsFlattenedIntoOneRecordWithoutABaseType()
    {
        Assert.Contains("public long Id { get; init; }", Thing, StringComparison.Ordinal);
        Assert.DoesNotContain("record class AzuraCastThing :", Thing, StringComparison.Ordinal);
        Assert.False(Generated.HasType("AzuraCastHasAutoIncrementId"));
    }

    [Fact]
    public void AOneOfOfAReferenceAndANullableEmptyObjectIsANullableReference()
        => Assert.Contains("public AzuraCastOwner? Owner { get; init; }", Thing, StringComparison.Ordinal);

    [Fact]
    public void AnOpenSetEnumIsAString()
    {
        Assert.Contains("public string Locale\r\n    {\r\n        get;\r\n        init => field = value ?? string.Empty;\r\n    } = string.Empty;", Thing, StringComparison.Ordinal);
        Assert.False(Generated.HasType("AzuraCastSupportedLocale"));
        Assert.Contains("SupportedLocales", Generated.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void ATypeNameHasThePrefixAndLosesTheApiPrefixAndTheUnderscores()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Api_Now_Playing_Thing:
              type: object
              properties: {a: {type: string}}
            """);

        Assert.True(harness.HasType("AzuraCastNowPlayingThing"));
    }

    [Fact]
    public void TwoSchemasThatDeriveTheSameNameStopTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Api_Same:
              type: object
              properties: {a: {type: string}}
            Same:
              type: object
              properties: {b: {type: string}}
            """));

        Assert.Contains("Add a name to GeneratorRules", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AListedNameOverrideResolvesTheCollision()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Api_StationSchedule:
              type: object
              properties: {a: {type: string}}
            StationSchedule:
              type: object
              properties: {b: {type: string}}
            """);

        Assert.True(harness.HasType("AzuraCastStationScheduleEntry"));
        Assert.True(harness.HasType("AzuraCastStationSchedule"));
    }

    [Fact]
    public void AListedSpellingOverrideRenamesAPropertyThatARecordCannotHave()
        => Assert.Contains("public IReadOnlyList<string> Parts\r\n    {\r\n        get;\r\n        init => field = value ?? [];\r\n    } = [];", Thing, StringComparison.Ordinal);

    [Fact]
    public void ASchemaOfAWebInterfacePageGetsNoType()
    {
        Assert.False(Generated.HasType("AzuraCastVuePage"));
        Assert.Contains("Vue_Page", Generated.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void TheOutputIsTheSameOnEveryRun()
    {
        GeneratorHarness second = GeneratorHarness.Run(Schemas);

        Assert.Equal(Generated.Result.Files.Select(static file => (file.RelativePath, file.Content)), second.Result.Files.Select(static file => (file.RelativePath, file.Content)));
        Assert.Equal(Generated.Result.Report.Render(), second.Result.Report.Render());
    }

    [Fact]
    public void TwoPropertiesThatGiveOneCSharpNameStopTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                a_b: {type: string}
                aB: {type: string}
            """));

        Assert.Contains("AB twice", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ADigitAtTheStartOfAPropertyNameGetsTheValuePrefix()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                2fa: {type: string}
            """);

        string source = harness.Source("AzuraCastThing");

        Assert.Contains("public string Value2fa", source, StringComparison.Ordinal);
        Assert.Contains("[JsonPropertyName(\"2fa\")]", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ANameOfTheResponseRequiredExtensionThatMatchesNoPropertyStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run
        (
            """
                Whole:
                  type: object
                  x-responseRequired: [part, mising]
                  properties:
                    part: {type: string}
                """,
            """
                /wholes:
                  get:
                    operationId: getWhole
                    tags: ['Stations: General']
                    responses:
                      '200':
                        description: ok
                        content:
                          application/json:
                            schema: {$ref: '#/components/schemas/Whole'}
                """
        ));

        Assert.Contains("'mising'", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Whole", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AResponseRequiredNameMatchesAPropertyThatTheSchemaInheritsThroughAllOf()
    {
        GeneratorHarness harness = GeneratorHarness.Run
        (
            """
                Base:
                  type: object
                  properties:
                    inherited: {$ref: '#/components/schemas/Part'}
                Part:
                  type: object
                  properties:
                    x: {type: string}
                Whole:
                  allOf:
                    - {$ref: '#/components/schemas/Base'}
                    - type: object
                      x-responseRequired: [inherited]
                      properties:
                        own: {type: string}
                """,
            """
                /wholes:
                  get:
                    operationId: getWhole
                    tags: ['Stations: General']
                    responses:
                      '200':
                        description: ok
                        content:
                          application/json:
                            schema: {$ref: '#/components/schemas/Whole'}
                """
        );

        Assert.Contains("public required AzuraCastPart Inherited { get; init; }", harness.Source("AzuraCastWhole"), StringComparison.Ordinal);
    }

    [Fact]
    public void ASharedSchemaThatAllowsNullMakesThePropertyNullable()
    {
        const string NullableSchemas = """
            Mode: {type: string, nullable: true, enum: [fast, slow]}
            Part: {type: object, nullable: true, properties: {name: {type: string}}}
            Thing:
              type: object
              required: [mode, part]
              properties:
                mode: {$ref: '#/components/schemas/Mode'}
                part: {$ref: '#/components/schemas/Part'}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(NullableSchemas, enumTexts: GeneratorHarness.Texts("AzuraCastMode", "AzuraCastMode.fast", "AzuraCastMode.slow"));

        string source = harness.Source("AzuraCastThing");

        Assert.Contains("public AzuraCastMode? Mode", source, StringComparison.Ordinal);
        Assert.Contains("public AzuraCastPart? Part", source, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{type: object, nullable: true, allOf: [{$ref: '#/components/schemas/Part'}]}")]
    [InlineData("{type: object, nullable: true, oneOf: [{$ref: '#/components/schemas/Part'}]}")]
    [InlineData("{type: object, nullable: true, anyOf: [{$ref: '#/components/schemas/Part'}]}")]
    public void AWrapperOfOneReferenceThatAllowsNullMakesThePropertyNullable(string wrapper)
    {
        string schemas = $$"""
            Part:
              type: object
              properties:
                a: {type: string}
            Thing:
              type: object
              required: [part]
              properties:
                part: {{wrapper}}
            """;

        Assert.Contains("public AzuraCastPart? Part { get; init; }", GeneratorHarness.Run(schemas).Source("AzuraCastThing"), StringComparison.Ordinal);
    }

    [Fact]
    public void TwoTypesWhoseFileNamesDifferOnlyInCaseStopTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Thing:
              type: object
              properties: {a: {type: string}}
            THING:
              type: object
              properties: {b: {type: string}}
            """));

        Assert.Contains("AzuraCastTHING.g.cs and AzuraCastThing.g.cs differ only in letter case", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{properties: {a: {type: string}}}")]
    [InlineData("{items: {type: string}}")]
    [InlineData("{additionalProperties: {type: string}}")]
    [InlineData("{type: array, items: {properties: {a: {type: string}}}}")]
    public void AnUntypedSchemaWithAShapeStopsTheGenerator(string schema)
    {
        string schemas = $$"""
            Thing:
              type: object
              properties:
                value: {{schema}}
            """;

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(schemas));

        Assert.Contains("The schema of Thing.value has properties, items or additionalProperties but no type", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnUntypedSchemaBehindAReferenceIsNamedInTheMessage()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                tags: {$ref: '#/components/schemas/Tags'}
            Tags: {items: {type: string}}
            """));

        Assert.Contains("The schema of Thing.tags, through the component Tags, has properties, items or additionalProperties but no type", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void APropertyWhoseNameHasNoLetterOrDigitStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("Thing: {type: object, properties: {'@': {type: string}}}"));

        Assert.Contains("The name @ has no ASCII letter or digit", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Tree: {type: object, additionalProperties: {$ref: '#/components/schemas/Tree'}}")]
    [InlineData("Tree: {type: array, items: {$ref: '#/components/schemas/Tree'}}")]
    [InlineData("Tree: {type: object, additionalProperties: {$ref: '#/components/schemas/Branch'}}\nBranch: {type: array, items: {$ref: '#/components/schemas/Tree'}}")]
    [InlineData("Tree: {oneOf: [{type: string}, {type: array, items: {$ref: '#/components/schemas/Tree'}}]}")]
    public void ASchemaThatRefersToItselfWithoutARecordStopsTheGenerator(string aliases)
    {
        string schemas = aliases + "\nThing:\n  type: object\n  properties:\n    value: {$ref: '#/components/schemas/Tree'}";

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(schemas));

        Assert.Contains("refers to itself", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Tree", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ASchemaThatRefersToItselfThroughARecordIsAMapOfTheRecord()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Tree: {type: object, additionalProperties: {$ref: '#/components/schemas/Node'}}
            Node:
              type: object
              properties:
                children: {$ref: '#/components/schemas/Tree'}
            """);

        Assert.Contains("public IReadOnlyDictionary<string, AzuraCastNode> Children", harness.Source("AzuraCastNode"), StringComparison.Ordinal);
    }

    [Fact]
    public void AWireNameWithAQuotationMarkABackslashOrAControlCharacterIsEscapedInEveryLiteral()
    {
        const string schemas = """
            Thing:
              type: object
              properties:
                'a"b': {type: string}
                'c\d': {type: string}
                "e\tf": {type: string}
            Mode: {type: string, enum: ['x\y', 'q"r']}
            Base:
              type: object
              properties:
                'ty"pe': {type: string}
              discriminator:
                propertyName: 'ty"pe'
                mapping:
                  'o"ne': '#/components/schemas/Base_One'
            Base_One:
              allOf:
                - {$ref: '#/components/schemas/Base'}
            """;
        const string paths = """
            /a:
              post:
                operationId: postA
                tags: ['Stations: Media']
                parameters: [{name: 'p"q', in: query, schema: {type: string}}]
                requestBody:
                  content:
                    application/json:
                      schema: {$ref: '#/components/schemas/Thing'}
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        schema: {$ref: '#/components/schemas/Thing'}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(schemas, paths, enumTexts: GeneratorHarness.Texts("AzuraCastMode", "AzuraCastMode.x\\y", "AzuraCastMode.q\"r"));

        string record = harness.Source("AzuraCastThing");
        Assert.Contains("""[JsonPropertyName("a\"b")]""", record, StringComparison.Ordinal);
        Assert.Contains("""[JsonPropertyName("c\\d")]""", record, StringComparison.Ordinal);
        Assert.Contains("""[JsonPropertyName("e\u0009f")]""", record, StringComparison.Ordinal);
        Assert.Contains("\"a\\\"b\" => _setProperties.IsMarked(0),", harness.Source("AzuraCastThingCreateRequest"), StringComparison.Ordinal);
        string mode = harness.Source("AzuraCastMode");
        Assert.Contains("""[JsonStringEnumMemberName("x\\y")]""", mode, StringComparison.Ordinal);
        Assert.Contains("""[JsonStringEnumMemberName("q\"r")]""", mode, StringComparison.Ordinal);
        string polymorphic = harness.Source("AzuraCastBase");
        Assert.Contains("""TypeDiscriminatorPropertyName = "ty\"pe",""", polymorphic, StringComparison.Ordinal);
        Assert.Contains("""[JsonDerivedType(typeof(AzuraCastBaseOne), "o\"ne")]""", polymorphic, StringComparison.Ordinal);
        Assert.Contains("""PQ = "p\"q";""", harness.Source("AzuraCastParameterNames"), StringComparison.Ordinal);
        Assert.Contains("""new(name: "p\"q",""", harness.Source("StationsMediaOperations"), StringComparison.Ordinal);
    }

    [Fact]
    public void AWireNameWithAQuotationMarkIsEscapedInTheContractTableAndInASuppression()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                'in"ner': {type: object, properties: {a: {type: string}}}
                '"object"': {type: string}
            """);

        Assert.Contains("""["inline:Thing.in\"ner:False"]""", harness.Result.ContractMap.Content, StringComparison.Ordinal);
        Assert.Contains("""The AzuraCast API names the property \"object\" (""", harness.Source("AzuraCastThing"), StringComparison.Ordinal);
    }
}
