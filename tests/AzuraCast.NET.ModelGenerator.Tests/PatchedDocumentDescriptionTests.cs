using System;
using System.Collections.Generic;
using System.Linq;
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
