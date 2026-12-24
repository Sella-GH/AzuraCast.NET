using System;
using System.IO;
using System.Threading.Tasks;

using Microsoft.OpenApi;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The loader of the snapshot with its patches: a patch that does not apply cleanly stops the generator.
/// </summary>
public sealed class OpenApiDocumentLoaderTests : IDisposable
{
    private const string Snapshot = """
        openapi: 3.0.0
        info: {title: test, version: '1'}
        paths: {}
        components:
          schemas:
            Thing:
              type: object
              properties:
                name: {type: string}
        """;

    private readonly string _directory = Directory.CreateTempSubdirectory("azuracast-loader-").FullName;

    public void Dispose()
        => Directory.Delete(_directory, recursive: true);

    [Fact]
    public async Task APatchThatMatchesANodeIsAppliedAsync()
    {
        OpenApiDocument document = await LoadAsync("""
            overlay: 1.0.0
            info: {title: patches, version: 1.0.0}
            extends: openapi.yml
            actions:
              - target: $.components.schemas.Thing.properties.name
                description: The test sets a description.
                update:
                  description: Patched
            """);

        Assert.Equal("Patched", document.Components?.Schemas?["Thing"].Properties?["name"].Description);
    }

    [Fact]
    public async Task APatchThatMatchesNoNodeStopsTheLoadAsync()
    {
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => await LoadAsync("""
            overlay: 1.0.0
            info: {title: patches, version: 1.0.0}
            extends: openapi.yml
            actions:
              - target: $.components.schemas.Missing.properties.name
                description: The test targets a schema that does not exist.
                update:
                  description: Patched
            """));

        Assert.Contains("did not apply cleanly", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task APatchFileThatIsNoOverlayStopsTheLoadAsync()
    {
        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => await LoadAsync("not: an overlay"));

        Assert.Contains("did not load", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ADocumentThatDoesNotParseStopsTheParse()
        => Assert.Throws<InvalidOperationException>(static () => OpenApiDocumentLoader.Parse("not: an openapi document"));

    private async Task<OpenApiDocument> LoadAsync(string patches)
    {
        string snapshot = Path.Join(_directory, "openapi.yml");
        string patchFile = Path.Join(_directory, "patches.yml");
        await File.WriteAllTextAsync(snapshot, Snapshot, TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(patchFile, patches, TestContext.Current.CancellationToken);
        return await OpenApiDocumentLoader.LoadAsync(snapshot, patchFile, TestContext.Current.CancellationToken);
    }
}
