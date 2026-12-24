using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

using Xunit;

namespace AzuraCast.NET.Analyzers.Tests;

/// <summary>
/// Checks what every rule of the project must carry, whatever it reports.
/// </summary>
public sealed partial class DiagnosticContractTests
{
    private const string HelpLinkPrefix = "https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/000-handbook/115-coding-rules-and-analysers.md#";

    [GeneratedRegex(@"^AZN\d{4}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IdPattern { get; }

    [Fact]
    public void EveryDescriptorIsAnEnabledWarningOfTheCategoryWithTheHelpLinkOfItsReleaseEntry()
    {
        string releaseNotes = ReadReleaseNotes();
        List<DiagnosticDescriptor> descriptors = [.. GetAnalyzers().SelectMany(static analyzer => analyzer.SupportedDiagnostics)];

        Assert.NotEmpty(descriptors);

        foreach (DiagnosticDescriptor descriptor in descriptors)
        {
            Assert.Equal(DiagnosticIds.Category, descriptor.Category);
            Assert.Equal(DiagnosticSeverity.Warning, descriptor.DefaultSeverity);
            Assert.True(descriptor.IsEnabledByDefault);
            Assert.StartsWith(HelpLinkPrefix, descriptor.HelpLinkUri, StringComparison.Ordinal);
            Assert.True
            (
                releaseNotes.Contains($"[Documentation]({descriptor.HelpLinkUri})", StringComparison.Ordinal),
                $"The entry of {descriptor.Id} in the AnalyzerReleases files has another help link than the descriptor."
            );
        }
    }

    [Fact]
    public void EveryIdOfDiagnosticIdsBelongsToExactlyOneDescriptor()
    {
        List<string> reported = [.. GetAnalyzers().SelectMany(static analyzer => analyzer.SupportedDiagnostics).Select(static descriptor => descriptor.Id)];

        Assert.Equal(GetIdsOfDiagnosticIds().Order(StringComparer.Ordinal), reported.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void EveryRuleHasAnAnalyzerClassNamedInItsReleaseEntry()
    {
        string releaseNotes = ReadReleaseNotes();

        foreach (DiagnosticAnalyzer analyzer in GetAnalyzers())
        {
            foreach (DiagnosticDescriptor descriptor in analyzer.SupportedDiagnostics)
            {
                Assert.Contains($"{descriptor.Id} | {descriptor.Category} | Warning | {analyzer.GetType().Name},", releaseNotes, StringComparison.Ordinal);
            }
        }
    }

    private static List<DiagnosticAnalyzer> GetAnalyzers()
        => [.. typeof(DiagnosticIds).Assembly
            .GetTypes()
            .Where(static type => !type.IsAbstract && type.IsSubclassOf(typeof(DiagnosticAnalyzer)))
            .Select(Create)
            .OfType<DiagnosticAnalyzer>()];

    private static object? Create(Type type)
        => Activator.CreateInstance(type);

    private static HashSet<string> GetIdsOfDiagnosticIds()
        => typeof(DiagnosticIds)
            .GetFields(BindingFlags.Static | BindingFlags.NonPublic)
            .Where(static field => field.IsLiteral)
            .Select(static field => field.GetRawConstantValue())
            .OfType<string>()
            .Where(static value => IdPattern.IsMatch(value))
            .ToHashSet(StringComparer.Ordinal);

    private static string ReadReleaseNotes()
    {
        string folder = Path.Join(AppContext.BaseDirectory, "AnalyzerReleases");

        return string.Join('\n', Directory.GetFiles(folder, "AnalyzerReleases.*.md").Select(File.ReadAllText));
    }
}
