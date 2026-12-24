using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace AzuraCast.NET.Analyzers;

/// <summary>
/// AZN0005: reports a public or internal method that returns a tuple, directly, as a nullable tuple or as the result of a <c language="csharp">Task&lt;T&gt;</c> or <c language="csharp">ValueTask&lt;T&gt;</c>.
/// A named type says what the values mean and can grow.
/// </summary>
/// <remarks>
/// Skipped: test projects (<c language="xml">IsTestProject</c>) and methods that an override or an interface dictates.
/// </remarks>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class TupleResultAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new
    (
        DiagnosticIds.TupleResult,
        "Tuple result",
        "'{0}' returns a tuple, return a named type instead",
        DiagnosticIds.Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "A named type says what the returned values mean and can grow without changing the signature.",
        helpLinkUri: DiagnosticIds.TypesAndNamesHelpLink
    );

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => [Rule];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    private static void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        if (TestProjectDetector.IsTestProject(context.Options))
            return;

        context.RegisterSymbolAction(AnalyzeMethod, SymbolKind.Method);
    }

    private static void AnalyzeMethod(SymbolAnalysisContext context)
    {
        if (context.Symbol is not IMethodSymbol { MethodKind: MethodKind.Ordinary } method || method.Locations.IsEmpty || !method.Locations[0].IsInSource || !ExposureHelper.IsExposed(method))
            return;

        ITypeSymbol returned = ReturnTypeHelper.Unwrap(method.ReturnType);
        if (returned is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
            returned = nullable.TypeArguments[0];

        if (!returned.IsTupleType || ExposureHelper.IsDictatedByContract(method))
            return;

        context.ReportDiagnostic(Diagnostic.Create(Rule, method.Locations[0], method.Name));
    }
}
