using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rule that turns a discriminator into a polymorphic record.
/// </summary>
public sealed class PolymorphismRuleTests
{
    private const string RequestSchemas = """
        Base:
          type: object
          required: [type]
          properties:
            type: {type: string}
            name: {type: string}
          discriminator:
            propertyName: type
            mapping:
              one: '#/components/schemas/Base_One'
        Base_One:
          allOf:
            - {$ref: '#/components/schemas/Base'}
            - type: object
              properties:
                extra: {type: string}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run("""
        Base:
          type: object
          required: [type]
          properties:
            type: {type: string}
          discriminator:
            propertyName: type
            mapping:
              one: '#/components/schemas/Base_One'
              two: '#/components/schemas/Base_Two'
        Base_One:
          allOf:
            - {$ref: '#/components/schemas/Base'}
            - type: object
              properties:
                extra: {type: string}
        Base_Two:
          allOf:
            - {$ref: '#/components/schemas/Base'}
        """);

    [Fact]
    public void ADiscriminatorMakesTheBaseRecordPolymorphicWithOneDerivedTypePerMapping()
    {
        string source = Generated.Source("AzuraCastBase");

        Assert.Contains("""[JsonPolymorphic(TypeDiscriminatorPropertyName = "type", IgnoreUnrecognizedTypeDiscriminators = true)]""", source, StringComparison.Ordinal);
        Assert.Contains("""[JsonDerivedType(typeof(AzuraCastBaseOne), "one")]""", source, StringComparison.Ordinal);
        Assert.Contains("""[JsonDerivedType(typeof(AzuraCastBaseTwo), "two")]""", source, StringComparison.Ordinal);

        // Concrete, so that an unknown type is read as the base.
        Assert.Contains("public record class AzuraCastBase", source, StringComparison.Ordinal);
    }

    [Fact]
    public void TheBaseOfARequestIsAbstractWithAnInternalHookAndItsDerivedRecordsAreSealed()
    {
        GeneratorHarness harness = GeneratorHarness.Run(RequestSchemas, """
            /bases:
              post:
                operationId: postBase
                tags: ['Stations: Web Hooks']
                requestBody:
                  content:
                    application/json:
                      schema: {$ref: '#/components/schemas/Base'}
                responses:
                  '200': {description: ok}
            """);

        string baseSource = harness.Source("AzuraCastBaseCreateRequest");
        string derivedSource = harness.Source("AzuraCastBaseOneCreateRequest");

        Assert.Contains("public abstract record class AzuraCastBaseCreateRequest : IAzuraCastRequestBody", baseSource, StringComparison.Ordinal);
        Assert.Contains("private protected virtual bool IsPropertySetCore(string jsonPropertyName)", baseSource, StringComparison.Ordinal);
        Assert.DoesNotContain("protected virtual", baseSource.Replace("private protected virtual", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
        Assert.Contains("public sealed record class AzuraCastBaseOneCreateRequest : AzuraCastBaseCreateRequest", derivedSource, StringComparison.Ordinal);
        Assert.Contains("private protected override bool IsPropertySetCore(string jsonPropertyName)", derivedSource, StringComparison.Ordinal);
    }

    [Fact]
    public void ADerivedRecordInheritsFromTheBaseAndKeepsOnlyItsOwnProperties()
    {
        string source = Generated.Source("AzuraCastBaseOne");

        Assert.Contains("public sealed record class AzuraCastBaseOne : AzuraCastBase", source, StringComparison.Ordinal);
        Assert.Contains("public string Extra\r\n    {\r\n        get;\r\n        init => field = value ?? string.Empty;\r\n    } = string.Empty;", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Type {", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ADerivedRecordThatAnOperationReturnsBeforeItsBaseStillInherits()
    {
        GeneratorHarness harness = GeneratorHarness.Run(RequestSchemas, """
            /a:
              get:
                operationId: getOne
                tags: ['Stations: Web Hooks']
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        schema: {$ref: '#/components/schemas/Base_One'}
            """);

        Assert.Contains("public sealed record class AzuraCastBaseOne : AzuraCastBase", harness.Source("AzuraCastBaseOne"), StringComparison.Ordinal);
        Assert.Contains("""[JsonDerivedType(typeof(AzuraCastBaseOne), "one")]""", harness.Source("AzuraCastBase"), StringComparison.Ordinal);
    }

    [Fact]
    public void ADerivedSchemaWhoseNameSortsBeforeItsBaseStillInherits()
    {
        GeneratorHarness harness = GeneratorHarness.Run("""
            Api_Dog:
              allOf:
                - {$ref: '#/components/schemas/Api_Pet'}
                - type: object
                  properties:
                    owner: {type: string}
            Api_Pet:
              type: object
              required: [type]
              properties:
                type: {type: string}
              discriminator:
                propertyName: type
                mapping:
                  dog: '#/components/schemas/Api_Dog'
            """);

        Assert.Contains("""[JsonDerivedType(typeof(AzuraCastDog), "dog")]""", harness.Source("AzuraCastPet"), StringComparison.Ordinal);
        Assert.Contains("public sealed record class AzuraCastDog : AzuraCastPet", harness.Source("AzuraCastDog"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""
        /bases:
          post:
            operationId: postBase
            tags: ['Stations: Web Hooks']
            requestBody:
              content:
                application/json:
                  schema: {$ref: '#/components/schemas/Base'}
            responses:
              '200': {description: ok}
        """)]
    public void ADiscriminatorWithoutAMappingStopsTheGenerator(string paths)
    {
        const string schemas = """
            Base:
              type: object
              properties:
                type: {type: string}
                name: {type: string}
              discriminator: {propertyName: type}
            """;

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(schemas, paths));

        Assert.Contains("Base", exception.Message, StringComparison.Ordinal);
        Assert.Contains("type", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ADiscriminatorWithoutAPropertyNameStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Base:
              type: object
              properties:
                type: {type: string}
              discriminator:
                mapping: {one: '#/components/schemas/Base_One'}
            Base_One:
              allOf:
                - {$ref: '#/components/schemas/Base'}
            """));

        Assert.Contains("Base", exception.Message, StringComparison.Ordinal);
        Assert.Contains("propertyName", exception.Message, StringComparison.Ordinal);
    }
}
