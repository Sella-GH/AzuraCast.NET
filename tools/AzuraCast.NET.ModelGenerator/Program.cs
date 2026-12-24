using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Reads openapi/openapi.yml, applies openapi/patches.yml and writes the models into src/AzuraCast.NET/.
/// Run from the repository root: <c language="text">dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release</c>, where <c language="text">--root &lt;directory&gt;</c> names another repository root.
/// </summary>
internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        try
        {
            string root = RootFrom(args, Directory.GetCurrentDirectory());
            OpenApiDocument document = await OpenApiDocumentLoader.LoadAsync(Path.Join(root, "openapi", "openapi.yml"), Path.Join(root, "openapi", "patches.yml"), CancellationToken.None);
            GenerationResult result = GeneratorPipeline.Generate(document);
            WriteSummary summary = await OutputWriter.WriteAsync(Path.Join(root, "src", "AzuraCast.NET"), result.Files, CancellationToken.None);
            await OutputWriter.WriteSingleAsync(Path.Join(root, "tests", "AzuraCast.NET.Tests"), result.ContractMap, CancellationToken.None);
            await Console.Out.WriteAsync(result.Report.Render().AsMemory(), CancellationToken.None);
            await Console.Out.WriteLineAsync(string.Create(CultureInfo.InvariantCulture, $"{result.Files.Count} files generated, {summary.Written} written, {summary.Deleted} deleted.").AsMemory(), CancellationToken.None);
            return 0;
        }
        catch (Exception exception) when (exception is InvalidOperationException or IOException or ArgumentException)
        {
            await Console.Error.WriteLineAsync(("Failed: " + exception.Message).AsMemory(), CancellationToken.None);
            return 1;
        }
    }

    /// <summary>
    /// The repository root: the folder after <c language="text">--root</c>, otherwise the nearest folder above the start folder that holds <c language="text">openapi/openapi.yml</c>.
    /// </summary>
    /// <param name="args">The arguments of the command line.</param>
    /// <param name="startDirectory">The folder the search starts in.</param>
    internal static string RootFrom(string[] args, string startDirectory)
    {
        int option = Array.IndexOf(args, "--root");
        if (option is >= 0)
        {
            return (option + 1 < args.Length)
                ? Path.GetFullPath(args[option + 1])
                : throw new ArgumentException("--root needs a directory.", nameof(args));
        }

        DirectoryInfo? directory = new(startDirectory);
        while (directory is not null && !File.Exists(Path.Join(directory.FullName, "openapi", "openapi.yml")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("openapi/openapi.yml not found. Run from the repository root or pass --root.");
    }
}
