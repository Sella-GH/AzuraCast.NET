using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Testing;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

using Xunit;

namespace AzuraCast.NET.Analyzers.Tests;

/// <summary>
/// Runs one analyser over a source text.
/// </summary>
/// <remarks>
/// The expected diagnostics are marked in the source as <c language="csharp">{|AZN0001:code|}</c>.
/// </remarks>
internal static class AnalyzerRunner
{
    private const string TestProjectConfig = "is_global = true\nbuild_property.IsTestProject = true\n";

    /// <summary>
    /// Verifies that the analyser reports exactly the marked spans and nothing else.
    /// </summary>
    /// <typeparam name="TAnalyzer">The analyser.</typeparam>
    /// <param name="source">The source text with its markup.</param>
    /// <param name="isTestProject">Whether the compilation is a test project, as the build property <c language="xml">IsTestProject</c> says.</param>
    /// <param name="outputKind">The kind of the compilation, which has to be a program for a source with top-level statements.</param>
    /// <returns>The task of the verification.</returns>
    internal static async Task VerifyAsync<TAnalyzer>(string source, bool isTestProject = false, OutputKind outputKind = OutputKind.DynamicallyLinkedLibrary)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        CSharpAnalyzerTest<TAnalyzer, DefaultVerifier> test = new()
        {
            TestCode = source,
            ReferenceAssemblies = ReferenceAssemblies.Net.Net100
        };

        test.TestState.OutputKind = outputKind;
        if (isTestProject)
            test.TestState.AnalyzerConfigFiles.Add(("/.globalconfig", TestProjectConfig));

        await test.RunAsync(TestContext.Current.CancellationToken);
    }

    /// <summary>
    /// Gives the source of a class with the members, after a <c language="csharp">using System;</c> directive.
    /// </summary>
    /// <param name="members">The members of the class with their markup.</param>
    /// <returns>The source text.</returns>
    internal static string InClass(string members)
        => $$"""
            using System;

            internal sealed class Sample
            {
            {{members}}
            }
            """;
}
