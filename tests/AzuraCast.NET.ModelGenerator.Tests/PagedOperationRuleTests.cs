using System;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// An operation that the document marks with <c language="text">x-pagedAnswer</c> becomes a description of the whole list and one of a page of it.
/// </summary>
public sealed class PagedOperationRuleTests
{
    private const string Schemas = """
        Thing:
          type: object
          required: [name]
          properties:
            name: {type: string}
        """;

    private const string List = "schema: {type: array, items: {$ref: '#/components/schemas/Thing'}}";
    private const string PerPage = "- {name: per_page, in: query, schema: {type: integer, format: int64}}";
    private const string Page = "- {name: page, in: query, schema: {type: integer, format: int64}}";

    private static string Paths(string mark, string perPage = PerPage, string page = Page, string answer = List)
        => $"""
            /things:
              get:
                operationId: listThings
                tags: ['Stations: Media']
                {mark}
                parameters:
                  - name: since
                    in: query
                    schema:
                      type: string
                  {perPage}
                  {page}
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        {answer}
            """;

    private static string NamesOf(OperationNode operation)
        => string.Join(' ', operation.Parameters.Select(static parameter => parameter.Name));

    [Fact]
    public void AMarkedOperationIsDescribedForTheWholeListAndForAPage()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, Paths("x-pagedAnswer: true"));

        OperationNode[] operations = [.. harness.Result.Operations];
        Assert.Equal(2, operations.Length);
        OperationNode whole = Assert.Single(operations, static operation => !operation.IsPage);
        OperationNode page = Assert.Single(operations, static operation => operation.IsPage);
        Assert.Equal("ListThings", whole.MemberName);
        Assert.Equal("since", NamesOf(whole));
        Assert.Equal("IReadOnlyList<AzuraCastThing>", whole.ResponseTypeName);
        Assert.Equal("ListThingsPage", page.MemberName);
        Assert.Equal("listThings", page.OperationId);
        Assert.Equal("since per_page page", NamesOf(page));
        Assert.Equal("AzuraCastPage<AzuraCastThing>", page.ResponseTypeName);
    }

    [Fact]
    public void ThePageIsRegisteredInTheContextUnderANameThatItsDescriptionUses()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, Paths("x-pagedAnswer: true"));

        Assert.Contains("""[JsonSerializable(typeof(AzuraCastPage<AzuraCastThing>), TypeInfoPropertyName = "AzuraCastPageAzuraCastThing")]""", harness.Context, StringComparison.Ordinal);
        string source = harness.Source("StationsMediaOperations");
        Assert.Contains("public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastPage<AzuraCastThing>> ListThingsPage { get; } = new", source, StringComparison.Ordinal);
        Assert.Contains("responseTypeInfo: AzuraCastJsonContext.Default.AzuraCastPageAzuraCastThing", source, StringComparison.Ordinal);
        Assert.Contains("/// The answer is one page of the list.", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AnOperationWithoutTheMarkKeepsOneDescriptionWithAllItsParameters()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, Paths(mark: string.Empty));

        OperationNode operation = Assert.Single(harness.Result.Operations);
        Assert.False(operation.IsPage);
        Assert.Equal("since per_page page", NamesOf(operation));
        Assert.DoesNotContain("AzuraCastPage<", harness.Context, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("x-pagedAnswer: false")]
    [InlineData("x-pagedAnswer: rows")]
    public void AnUnknownValueOfTheMarkStopsTheGenerator(string mark)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(Schemas, Paths(mark)));

        Assert.Contains("listThings", exception.Message, StringComparison.Ordinal);
        Assert.Contains("x-pagedAnswer", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", Page, "per_page.")]
    [InlineData(PerPage, "", "page.")]
    public void AMissingPagingParameterStopsTheGenerator(string perPage, string page, string missing)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(Schemas, Paths("x-pagedAnswer: true", perPage, page)));

        Assert.Contains("listThings", exception.Message, StringComparison.Ordinal);
        Assert.EndsWith(" " + missing, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AMarkOnAnAnswerThatIsNoListStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, Paths("x-pagedAnswer: true", answer: "schema: {$ref: '#/components/schemas/Thing'}")));

        Assert.Contains("listThings", exception.Message, StringComparison.Ordinal);
        Assert.Contains("x-pagedAnswer", exception.Message, StringComparison.Ordinal);
    }
}
