using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// Reads and writes the fixture files: one pretty-printed JSON file per recorded call.
/// </summary>
public static class FixtureStore
{
    private static readonly RecordedFixtureContext Context = CreateContext();

    private static RecordedFixtureContext CreateContext()
    {
        JsonSerializerOptions options = new()
        {
            // The anonymised placeholders such as <api key> stay readable in the file.
#pragma warning disable RS0030 // No browser reads the fixtures, so the characters that stay unescaped can harm no HTML page (2026-12-25).
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
#pragma warning restore RS0030
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
            WriteIndented = true
        };

        return new RecordedFixtureContext(options);
    }

    /// <summary>
    /// Reads one fixture file.
    /// </summary>
    /// <param name="file">The path of the file.</param>
    /// <returns>The fixture.</returns>
    /// <exception cref="InvalidDataException">The file holds no fixture.</exception>
    public static RecordedFixture Read(string file)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);

        using FileStream stream = File.OpenRead(file);
        return JsonSerializer.Deserialize(stream, Context.RecordedFixture)
            ?? throw new InvalidDataException($"The fixture file '{Path.GetFileName(file)}' holds no fixture.");
    }

    /// <summary>
    /// Reads every fixture file below a folder, in the order of their paths.
    /// </summary>
    /// <param name="directory">The folder to search, including its subfolders.</param>
    /// <returns>The fixtures.</returns>
    public static IReadOnlyList<RecordedFixture> ReadAll(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);

        List<RecordedFixture> fixtures = [];
        foreach (string file in GetFiles(directory))
        {
            fixtures.Add(Read(file));
        }

        return fixtures;
    }

    /// <summary>
    /// Gets the paths of every fixture file below a folder, in order.
    /// </summary>
    /// <param name="directory">The folder to search, including its subfolders.</param>
    /// <returns>The paths of the files.</returns>
    public static IReadOnlyList<string> GetFiles(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);

        List<string> files = [.. Directory.EnumerateFiles(directory, "*.json", SearchOption.AllDirectories)];
        files.Sort(StringComparer.Ordinal);
        return files;
    }

    /// <summary>
    /// Writes a fixture as UTF-8 without a byte order mark and with CRLF line endings, as the repository's file rules want.
    /// </summary>
    /// <param name="file">The path of the file. A missing folder is created.</param>
    /// <param name="fixture">The fixture to write.</param>
    /// <param name="cancellationToken">A token to cancel the write.</param>
    /// <returns>A task that completes when the file is written.</returns>
    public static Task WriteAsync(string file, RecordedFixture fixture, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(file);
        ArgumentNullException.ThrowIfNull(fixture);

        return WriteCoreAsync(file, fixture, cancellationToken);
    }

    private static async Task WriteCoreAsync(string file, RecordedFixture fixture, CancellationToken cancellationToken)
    {
        string json = JsonSerializer.Serialize(fixture, Context.RecordedFixture).ReplaceLineEndings("\r\n") + "\r\n";
        string? folder = Path.GetDirectoryName(Path.GetFullPath(file));
        if (folder is not null)
            Directory.CreateDirectory(folder);

        await File.WriteAllTextAsync(file, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), cancellationToken);
    }
}
