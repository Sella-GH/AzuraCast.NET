using System;
using System.IO;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// How the generator finds the root of the repository.
/// </summary>
public sealed class ProgramTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("azuracast-root-").FullName;

    public void Dispose()
        => Directory.Delete(_directory, recursive: true);

    [Fact]
    public void TheRootOptionNamesTheRootAsAFullPath()
        => Assert.Equal(Path.GetFullPath(_directory), Program.RootFrom(["--root", _directory], string.Empty));

    [Fact]
    public void TheRootOptionWithoutAFolderIsRefused()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => Program.RootFrom(["--root"], _directory));

        Assert.Contains("--root needs a directory", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void WithoutTheOptionTheNearestFolderAboveThatHoldsTheSnapshotIsTheRoot()
    {
        Directory.CreateDirectory(Path.Join(_directory, "openapi"));
        File.WriteAllText(Path.Join(_directory, "openapi", "openapi.yml"), "openapi: 3.0.0");
        string nested = Directory.CreateDirectory(Path.Join(_directory, "tools", "x")).FullName;

        Assert.Equal(_directory, Program.RootFrom([], nested));
    }

    [Fact]
    public void WithoutTheOptionAndWithoutASnapshotAboveTheSearchStops()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => Program.RootFrom([], _directory));

        Assert.Contains("openapi/openapi.yml not found", exception.Message, StringComparison.Ordinal);
    }
}
