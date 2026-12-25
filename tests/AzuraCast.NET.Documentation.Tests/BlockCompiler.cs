using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Xunit;

namespace AzuraCast.NET.Documentation.Tests;

internal static class BlockCompiler
{
    private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

    /// <summary>
    /// The warning that a block may raise: CS9113 for a skeleton class that takes a primary-constructor parameter and never reads it.
    /// </summary>
    private static readonly FrozenSet<string> AllowedWarnings = FrozenSet.ToFrozenSet<string>(["CS9113"], StringComparer.Ordinal);
    private static readonly Lazy<IReadOnlyList<MetadataReference>> References = new(LoadReferences);
    private static readonly Lazy<IReadOnlyList<ISourceGenerator>> Generators = new(LoadGenerators);

    /// <summary>
    /// Compiles a code block with the implicit usings, the placeholders and the assemblies of the test run, and runs the JSON source generator over it.
    /// </summary>
    /// <returns>One line per error or warning, in the form of a compiler message that names the Markdown file and line, and none for a block that compiles.</returns>
    public static IReadOnlyList<string> Compile(MarkdownCodeBlock block)
    {
        if (block.Problem is not null)
            return [block.Problem];

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        string blockSource = string.Create(CultureInfo.InvariantCulture, $"#line {block.Line} \"{block.Path}\"\n{block.Text}");
        SyntaxTree usings = Parse(GeneratedTrees.ImplicitUsingsSource, GeneratedTrees.ImplicitUsingsPath, in cancellationToken);
        SyntaxTree placeholders = Parse(GeneratedTrees.PlaceholdersSource, GeneratedTrees.PlaceholdersPath, in cancellationToken);
        SyntaxTree code = Parse(blockSource, block.Path, in cancellationToken);

        CSharpCompilation compilation = CreateCompilation(usings, placeholders, code, in cancellationToken);
        ImmutableArray<Diagnostic> diagnostics = Diagnose(compilation, in cancellationToken);
        bool blockHasError = diagnostics.Any(diagnostic => diagnostic.Severity is DiagnosticSeverity.Error && diagnostic.Location.SourceTree == code);

        return [.. diagnostics
            .Where(diagnostic => IsReported(diagnostic, usings, placeholders, code, blockHasError))
            .Select(Format)];
    }

    private static SyntaxTree Parse(string source, string path, in CancellationToken cancellationToken)
        => CSharpSyntaxTree.ParseText(source, ParseOptions, path, cancellationToken: cancellationToken);

    /// <summary>
    /// A block with top-level statements is compiled as a program and every other one as a library.
    /// </summary>
    private static CSharpCompilation CreateCompilation(SyntaxTree usings, SyntaxTree placeholders, SyntaxTree code, in CancellationToken cancellationToken)
    {
        bool isProgram = code.GetCompilationUnitRoot(cancellationToken).Members.OfType<GlobalStatementSyntax>().Any();
        OutputKind kind = (isProgram) ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary;

        CSharpCompilationOptions options = new(kind, nullableContextOptions: NullableContextOptions.Enable);
        return CSharpCompilation.Create("GuideBlock", [usings, placeholders, code], References.Value, options);
    }

    /// <summary>
    /// Runs the source generators and gives what the compiler then reports, together with what the generators report.
    /// </summary>
    private static ImmutableArray<Diagnostic> Diagnose(CSharpCompilation compilation, in CancellationToken cancellationToken)
    {
        _ = CSharpGeneratorDriver.Create(Generators.Value, parseOptions: ParseOptions)
            .RunGeneratorsAndUpdateCompilation(compilation, out Compilation updated, out ImmutableArray<Diagnostic> generatorDiagnostics, cancellationToken);

        return [.. updated.GetDiagnostics(cancellationToken).Concat(generatorDiagnostics)];
    }

    /// <summary>
    /// An error of the block makes the generated JSON code fail as well, so the generated trees count only for a block without an error of its own.
    /// </summary>
    private static bool IsReported(Diagnostic diagnostic, SyntaxTree usings, SyntaxTree placeholders, SyntaxTree code, bool blockHasError)
    {
        SyntaxTree? tree = diagnostic.Location.SourceTree;
        bool isFromGenerator = tree is not null && tree != usings && tree != placeholders && tree != code;
        bool isOurs = tree == usings || tree == placeholders;
        bool isReportedWarning = diagnostic.Severity is DiagnosticSeverity.Warning && !isOurs && !isFromGenerator && !AllowedWarnings.Contains(diagnostic.Id);
        bool isReportedError = diagnostic.Severity is DiagnosticSeverity.Error && !(isFromGenerator && blockHasError);
        return isReportedError || isReportedWarning;
    }

    private static string Format(Diagnostic diagnostic)
    {
        FileLinePositionSpan span = diagnostic.Location.GetMappedLineSpan();
        string severity = (diagnostic.Severity is DiagnosticSeverity.Error) ? "error" : "warning";

        return string.Create(CultureInfo.InvariantCulture, $"{span.Path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}): {severity} {diagnostic.Id}: {diagnostic.GetMessage(CultureInfo.InvariantCulture)}");
    }

    private static IReadOnlyList<ISourceGenerator> LoadGenerators()
    {
        Assembly assembly = Assembly.LoadFrom(Path.Join(AppContext.BaseDirectory, "Generators", "System.Text.Json.SourceGeneration.dll"));
        return [.. assembly.GetTypes()
            .Where(static type => typeof(IIncrementalGenerator).IsAssignableFrom(type) && type.IsClass && !type.IsAbstract)
            .Select(Activator.CreateInstance)
            .OfType<IIncrementalGenerator>()
            .Select(static generator => generator.AsSourceGenerator())];
    }

    /// <summary>
    /// The assemblies of the running test, so each target framework compiles the blocks against its own build of the library and its own shared frameworks.
    /// </summary>
    private static IReadOnlyList<MetadataReference> LoadReferences()
    {
        string trusted = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string ?? string.Empty;
        return [.. trusted.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries).Select(static path => MetadataReference.CreateFromFile(path))];
    }
}
