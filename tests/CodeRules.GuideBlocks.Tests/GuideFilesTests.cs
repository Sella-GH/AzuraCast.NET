using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Xunit;

namespace CodeRules.GuideBlocks.Tests;

public sealed class GuideFilesTests : IDisposable
{
    private readonly string _directory = $"guides-{Guid.NewGuid():N}";

    private string Folder
        => Path.Join(AppContext.BaseDirectory, _directory);

    public void Dispose()
    {
        if (Directory.Exists(Folder))
            Directory.Delete(Folder, recursive: true);
    }

    private async Task WriteAsync(string name, string markdown)
    {
        _ = Directory.CreateDirectory(Folder);
        await File.WriteAllTextAsync(Path.Join(Folder, name), markdown, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task PathsInGivesTheMarkdownFilesOfTheFolderInOrderAsync()
    {
        await WriteAsync("B.md", "Text.\n");
        await WriteAsync("a.md", "Text.\n");
        await WriteAsync("notes.txt", "Text.\n");

        IReadOnlyList<string> paths = GuideFiles.PathsIn(_directory);

        // Ordinal order puts the capital first, on every file system and in every language.
        Assert.Equal([$"{_directory}/B.md", $"{_directory}/a.md"], paths, StringComparer.Ordinal);
    }

    [Fact]
    public async Task BlocksAsyncReadsTheBlocksOfEveryFileAsync()
    {
        await WriteAsync("a.md", "```csharp\nint a = 1;\n```\n");
        await WriteAsync("b.md", "Text.\n```csharp\nint b = 2;\n```\n");
        GuideFiles files = new([$"{_directory}/a.md", $"{_directory}/b.md"], ["net11"]);

        IReadOnlyList<MarkdownCodeBlock> blocks = await files.BlocksAsync(TestContext.Current.CancellationToken);

        Assert.Equal([$"{_directory}/a.md:2", $"{_directory}/b.md:3"], blocks.Select(static block => block.Name), StringComparer.Ordinal);
    }

    [Fact]
    public void ABlockOfAFrameworkTabCompilesOnlyOnItsFramework()
    {
        int major = Environment.Version.Major;
        string running = string.Create(CultureInfo.InvariantCulture, $"net{major}");
        string other = (major is 10) ? "net11" : "net10";

        MarkdownCodeBlock everywhere = new() { Path = "docs/x.md", Line = 1, Text = string.Empty };
        MarkdownCodeBlock onRunning = everywhere with { Framework = running };
        MarkdownCodeBlock onOther = everywhere with { Framework = other };
        MarkdownCodeBlock onUnknown = everywhere with { Framework = "net9", Problem = "docs/x.md(1,1): error DOC0001: The tab 'net9'" };

        Assert.True(GuideFiles.CompilesHere(everywhere));
        Assert.True(GuideFiles.CompilesHere(onRunning));
        Assert.False(GuideFiles.CompilesHere(onOther));
        Assert.True(GuideFiles.CompilesHere(onUnknown));
    }
}
