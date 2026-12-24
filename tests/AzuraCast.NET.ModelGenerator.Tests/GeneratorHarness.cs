using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// Runs the generator on an OpenAPI document that a test writes inline.
/// </summary>
internal sealed class GeneratorHarness
{
    private const string Header = """
        openapi: 3.0.0
        info: {title: test, version: '1'}
        """;

    private GeneratorHarness(GenerationResult result)
        => Result = result;

    public GenerationResult Result { get; }

    /// <summary>
    /// Generates the models of a document with the given paths (a YAML mapping body, may be empty) and component schemas.
    /// </summary>
    /// <param name="schemas">The component schemas, a YAML mapping body.</param>
    /// <param name="paths">The paths, a YAML mapping body.</param>
    /// <param name="topLevel">More top-level keys of the document, such as <c language="text">security</c>, written after the header.</param>
    /// <param name="redirectsToBinary">The operations typed as a binary answer because the server redirects, none by default, so that a small document does not need the operations of the real rules.</param>
    /// <param name="enumTexts">The summaries of the enums and their members, keyed as <see cref="EnumTexts.All"/> keys them, none by default, so that a document with an enum names the texts it needs (<see cref="Texts"/>).</param>
    public static GeneratorHarness Run(string schemas, string paths = "{}", string topLevel = "", IReadOnlyDictionary<string, string>? redirectsToBinary = null, IReadOnlyDictionary<string, string>? enumTexts = null)
    {
        ArgumentNullException.ThrowIfNull(schemas);
        ArgumentNullException.ThrowIfNull(paths);
        ArgumentNullException.ThrowIfNull(topLevel);

        string yaml = Header + "\n" + topLevel + "\npaths:" + Indent(paths) + "\ncomponents:\n  schemas:" + Indent(schemas) + "\n";
        Dictionary<string, string> none = [with(StringComparer.Ordinal)];
        return new GeneratorHarness(GeneratorPipeline.Generate(OpenApiDocumentLoader.Parse(yaml), redirectsToBinary ?? none, enumTexts ?? none));
    }

    /// <summary>
    /// Enum texts for the given keys, the type name for an enum and the type name and the wire value for a member (<c language="text">AzuraCastMode.fast</c>), each with the text <c language="text">Text of KEY.</c>.
    /// </summary>
    /// <param name="keys">The keys.</param>
    public static Dictionary<string, string> Texts(params IEnumerable<string> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);

        Dictionary<string, string> texts = [with(StringComparer.Ordinal)];
        foreach (string key in keys)
        {
            texts[key] = $"Text of {key}.";
        }

        return texts;
    }

    /// <summary>
    /// The path of the file of a type, relative to the library.
    /// </summary>
    public string PathOf(string typeName)
        => Result.Files.SingleOrDefault(file => IsFileOf(file, typeName))?.RelativePath
            ?? throw new InvalidOperationException($"No file for {typeName}. The files are: {string.Join(", ", Result.Files.Select(static file => file.RelativePath))}");

    /// <summary>
    /// The source of the file of a type.
    /// </summary>
    public string Source(string typeName)
        => Result.Files.Single(file => string.Equals(file.RelativePath, PathOf(typeName), StringComparison.Ordinal)).Content;

    public bool HasType(string typeName)
        => Result.Files.Any(file => IsFileOf(file, typeName));

    /// <summary>
    /// The request description of an operation.
    /// </summary>
    public OperationNode Operation(string operationId)
        => Result.Operations.Single(operation => string.Equals(operation.OperationId, operationId, StringComparison.Ordinal));

    public string Context
        => Result.Files.Single(static file => file.RelativePath.EndsWith("AzuraCastJsonContext.g.cs", StringComparison.Ordinal)).Content;

    private static bool IsFileOf(GeneratedFile file, string typeName)
        => file.RelativePath.EndsWith("/" + typeName + ".g.cs", StringComparison.Ordinal) || string.Equals(file.RelativePath, typeName + ".g.cs", StringComparison.Ordinal);

    private static string Indent(string block)
        => (string.Equals(block.Trim(), "{}", StringComparison.Ordinal))
            ? " {}"
            : "\n" + string.Join('\n', block.Trim('\n').Split('\n').Select(static line => "    " + line));
}
