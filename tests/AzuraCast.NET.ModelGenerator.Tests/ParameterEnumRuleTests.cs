using System;
using System.Linq;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The enum schema that a parameter refers to becomes an enum in the folder of the operations that take it.
/// </summary>
public sealed class ParameterEnumRuleTests
{
    private const string Schemas = """
        SortField:
          type: string
          enum: [name, size]
        Direction:
          type: string
          enum: [asc]
        SupportedLocales:
          type: string
          enum: [en_US.UTF-8]
        """;

    private const string Paths = """
        /files:
          get:
            operationId: listFiles
            tags: ['Stations: Media']
            parameters:
              - {name: sort, in: query, schema: {$ref: '#/components/schemas/SortField'}}
              - {name: sortOrder, in: query, schema: {$ref: '#/components/schemas/Direction'}}
              - {name: mode, in: query, schema: {type: string, enum: [fast]}}
              - {name: locale, in: query, schema: {$ref: '#/components/schemas/SupportedLocales'}}
            responses:
              '200': {description: ok}
        /queue:
          get:
            operationId: listQueue
            tags: ['Stations: Queue']
            parameters:
              - {name: sortOrder, in: query, schema: {$ref: '#/components/schemas/Direction'}}
            responses:
              '200': {description: ok}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths, enumTexts: GeneratorHarness.Texts("AzuraCastSortField", "AzuraCastSortField.name", "AzuraCastSortField.size", "AzuraCastDirection", "AzuraCastDirection.asc"));

    [Fact]
    public void TheEnumOfOneOperationIsInTheFolderOfTheOperation()
        => Assert.Equal("Stations/Media/AzuraCastSortField.g.cs", Generated.PathOf("AzuraCastSortField"));

    [Fact]
    public void AnEnumThatTwoFoldersUseIsInTheFolderAboveBoth()
        => Assert.Equal("Stations/AzuraCastDirection.g.cs", Generated.PathOf("AzuraCastDirection"));

    [Fact]
    public void TheEnumOfAParameterOfThePathIsInTheFolderOfItsOperations()
    {
        const string SharedParameter = """
            /files:
              parameters:
                - {name: sortOrder, in: query, schema: {$ref: '#/components/schemas/Direction'}}
              get:
                operationId: listFiles
                tags: ['Stations: Media']
                responses:
                  '200': {description: ok}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(Schemas, SharedParameter, enumTexts: GeneratorHarness.Texts("AzuraCastSortField", "AzuraCastSortField.name", "AzuraCastSortField.size", "AzuraCastDirection", "AzuraCastDirection.asc"));

        Assert.Equal("Stations/Media/AzuraCastDirection.g.cs", harness.PathOf("AzuraCastDirection"));
    }

    [Fact]
    public void AnOpenSetAndAnInlineEnumStayTexts()
    {
        Assert.False(Generated.HasType("AzuraCastSupportedLocales"));
        Assert.Equal(2, Generated.Result.Files.Count(static file => file.Content.Contains("public enum ", StringComparison.Ordinal)));
    }
}
