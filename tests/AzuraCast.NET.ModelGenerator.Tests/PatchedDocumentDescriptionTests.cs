using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

using Microsoft.OpenApi;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The request descriptions of the committed OpenAPI snapshot with its patches: every operation has exactly one for its whole answer, a paged one has a second for a page, and no defect of the document is left.
/// </summary>
public sealed class PatchedDocumentDescriptionTests
{
    [Fact]
    public async Task EveryOperationOfThePatchedDocumentIsDescribedExactlyOnceAsync()
    {
        (OpenApiDocument document, GenerationResult result) = await PatchedDocument.LoadAsync();

        string[] expected = [.. OperationIdsOf(document).Order(StringComparer.Ordinal)];
        string[] described = [.. result.Operations.Where(static operation => !operation.IsPage).Select(static operation => operation.OperationId).Order(StringComparer.Ordinal)];
        string[] expectedPages = [.. OperationsOf(document).Where(static operation => operation.Extensions?.ContainsKey("x-pagedAnswer") is true).Select(static operation => operation.OperationId!).Order(StringComparer.Ordinal)];
        string[] describedPages = [.. result.Operations.Where(static operation => operation.IsPage).Select(static operation => operation.OperationId).Order(StringComparer.Ordinal)];

        Assert.Equal(270, expected.Length);
        Assert.Equal(expected, described);
        Assert.Equal(described.Length, described.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(34, expectedPages.Length);
        Assert.Equal(expectedPages, describedPages);
    }

    [Fact]
    public async Task EveryDescriptionKeepsTheMethodAndThePathTemplateOfItsOperationAsync()
    {
        (OpenApiDocument document, GenerationResult result) = await PatchedDocument.LoadAsync();

        HashSet<string> expected = [with(StringComparer.Ordinal)];
        foreach ((string template, IOpenApiPathItem item) in document.Paths)
        {
            foreach ((HttpMethod method, OpenApiOperation operation) in item.Operations ?? [])
            {
                expected.Add($"{operation.OperationId} {method.Method.ToUpperInvariant()} {template}");
            }
        }

        string[] described = [.. result.Operations.Select(static operation => $"{operation.OperationId} {operation.Method} {operation.PathTemplate}")];
        Assert.Equal([.. expected.Order(StringComparer.Ordinal)], [.. described.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)]);
    }

    [Fact]
    public async Task NoOperationIsLeftThatADescriptionCannotTypeCorrectlyAsync()
    {
        (_, GenerationResult result) = await PatchedDocument.LoadAsync();

        Assert.True(result.Defects.Count is 0, "Operations that a description cannot type correctly:" + Environment.NewLine + string.Join(Environment.NewLine, result.Defects));
    }

    [Fact]
    public async Task EveryWriteListedWithoutABodyIsAnOperationOfTheDocumentAsync()
    {
        (OpenApiDocument document, _) = await PatchedDocument.LoadAsync();

        Assert.Empty(GeneratorRules.WritesWithoutBody.Keys.Except(OperationIdsOf(document), StringComparer.Ordinal));
    }

    private static IEnumerable<string> OperationIdsOf(OpenApiDocument document)
        => OperationsOf(document).Select(static operation => operation.OperationId ?? string.Empty);

    private static IEnumerable<OpenApiOperation> OperationsOf(OpenApiDocument document)
        => document.Paths.Values.SelectMany(static item => item.Operations?.Values.AsEnumerable() ?? []);
}
