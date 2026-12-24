using System;
using System.Collections.Generic;
using System.Net.Mime;

using Microsoft.OpenApi;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// What counts as a JSON body or answer.
/// </summary>
public sealed class MediaTypeRuleTests
{
    private const string Schemas = """
        Thing:
          type: object
          properties:
            name: {type: string}
        """;

    [Theory]
    [InlineData(MediaTypeNames.Application.Json, true)]
    [InlineData("application/JSON; charset=utf-8", true)]
    [InlineData(MediaTypeNames.Application.ProblemJson, true)]
    [InlineData(MediaTypeNames.Text.Csv, false)]
    [InlineData(MediaTypeNames.Multipart.FormData, false)]
    public void AMediaTypeIsJsonWhenItsNameSaysSo(string mediaType, bool expected)
        => Assert.Equal(expected, MediaTypes.IsJson(mediaType));

    [Fact]
    public void TheSchemaOfTheFirstJsonMediaTypeWithASchemaIsTheJsonSchema()
    {
        OpenApiSchema first = new() { Description = "first" };
        OpenApiMediaType csv = new() { Schema = new OpenApiSchema() };
        OpenApiMediaType withoutSchema = new();
        OpenApiMediaType problem = new() { Schema = first };
        Dictionary<string, IOpenApiMediaType> content = new(StringComparer.Ordinal)
        {
            [MediaTypeNames.Text.Csv] = csv,
            [MediaTypeNames.Application.Json] = withoutSchema,
            [MediaTypeNames.Application.ProblemJson] = problem
        };

        Assert.Same(first, MediaTypes.JsonSchemaOf(content));
    }

    [Fact]
    public void ContentWithoutAJsonSchemaAndNoContentHaveNoJsonSchema()
    {
        OpenApiMediaType csv = new() { Schema = new OpenApiSchema() };
        Dictionary<string, IOpenApiMediaType> content = new(StringComparer.Ordinal) { [MediaTypeNames.Text.Csv] = csv };

        Assert.Null(MediaTypes.JsonSchemaOf(content: null));
        Assert.Null(MediaTypes.JsonSchemaOf(content));
    }

    [Fact]
    public void ABodyOfAnotherJsonMediaTypeGetsARequestType()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /things:
              post:
                operationId: postThing
                tags: ['Stations: General']
                requestBody:
                  content:
                    application/vnd.api+json:
                      schema: {$ref: '#/components/schemas/Thing'}
                responses:
                  '200': {description: ok}
            """);

        Assert.True(harness.HasType("AzuraCastThingCreateRequest"));
    }
}
