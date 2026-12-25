using System;
using System.Threading;
using System.Threading.Tasks;

using BinkyLabs.OpenApi.Overlays;
using BinkyLabs.OpenApi.Overlays.Reader;

using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Reads the OpenAPI snapshot with the patch file applied, as the contract tests do.
/// </summary>
internal static class OpenApiDocumentLoader
{
    /// <summary>
    /// Loads the snapshot and applies the overlay in strict mode.
    /// </summary>
    public static async Task<OpenApiDocument> LoadAsync(string snapshotPath, string patchesPath, CancellationToken cancellationToken)
    {
        OverlayReaderSettings settings = new();
        settings.OpenApiSettings.AddYamlReader();
        settings.TryAddReader("yml", new OverlayYamlReader());

        (OverlayDocument? overlay, OverlayDiagnostic? diagnostic) = await OverlayDocument.LoadFromUrlAsync(patchesPath, settings, cancellationToken);
        if (overlay is null)
            throw new InvalidOperationException($"The patch file did not load: {string.Join(", ", diagnostic?.Errors ?? [])}.");

        OverlayApplicationResult<OpenApiDocument> result = await overlay.ApplyToDocumentAndLoadAsync(snapshotPath, "yaml", settings, strict: true, cancellationToken);
        if (result.Diagnostic is { } patchDiagnostic && (patchDiagnostic.Errors.Count is > 0 || patchDiagnostic.Warnings.Count is > 0))
        {
            // A target that matches no node is reported here. Without this check the action would be skipped and a model would stay wrong.
            throw new InvalidOperationException($"The patches did not apply cleanly: {string.Join(", ", [.. patchDiagnostic.Errors, .. patchDiagnostic.Warnings])}.");
        }

        return result.Document ?? throw new InvalidOperationException("The patched OpenAPI document did not load.");
    }

    /// <summary>
    /// Reads a document from YAML text without patches. It is meant for tests.
    /// </summary>
    public static OpenApiDocument Parse(string yaml)
    {
        ArgumentNullException.ThrowIfNull(yaml);

        OpenApiReaderSettings settings = new();
        settings.AddYamlReader();
        Microsoft.OpenApi.Reader.ReadResult result = OpenApiDocument.Parse(yaml, "yaml", settings);
        return result.Document ?? throw new InvalidOperationException($"The document did not load: {string.Join(", ", result.Diagnostic?.Errors ?? [])}.");
    }
}
