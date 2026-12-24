using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Xunit;

namespace CodeRules.Analyzers.Tests;

/// <summary>
/// Checks what every rule of the project must carry, whatever it reports.
/// </summary>
public sealed class DiagnosticContractTests
{
    [Fact]
    public void EveryDescriptorIsAnEnabledWarningOfTheCategoryWithoutAHelpLink()
    {
        List<DiagnosticDescriptor> descriptors = [.. AnalyzerRunner.GetAnalyzers().SelectMany(static analyzer => analyzer.SupportedDiagnostics)];

        Assert.NotEmpty(descriptors);

        foreach (DiagnosticDescriptor descriptor in descriptors)
        {
            Assert.Equal(DiagnosticIds.Category, descriptor.Category);
            Assert.Equal(DiagnosticSeverity.Warning, descriptor.DefaultSeverity);
            Assert.True(descriptor.IsEnabledByDefault);
            Assert.Empty(descriptor.HelpLinkUri);
        }
    }

    [Fact]
    public void EveryIdOfDiagnosticIdsBelongsToExactlyOneDescriptor()
    {
        List<string> reported = [.. AnalyzerRunner.GetAnalyzers().SelectMany(static analyzer => analyzer.SupportedDiagnostics).Select(static descriptor => descriptor.Id)];

        Assert.Equal(GetIdsOfDiagnosticIds().Order(StringComparer.Ordinal), reported.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void EveryRuleHasAnAnalyzerClassNamedInItsReleaseEntry()
    {
        string releaseNotes = ReadReleaseNotes();

        foreach (DiagnosticAnalyzer analyzer in AnalyzerRunner.GetAnalyzers())
        {
            foreach (DiagnosticDescriptor descriptor in analyzer.SupportedDiagnostics)
            {
                Assert.Contains($"{descriptor.Id} | {descriptor.Category} | Warning | {analyzer.GetType().Name}", releaseNotes, StringComparison.Ordinal);
            }
        }
    }

    private static HashSet<string> GetIdsOfDiagnosticIds()
        => typeof(DiagnosticIds)
            .GetFields(BindingFlags.Static | BindingFlags.NonPublic)
            .Where(static field => field.IsLiteral)
            .Select(static field => field.GetRawConstantValue())
            .OfType<string>()
            .Where(static value => value.StartsWith("RUL", StringComparison.Ordinal))
            .ToHashSet(StringComparer.Ordinal);

    private static string ReadReleaseNotes()
    {
        string folder = Path.Join(AppContext.BaseDirectory, "AnalyzerReleases");

        return string.Join('\n', Directory.GetFiles(folder, "AnalyzerReleases.*.md").Select(File.ReadAllText));
    }
}
