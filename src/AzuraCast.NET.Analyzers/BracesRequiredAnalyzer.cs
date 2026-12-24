using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace AzuraCast.NET.Analyzers;

/// <summary>
/// AZN0001: reports the body of an <see langword="if"/>, <see langword="else"/>, <see langword="for"/>, <see langword="foreach"/>, <see langword="while"/>, <see langword="do"/>, <see langword="using"/>, <see langword="lock"/> or <see langword="fixed"/> statement that has no braces.
/// The exceptions are an <see langword="if"/> without <see langword="else"/> whose body is on one line, whose braces <see cref="BracesNotNeededAnalyzer"/> reports, and a <see langword="using"/> directly followed by another one, whose braces belong to the last.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
internal sealed class BracesRequiredAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Rule = new
    (
        DiagnosticIds.BracesRequired,
        "Braces required",
        "Put braces around the body of this '{0}' statement",
        DiagnosticIds.Category,
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Every body has braces, except the body of an if without else that is one statement on one line.",
        helpLinkUri: DiagnosticIds.PatternsAndCollectionsHelpLink
    );

    /// <inheritdoc/>
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => [Rule];

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeIf, SyntaxKind.IfStatement);
        context.RegisterSyntaxNodeAction(AnalyzeLoopOrScope, SyntaxKind.ForStatement, SyntaxKind.ForEachStatement, SyntaxKind.ForEachVariableStatement, SyntaxKind.WhileStatement, SyntaxKind.DoStatement, SyntaxKind.UsingStatement, SyntaxKind.LockStatement, SyntaxKind.FixedStatement);
    }

    private static void AnalyzeIf(SyntaxNodeAnalysisContext context)
    {
        // An "else if" belongs to the chain that its first "if" analyses.
        if (context.Node is not IfStatementSyntax { Parent: not ElseClauseSyntax } root)
            return;

        if (root.Else is null && LineSpans.IsOnOneLine(root.Statement, context.CancellationToken))
            return;

        for (IfStatementSyntax? current = root; current is not null; current = current.Else?.Statement as IfStatementSyntax)
        {
            Report(in context, current.Statement, "if");

            if (current.Else is { Statement: not IfStatementSyntax } elseClause)
                Report(in context, elseClause.Statement, "else");
        }
    }

    private static void AnalyzeLoopOrScope(SyntaxNodeAnalysisContext context)
    {
        StatementSyntax? body = context.Node switch
        {
            ForStatementSyntax node => node.Statement,
            CommonForEachStatementSyntax node => node.Statement,
            WhileStatementSyntax node => node.Statement,
            DoStatementSyntax node => node.Statement,
            UsingStatementSyntax node => node.Statement,
            LockStatementSyntax node => node.Statement,
            FixedStatementSyntax node => node.Statement,
            _ => null
        };

        if (body is null)
            return;

        // "using (a) using (b) { }" is one scope of two resources, the braces belong to the last.
        if (context.Node is UsingStatementSyntax && body is UsingStatementSyntax)
            return;

        Report(in context, body, GetKeyword(context.Node));
    }

    private static string GetKeyword(SyntaxNode node)
        => node switch
        {
            ForStatementSyntax => "for",
            CommonForEachStatementSyntax => "foreach",
            WhileStatementSyntax => "while",
            DoStatementSyntax => "do",
            UsingStatementSyntax => "using",
            FixedStatementSyntax => "fixed",
            _ => "lock"
        };

    private static void Report(in SyntaxNodeAnalysisContext context, StatementSyntax body, string keyword)
    {
        if (body is not BlockSyntax)
            context.ReportDiagnostic(Diagnostic.Create(Rule, body.GetLocation(), keyword));
    }
}
