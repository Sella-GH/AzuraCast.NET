using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The writer of the generated files: it writes what changed and deletes the files it owns that no longer belong.
/// </summary>
public sealed class OutputWriterTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("azuracast-generator-").FullName;

    public void Dispose()
        => Directory.Delete(_directory, recursive: true);

    [Fact]
    public async Task AGeneratedFileThatNoLongerBelongsIsDeletedAndEmptyFoldersGoWithItAsync()
    {
        string stale = Path.Join(_directory, "Shared", "AzuraCastOld.g.cs");
        Directory.CreateDirectory(Path.GetDirectoryName(stale)!);
        await File.WriteAllTextAsync(stale, GeneratorRules.GeneratedMarker + "\n", TestContext.Current.CancellationToken);

        GeneratedFile added = new() { RelativePath = "AzuraCastNew.g.cs", Content = GeneratorRules.GeneratedMarker + "\n" };

        WriteSummary summary = await OutputWriter.WriteAsync(_directory, [added], TestContext.Current.CancellationToken);

        WriteSummary expected = new() { Written = 1, Deleted = 1 };
        Assert.Equal(expected, summary);
        Assert.False(File.Exists(stale));
        Assert.False(Directory.Exists(Path.Join(_directory, "Shared")));
    }

    [Fact]
    public async Task AFileWhoseNameChangesOnlyInItsCaseIsReplacedAsync()
    {
        await File.WriteAllTextAsync(Path.Join(_directory, "AzuraCastFooBar.g.cs"), GeneratorRules.GeneratedMarker + "\n", TestContext.Current.CancellationToken);
        GeneratedFile renamed = new() { RelativePath = "AzuraCastFoobar.g.cs", Content = GeneratorRules.GeneratedMarker + "\n// renamed\n" };

        await OutputWriter.WriteAsync(_directory, [renamed], TestContext.Current.CancellationToken);

        string file = Assert.Single(Directory.EnumerateFiles(_directory));
        Assert.Equal("AzuraCastFoobar.g.cs", Path.GetFileName(file));
    }

    [Fact]
    public async Task AFileWithoutTheMarkerIsLeftAloneAsync()
    {
        string handWritten = Path.Join(_directory, "Serialization", "Mine.g.cs");
        Directory.CreateDirectory(Path.GetDirectoryName(handWritten)!);
        await File.WriteAllTextAsync(handWritten, "// mine", TestContext.Current.CancellationToken);

        await OutputWriter.WriteAsync(_directory, [], TestContext.Current.CancellationToken);

        Assert.True(File.Exists(handWritten));
    }

    [Theory]
    [InlineData("obj")]
    [InlineData("bin")]
    public async Task TheFoldersOfTheBuildAreNeverTouchedAsync(string folder)
    {
        string skipped = Path.Join(_directory, folder, "Old.g.cs");
        Directory.CreateDirectory(Path.GetDirectoryName(skipped)!);
        await File.WriteAllTextAsync(skipped, GeneratorRules.GeneratedMarker, TestContext.Current.CancellationToken);

        await OutputWriter.WriteAsync(_directory, [], TestContext.Current.CancellationToken);

        Assert.True(File.Exists(skipped));
    }

    [Fact]
    public async Task ASingleFileIsWrittenOnlyWhenItsContentDiffersAsync()
    {
        GeneratedFile file = new() { RelativePath = "Contract/Table.g.cs", Content = "one\r\n" };
        string path = Path.Join(_directory, "Contract", "Table.g.cs");

        await OutputWriter.WriteSingleAsync(_directory, file, TestContext.Current.CancellationToken);
        DateTimeOffset first = new(File.GetLastWriteTimeUtc(path));
        await OutputWriter.WriteSingleAsync(_directory, file, TestContext.Current.CancellationToken);

        Assert.Equal("one\r\n", await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));
        Assert.Equal(first, new DateTimeOffset(File.GetLastWriteTimeUtc(path)));

        GeneratedFile changed = new() { RelativePath = "Contract/Table.g.cs", Content = "two\r\n" };
        await OutputWriter.WriteSingleAsync(_directory, changed, TestContext.Current.CancellationToken);

        Assert.Equal("two\r\n", await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ComparingNamesEveryFileThatIsMissingDiffersOrIsLeftOverAndWritesNothingAsync()
    {
        const string Content = GeneratorRules.GeneratedMarker + "\r\n";
        string same = Path.Join(_directory, "Shared", "AzuraCastSame.g.cs");
        string differs = Path.Join(_directory, "AzuraCastDiffers.g.cs");
        string leftOver = Path.Join(_directory, "Shared", "AzuraCastOld.g.cs");
        string handWritten = Path.Join(_directory, "Shared", "Mine.g.cs");
        Directory.CreateDirectory(Path.GetDirectoryName(same)!);
        await File.WriteAllTextAsync(same, Content, TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(differs, Content.Replace("\r\n", "\n", StringComparison.Ordinal), TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(leftOver, Content, TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(handWritten, "// mine", TestContext.Current.CancellationToken);
        GeneratedFile sameFile = new() { RelativePath = "Shared/AzuraCastSame.g.cs", Content = Content };
        GeneratedFile differsFile = new() { RelativePath = "AzuraCastDiffers.g.cs", Content = Content };
        GeneratedFile missingFile = new() { RelativePath = "AzuraCastMissing.g.cs", Content = Content };
        GeneratedFile[] files = [sameFile, differsFile, missingFile];

        IReadOnlyList<string> problems = await OutputWriter.CompareAsync(_directory, files, TestContext.Current.CancellationToken);

        Assert.Equal(["differs: AzuraCastDiffers.g.cs", "missing: AzuraCastMissing.g.cs", "left over: Shared/AzuraCastOld.g.cs"], problems);
        Assert.True(File.Exists(leftOver));
        Assert.False(File.Exists(Path.Join(_directory, "AzuraCastMissing.g.cs")));
    }

    [Fact]
    public async Task AFileWithAByteOrderMarkIsWrittenAgainAsync()
    {
        GeneratedFile file = new() { RelativePath = "AzuraCastSame.g.cs", Content = GeneratorRules.GeneratedMarker + "\n" };
        await File.WriteAllTextAsync(Path.Join(_directory, file.RelativePath), file.Content, Encoding.UTF8, TestContext.Current.CancellationToken);

        WriteSummary summary = await OutputWriter.WriteAsync(_directory, [file], TestContext.Current.CancellationToken);

        Assert.Equal(1, summary.Written);
        Assert.Empty(await OutputWriter.CompareAsync(_directory, [file], TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task AFileWhoseContentIsUnchangedIsNotWrittenAgainAsync()
    {
        GeneratedFile file = new() { RelativePath = "AzuraCastSame.g.cs", Content = GeneratorRules.GeneratedMarker + "\n" };
        await OutputWriter.WriteAsync(_directory, [file], TestContext.Current.CancellationToken);

        WriteSummary second = await OutputWriter.WriteAsync(_directory, [file], TestContext.Current.CancellationToken);

        WriteSummary expected = new() { Written = 0, Deleted = 0 };
        Assert.Equal(expected, second);
    }
}
