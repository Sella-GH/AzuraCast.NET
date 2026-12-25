using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes the generated files into the library project and deletes the generated files that the run no longer produces.
/// </summary>
internal static class OutputWriter
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false);
    private static readonly FrozenSet<string> SkippedDirectories = FrozenSets.Ordinal(["obj", "bin"]);

    /// <summary>
    /// Writes the files and returns how many were written and how many were deleted.
    /// </summary>
    public static Task<WriteSummary> WriteAsync(string libraryDirectory, IReadOnlyList<GeneratedFile> files, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryDirectory);
        ArgumentNullException.ThrowIfNull(files);

        return WriteCoreAsync(libraryDirectory, files, cancellationToken);
    }

    private static async Task<WriteSummary> WriteCoreAsync(string libraryDirectory, IReadOnlyList<GeneratedFile> files, CancellationToken cancellationToken)
    {
        // The deletion comes first, because Windows and macOS write a file whose name changes only in its case into the old one, which would then be deleted.
        IReadOnlyList<string> stale = await FindStaleAsync(libraryDirectory, files, cancellationToken);
        foreach (string full in stale)
        {
            File.Delete(full);
        }

        DeleteEmptyDirectories(libraryDirectory);

        int written = 0;
        foreach (GeneratedFile file in files)
        {
            if (await WriteIfChangedAsync(FullPath(libraryDirectory, file), file.Content, cancellationToken))
                written++;
        }

        return new WriteSummary() { Written = written, Deleted = stale.Count };
    }

    /// <summary>
    /// Names the files below a directory that <see cref="WriteAsync"/> would change: the files that are missing, the files whose bytes differ from the content and the generated files that the run no longer produces.
    /// Each line starts with <c language="text">missing</c>, <c language="text">differs</c> or <c language="text">left over</c> and holds the path relative to the directory.
    /// Nothing is written.
    /// </summary>
    public static Task<IReadOnlyList<string>> CompareAsync(string libraryDirectory, IReadOnlyList<GeneratedFile> files, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryDirectory);
        ArgumentNullException.ThrowIfNull(files);

        return CompareCoreAsync(libraryDirectory, files, cancellationToken);
    }

    private static async Task<IReadOnlyList<string>> CompareCoreAsync(string libraryDirectory, IReadOnlyList<GeneratedFile> files, CancellationToken cancellationToken)
    {
        List<string> problems = [];
        foreach (GeneratedFile file in files)
        {
            string path = FullPath(libraryDirectory, file);
            if (!File.Exists(path))
            {
                problems.Add("missing: " + file.RelativePath);
            }
            else if (!(await File.ReadAllBytesAsync(path, cancellationToken)).AsSpan().SequenceEqual(Utf8.GetBytes(file.Content)))
            {
                problems.Add("differs: " + file.RelativePath);
            }
        }

        foreach (string full in await FindStaleAsync(libraryDirectory, files, cancellationToken))
        {
            problems.Add("left over: " + Path.GetRelativePath(libraryDirectory, full).Replace('\\', '/'));
        }

        return problems;
    }

    private static string FullPath(string directory, GeneratedFile file)
        => Path.GetFullPath(Path.Join(directory, file.RelativePath));

    /// <summary>
    /// The files that carry the generated marker and that the files no longer produce.
    /// </summary>
    private static async Task<IReadOnlyList<string>> FindStaleAsync(string libraryDirectory, IReadOnlyList<GeneratedFile> files, CancellationToken cancellationToken)
    {
        HashSet<string> expected = [with(StringComparer.Ordinal)];
        expected.UnionWith(files.Select(file => FullPath(libraryDirectory, file)));

        List<string> stale = [];
        IEnumerable<string> candidates = Directory.EnumerateFiles(libraryDirectory, "*.g.cs", SearchOption.AllDirectories)
            .Select(Path.GetFullPath)
            .Where(full => !expected.Contains(full) && !IsExcluded(libraryDirectory, full));
        foreach (string full in candidates)
        {
            string content = await File.ReadAllTextAsync(full, Utf8, cancellationToken);
            if (content.Contains(GeneratorRules.GeneratedMarker, StringComparison.Ordinal))
                stale.Add(full);
        }

        return stale;
    }

    /// <summary>
    /// Writes one file below a directory when its content differs.
    /// </summary>
    public static Task WriteSingleAsync(string directory, GeneratedFile file, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentNullException.ThrowIfNull(file);

        return WriteSingleCoreAsync(directory, file, cancellationToken);
    }

    private static async Task WriteSingleCoreAsync(string directory, GeneratedFile file, CancellationToken cancellationToken)
        => await WriteIfChangedAsync(FullPath(directory, file), file.Content, cancellationToken);

    /// <summary>
    /// Writes a file unless it already has the content and tells whether it wrote.
    /// </summary>
    private static async Task<bool> WriteIfChangedAsync(string path, string content, CancellationToken cancellationToken)
    {
        if (File.Exists(path) && (await File.ReadAllBytesAsync(path, cancellationToken)).AsSpan().SequenceEqual(Utf8.GetBytes(content)))
            return false;

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, content, Utf8, cancellationToken);
        return true;
    }

    private static bool IsExcluded(string libraryDirectory, string path)
    {
        string relative = Path.GetRelativePath(libraryDirectory, path).Replace('\\', '/');
        int separator = relative.IndexOf('/', StringComparison.Ordinal);
        return separator is >= 0 && SkippedDirectories.Contains(relative[..separator]);
    }

    private static void DeleteEmptyDirectories(string directory)
    {
        foreach (string child in Directory.EnumerateDirectories(directory))
        {
            string name = Path.GetFileName(child);
            if (SkippedDirectories.Contains(name))
                continue;

            DeleteEmptyDirectories(child);
            if (Directory.GetFileSystemEntries(child).Length is 0)
                Directory.Delete(child);
        }
    }
}
