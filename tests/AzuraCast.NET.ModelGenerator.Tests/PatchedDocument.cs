using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The committed OpenAPI snapshot with its patches, and what the generator makes of it, built once for all tests.
/// </summary>
internal static class PatchedDocument
{
    private static readonly Lazy<Task<(OpenApiDocument Document, GenerationResult Result)>> Run = new(GenerateAsync);

    public static async Task<(OpenApiDocument Document, GenerationResult Result)> LoadAsync()
        => await Run.Value;

    private static async Task<(OpenApiDocument Document, GenerationResult Result)> GenerateAsync()
    {
        string directory = Path.Join(AppContext.BaseDirectory, "OpenApi");
        OpenApiDocument document = await OpenApiDocumentLoader.LoadAsync(Path.Join(directory, "openapi.yml"), Path.Join(directory, "patches.yml"), CancellationToken.None);
        return (document, GeneratorPipeline.Generate(document));
    }
}
