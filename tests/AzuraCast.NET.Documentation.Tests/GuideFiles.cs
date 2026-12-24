using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Documentation.Tests;

internal static class GuideFiles
{
    public const string Readme = "src/AzuraCast.NET/README.md";
    private const string GuidesDirectory = "docs/300-guides";

    /// <summary>
    /// The Markdown files whose code blocks the tests compile: every guide and the package readme.
    /// </summary>
    /// <returns>The paths with forward slashes, in order.</returns>
    public static IReadOnlyList<string> Paths()
        => [.. Directory.EnumerateFiles(Path.Join(AppContext.BaseDirectory, GuidesDirectory), "*.md")
            .Select(static file => $"{GuidesDirectory}/{Path.GetFileName(file)}")
            .Append(Readme)
            .Order(StringComparer.Ordinal)];

    public static async Task<IReadOnlyList<MarkdownCodeBlock>> BlocksAsync(CancellationToken cancellationToken)
    {
        List<MarkdownCodeBlock> blocks = [];
        foreach (string path in Paths())
        {
            string markdown = await File.ReadAllTextAsync(Path.Join(AppContext.BaseDirectory, path), cancellationToken);
            blocks.AddRange(MarkdownBlockExtractor.Extract(path, markdown));
        }

        return blocks;
    }

    /// <summary>
    /// A block of a framework tab compiles only in the test run of its framework, whose tab id is <c language="text">net</c> and the major version of the runtime.
    /// A block with a problem runs everywhere, so a tab of a framework that the tests do not target still fails.
    /// </summary>
    public static bool CompilesHere(MarkdownCodeBlock block)
        => block.Problem is not null || block.Framework is null || string.Equals(block.Framework, string.Create(CultureInfo.InvariantCulture, $"net{Environment.Version.Major}"), StringComparison.Ordinal);

    public static async Task<IEnumerable<TheoryDataRow<string, int>>> BlockRowsAsync()
    {
        IReadOnlyList<MarkdownCodeBlock> blocks = await BlocksAsync(TestContext.Current.CancellationToken);
        return [.. blocks.Where(CompilesHere).Select(static block => new TheoryDataRow<string, int>(block.Path, block.Line) { TestDisplayName = block.Name })];
    }
}
