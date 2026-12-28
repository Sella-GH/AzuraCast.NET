using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Where the committed fixtures are in the output folder of the tests, and how to read them.
/// </summary>
internal static class FixtureFiles
{
    public static string Directory { get; } = Path.Join(AppContext.BaseDirectory, "Fixtures");

    /// <summary>
    /// Reads a committed fixture by its name.
    /// </summary>
    /// <param name="name">The file name without the extension, such as <c language="text">station-1-playlists</c>.</param>
    /// <returns>The fixture.</returns>
    public static RecordedFixture Read(string name)
        => FixtureStore.Read(Path.Join(Directory, name + ".json"));

    /// <summary>
    /// Lists the file names of the committed fixtures in the fixture folder itself, in order.
    /// </summary>
    /// <returns>The file names with the extension.</returns>
    public static IReadOnlyList<string> FileNames()
        => [.. System.IO.Directory.EnumerateFiles(Directory, "*.json").Select(Path.GetFileName).OfType<string>().Order(StringComparer.Ordinal)];
}
