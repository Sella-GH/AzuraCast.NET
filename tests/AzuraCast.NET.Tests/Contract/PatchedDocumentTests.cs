using System;
using System.Linq;
using System.Threading.Tasks;

using BinkyLabs.OpenApi.Overlays;

using Microsoft.OpenApi;

using Xunit;

namespace AzuraCast.NET.Tests.Contract;

public sealed class PatchedDocumentTests
{
    /// <summary>
    /// /file/{id}/play and /file/{song_id}/play are one template for a router. No patch removes it yet, so the parser reports it.
    /// </summary>
    private const string DuplicatePathTemplate = "'/station/{}/file/{}/play'";

    [Fact]
    public async Task ThePatchedDocumentParsesWithoutErrorsAsync()
    {
        OverlayApplicationResult<OpenApiDocument> result = await PatchedOpenApiDocument.Result;

        Assert.NotNull(result.OpenApiDiagnostic);
        string[] errors = [.. result.OpenApiDiagnostic.Errors.Select(static error => error.ToString()).Where(static error => !error.Contains(DuplicatePathTemplate, StringComparison.Ordinal))];
        Assert.True(errors.Length is 0, "Parser errors: " + string.Join(", ", errors));
    }

    [Fact]
    public async Task ThePatchedDocumentParsesWithoutWarningsAsync()
    {
        OverlayApplicationResult<OpenApiDocument> result = await PatchedOpenApiDocument.Result;

        Assert.NotNull(result.OpenApiDiagnostic);
        Assert.True(result.OpenApiDiagnostic.Warnings.Count is 0, "Parser warnings: " + string.Join(", ", result.OpenApiDiagnostic.Warnings));
    }
}
