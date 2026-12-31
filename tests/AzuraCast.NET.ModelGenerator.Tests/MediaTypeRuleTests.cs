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
    [Theory]
    [InlineData("application/JSON; charset=utf-8", true)]
    [InlineData(MediaTypeNames.Application.ProblemJson, true)]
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
}
