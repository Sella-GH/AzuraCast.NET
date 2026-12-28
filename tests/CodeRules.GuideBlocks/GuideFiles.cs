using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CodeRules.GuideBlocks;

/// <summary>
/// The Markdown files whose code blocks the tests compile, read from the output folder under their repository paths.
/// </summary>
/// <param name="paths">The repository paths of the files, with forward slashes.</param>
/// <param name="frameworkTabs">The tab ids of the target frameworks that the tests compile for, such as <c language="text">net11</c>.</param>
public sealed class GuideFiles(IReadOnlyList<string> paths, IReadOnlyCollection<string> frameworkTabs)
{
    /// <summary>
    /// The folder of the guides, whose files <c language="text">CodeRules.GuideBlocks.targets</c> copies into the output folder.
    /// </summary>
    public const string GuidesDirectory = "docs/300-guides";

    /// <summary>
    /// Gives the Markdown files of a folder of the output folder, without those of its subfolders.
    /// </summary>
    /// <param name="directory">The repository path of the folder, with forward slashes, such as <see cref="GuidesDirectory"/>.</param>
    /// <returns>The repository paths of the files, with forward slashes, in order.</returns>
    public static IReadOnlyList<string> PathsIn(string directory)
        => [.. Directory.EnumerateFiles(Path.Join(AppContext.BaseDirectory, directory), "*.md")
            .Select(file => $"{directory}/{Path.GetFileName(file)}")
            .Order(StringComparer.Ordinal)];

    /// <summary>
    /// A block of a framework tab compiles only in the test run of its framework, whose tab id is <c language="text">net</c> and the major version of the runtime.
    /// A block with a problem runs everywhere, so a tab of a framework that the tests do not target still fails.
    /// </summary>
    /// <param name="block">The block to ask about.</param>
    /// <returns><see langword="true"/> when this test run compiles the block.</returns>
    public static bool CompilesHere(MarkdownCodeBlock block)
    {
        ArgumentNullException.ThrowIfNull(block);

        return block.Problem is not null || block.Framework is null || string.Equals(block.Framework, string.Create(CultureInfo.InvariantCulture, $"net{Environment.Version.Major}"), StringComparison.Ordinal);
    }

    /// <summary>
    /// Reads the C# code blocks of every file.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the reading.</param>
    /// <returns>The blocks of every framework, in the order of the files and of their texts.</returns>
    public async Task<IReadOnlyList<MarkdownCodeBlock>> BlocksAsync(CancellationToken cancellationToken)
    {
        List<MarkdownCodeBlock> blocks = [];
        foreach (string path in paths)
        {
            string markdown = await File.ReadAllTextAsync(Path.Join(AppContext.BaseDirectory, path), cancellationToken);
            blocks.AddRange(MarkdownBlockExtractor.Extract(path, markdown, frameworkTabs));
        }

        return blocks;
    }
}
