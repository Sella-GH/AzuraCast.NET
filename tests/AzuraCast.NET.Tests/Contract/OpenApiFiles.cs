using System;
using System.IO;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Where the committed OpenAPI snapshot, its patches and the list of uncovered operations are in the output folder of the tests.
/// </summary>
internal static class OpenApiFiles
{
    public static string Directory { get; } = Path.Join(AppContext.BaseDirectory, "OpenApi");
    public static string Snapshot { get; } = Path.Join(Directory, "openapi.yml");
    public static string Patches { get; } = Path.Join(Directory, "patches.yml");
    public static string UncoveredOperations { get; } = Path.Join(Directory, "uncovered-operations.txt");
}
