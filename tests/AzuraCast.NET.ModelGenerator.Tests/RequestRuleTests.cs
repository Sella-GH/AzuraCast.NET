using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules of the request types, which no response type shares.
/// </summary>
public sealed class RequestRuleTests
{
    private const string Paths = """
        /things:
          post:
            operationId: postThing
            tags: ['Stations: General']
            requestBody:
              content:
                application/json:
                  schema: {$ref: '#/components/schemas/Thing'}
            responses:
              '200': {description: ok}
        /things/{id}:
          put:
            operationId: putThing
            tags: ['Stations: General']
            parameters:
              - {name: id, in: path, required: true, schema: {type: integer}}
            requestBody:
              content:
                application/json:
                  schema: {$ref: '#/components/schemas/Thing'}
            responses:
              '200': {description: ok}
        """;

    private const string Schemas = """
        HasAutoIncrementId:
          type: object
          properties:
            id: {type: integer}
        Thing:
          type: object
          required: [name]
          allOf:
            - {$ref: '#/components/schemas/HasAutoIncrementId'}
            - type: object
              properties:
                name: {type: string}
                size: {type: integer, readOnly: true}
                note: {type: string, nullable: true}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths);

    [Fact]
    public void ARequestTypeIsNamedAfterTheResourceAndTheVerbOfTheMethod()
    {
        Assert.True(Generated.HasType("AzuraCastThingCreateRequest"));
        Assert.True(Generated.HasType("AzuraCastThingUpdateRequest"));
    }

    [Fact]
    public void ARequestDropsTheFieldsTheServerOwns()
    {
        string source = Generated.Source("AzuraCastThingCreateRequest");

        Assert.DoesNotContain("Id", source.Replace("IsPropertySet", string.Empty, StringComparison.Ordinal).Replace("Identifier", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
        Assert.DoesNotContain("Size", source, StringComparison.Ordinal);
        Assert.Contains("Name", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AFieldThatIsOnlyWrittenIsInTheRequestsAndNotInTheAnswer()
    {
        const string AnsweredPaths = """
            /things:
              post:
                operationId: postThing
                tags: ['Stations: General']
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
        const string WrittenSchemas = """
            Thing:
              type: object
              properties:
                name: {type: string}
                weight: {type: integer, writeOnly: true}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(WrittenSchemas, AnsweredPaths);

        Assert.Contains("Weight", harness.Source("AzuraCastThingCreateRequest"), StringComparison.Ordinal);
        Assert.Contains("Name", harness.Source("AzuraCastThing"), StringComparison.Ordinal);
        Assert.DoesNotContain("Weight", harness.Source("AzuraCastThing"), StringComparison.Ordinal);
    }

    [Fact]
    public void ARequestMarksEveryPropertyThatIsSetAndReportsItByItsWireName()
    {
        string source = Generated.Source("AzuraCastThingCreateRequest");

        Assert.Contains("public sealed record class AzuraCastThingCreateRequest : IAzuraCastRequestBody", source, StringComparison.Ordinal);
        Assert.Contains("_setProperties.Mark(0);", source, StringComparison.Ordinal);
        Assert.Contains("\"name\" => _setProperties.IsMarked(0),", source, StringComparison.Ordinal);
        Assert.Contains("\"note\" => _setProperties.IsMarked(1),", source, StringComparison.Ordinal);
    }

    [Fact]
    public void TheContextExposesTheTrackedTypeInfoOfEveryRequest()
    {
        Assert.Contains("public static JsonTypeInfo<AzuraCastThingCreateRequest> AzuraCastThingCreateRequest\r\n        => GetTrackedTypeInfo<AzuraCastThingCreateRequest>();", Generated.Context, StringComparison.Ordinal);
        Assert.Contains("TypeInfoPropertyName = \"AzuraCastThingCreateRequestUntracked\"", Generated.Context, StringComparison.Ordinal);
    }

    [Fact]
    public void ARequestBodyThatIsNotJsonGetsNoType()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /upload:
              post:
                operationId: upload
                tags: ['Stations: General']
                requestBody:
                  content:
                    multipart/form-data:
                      schema: {type: object, properties: {file: {type: string, format: binary}}}
                responses:
                  '200': {description: ok}
            """);

        Assert.Contains("Request bodies not generated", harness.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void AResponseRequiresAPropertyOfTheResponseRequiredExtensionButARequestDoesNot()
    {
        GeneratorHarness harness = GeneratorHarness.Run
        (
            """
                Part:
                  type: object
                  properties:
                    x: {type: string}
                Whole:
                  type: object
                  x-responseRequired: [part]
                  properties:
                    part: {$ref: '#/components/schemas/Part'}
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
                  post:
                    operationId: postWhole
                    tags: ['Stations: General']
                    requestBody:
                      content:
                        application/json:
                          schema: {$ref: '#/components/schemas/Whole'}
                    responses:
                      '200': {description: ok}
                """
        );

        Assert.Contains("public required AzuraCastPart Part { get; init; }", harness.Source("AzuraCastWhole"), StringComparison.Ordinal);
        Assert.Contains("AzuraCastPartRequest? Part", harness.Source("AzuraCastWholeCreateRequest"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{type: array, items: {type: string}}")]
    [InlineData("{type: object}")]
    [InlineData("{type: object, properties: {id: {type: integer, readOnly: true}}}")]
    public void ARequestBodyThatCanSendNothingStopsTheGenerator(string schema)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run($"Body: {schema}", """
            /things:
              post:
                operationId: postThing
                tags: ['Stations: General']
                requestBody:
                  content:
                    application/json:
                      schema: {$ref: '#/components/schemas/Body'}
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("postThing", exception.Message, StringComparison.Ordinal);
        Assert.Contains("AzuraCastBodyCreateRequest", exception.Message, StringComparison.Ordinal);
    }
}
