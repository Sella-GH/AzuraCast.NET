using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rule that gives an answer made of several schemas a record of its own.
/// </summary>
public sealed class CompositeRuleTests
{
    private const string Paths = """
        /combined:
          get:
            operationId: getCombined
            tags: ['Public: Miscellaneous']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema:
                      allOf:
                        - {$ref: '#/components/schemas/First'}
                        - {$ref: '#/components/schemas/Second'}
        /token:
          get:
            operationId: getToken
            tags: ['Public: Miscellaneous']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema:
                      allOf:
                        - {$ref: '#/components/schemas/UserLoginToken'}
                        - {$ref: '#/components/schemas/HasLinks'}
        """;

    private const string Schemas = """
        First:
          type: object
          properties:
            one: {type: string}
        Second:
          type: object
          properties:
            two: {type: string}
        UserLoginToken:
          type: object
          properties:
            token: {type: string}
        HasLinks:
          type: object
          properties:
            links: {type: object, additionalProperties: {type: string}}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths);

    [Fact]
    public void AnAnswerOfSeveralSchemasIsOneRecordNamedAfterTheFirstWithThePropertiesOfAll()
    {
        string source = Generated.Source("AzuraCastFirst");

        Assert.Contains("public string One", source, StringComparison.Ordinal);
        Assert.Contains("public string Two", source, StringComparison.Ordinal);
        Assert.Contains("The combination First and Second of the AzuraCast API.", source, StringComparison.Ordinal);
        Assert.Contains("First+Second -> AzuraCastFirst", Generated.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void AListOfCombinationsKeepsTheItemsThatCanBeNull()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /list:
              get:
                operationId: listCombined
                tags: ['Public: Miscellaneous']
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        schema:
                          type: array
                          items:
                            type: object
                            nullable: true
                            allOf:
                              - {$ref: '#/components/schemas/First'}
                              - {$ref: '#/components/schemas/Second'}
            """);

        Assert.Equal("IReadOnlyList<AzuraCastFirst?>", harness.Operation("listCombined").ResponseTypeName);
        Assert.Contains("typeof(IReadOnlyList<AzuraCastFirst>)", harness.Context, StringComparison.Ordinal);
    }

    [Fact]
    public void AListedCombinationGetsTheNameOfTheRule()
    {
        Assert.True(Generated.HasType("AzuraCastUserLoginTokenWithLinks"));
        Assert.False(Generated.HasType("AzuraCastUserLoginToken"));
        Assert.Contains("UserLoginToken+HasLinks -> AzuraCastUserLoginTokenWithLinks", Generated.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void TheDescriptionNamesTheCompositeAsTheAnswer()
    {
        Assert.Equal("AzuraCastFirst", Generated.Operation("getCombined").ResponseTypeName);
        Assert.Equal("AzuraCastUserLoginTokenWithLinks", Generated.Operation("getToken").ResponseTypeName);
    }
}
