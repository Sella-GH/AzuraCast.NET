using System;
using System.Threading;
using System.Threading.Tasks;

using BinkyLabs.OpenApi.Overlays;
using BinkyLabs.OpenApi.Overlays.Reader;

using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// The OpenAPI snapshot with the committed patches applied in strict mode, read once for all contract tests.
/// </summary>
internal static class PatchedOpenApiDocument
{
    public static Task<OverlayApplicationResult<OpenApiDocument>> Result { get; } = LoadAsync();

    public static async Task<OpenApiDocument> GetDocumentAsync()
    {
        OverlayApplicationResult<OpenApiDocument> result = await Result;
        return result.Document ?? throw new InvalidOperationException("The patched OpenAPI document did not load.");
    }

    private static async Task<OverlayApplicationResult<OpenApiDocument>> LoadAsync()
    {
        OverlayReaderSettings settings = new();
        settings.OpenApiSettings.AddYamlReader();
        settings.TryAddReader("yml", new OverlayYamlReader());

        (OverlayDocument? overlay, OverlayDiagnostic? overlayDiagnostic) = await OverlayDocument.LoadFromUrlAsync(OpenApiFiles.Patches, settings, CancellationToken.None);
        return (overlay is null)
            ? throw new InvalidOperationException("The patch file did not load: " + string.Join(", ", overlayDiagnostic?.Errors ?? []))
            : await overlay.ApplyToDocumentAndLoadAsync(OpenApiFiles.Snapshot, "yaml", settings, strict: true, CancellationToken.None);
    }
}
