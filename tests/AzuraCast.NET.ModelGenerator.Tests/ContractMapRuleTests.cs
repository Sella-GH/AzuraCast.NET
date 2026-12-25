using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The table that the contract tests read, and the pragma of the namespaces that are named after an area of the API.
/// </summary>
public sealed class ContractMapRuleTests
{
    private const string Paths = """
        /things:
          post:
            operationId: postThing
            tags: ['Public: Miscellaneous']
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
        /others:
          get:
            operationId: getOthers
            tags: ['Stations: General']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Other'}
        """;

    private const string Schemas = """
        Thing:
          type: object
          properties:
            name: {type: string}
        Other:
          type: object
          properties:
            size: {type: integer}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths);

    [Fact]
    public void TheTableSuppressesTheCouplingThatItsRecordsCause()
    {
        string table = Generated.Result.ContractMap.Content;

        Assert.Contains("using System.Diagnostics.CodeAnalysis;\r\n", table, StringComparison.Ordinal);
        Assert.Contains("""[SuppressMessage("Maintainability", "CA1506:Avoid excessive class coupling", Justification = """, table, StringComparison.Ordinal);
        Assert.Contains(" (2026-12-25).\")]\r\ninternal static class SchemaTypes", table, StringComparison.Ordinal);
    }

    [Fact]
    public void TheTableListsEveryRecordByItsSourceKeyInOrderWithTheTypeInfoOfTheContext()
    {
        string table = Generated.Result.ContractMap.Content;

        Assert.Equal("Contract/SchemaTypes.g.cs", Generated.Result.ContractMap.RelativePath);
        Assert.StartsWith(GeneratorRules.GeneratedMarker, table, StringComparison.Ordinal);
        Assert.Contains("namespace AzuraCast.NET.Tests.Contract;", table, StringComparison.Ordinal);
        Assert.Contains("""["schema:Other"] = AzuraCastJsonContext.Default.AzuraCastOther,""", table, StringComparison.Ordinal);
        Assert.Contains("""["schema:Thing"] = AzuraCastJsonContext.Default.AzuraCastThing""", table, StringComparison.Ordinal);
        Assert.True(table.IndexOf("request:Thing:Create", StringComparison.Ordinal) < table.IndexOf("schema:Other", StringComparison.Ordinal), "The keys are in ordinal order.");
    }

    [Fact]
    public void ARequestRecordIsListedWithTheTrackedTypeInfoAndTheLastEntryHasNoComma()
    {
        string table = Generated.Result.ContractMap.Content;

        Assert.Contains("""["request:Thing:Create"] = AzuraCastJsonContext.AzuraCastThingCreateRequest,""", table, StringComparison.Ordinal);
        Assert.Contains("[\"schema:Thing\"] = AzuraCastJsonContext.Default.AzuraCastThing\r\n", table, StringComparison.Ordinal);
    }

    [Fact]
    public void ANamespaceOfThePublicAreaIsWrappedInThePragmaThatAllowsTheReservedWord()
    {
        string source = Generated.Source("PublicOperations");

        Assert.Contains("#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).\r\nnamespace AzuraCast.Api.Public;\r\n#pragma warning restore CA1716\r\n", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ANamespaceOfAnotherAreaHasNoPragma()
        => Assert.DoesNotContain("#pragma", Generated.Source("AzuraCastOther"), StringComparison.Ordinal);
}
