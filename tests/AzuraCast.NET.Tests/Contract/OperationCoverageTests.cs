using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

using AzuraCast.Api;

using Microsoft.OpenApi;

using Xunit;

namespace AzuraCast.NET.Tests.Contract;

public sealed class OperationCoverageTests
{
    private const string AttributeName = "AzuraCast.Api.Operations.AzuraCastOperationAttribute";

    [Fact]
    public async Task TheOperationsWithoutAClientMethodAreExactlyTheCommittedListAsync()
    {
        OpenApiDocument document = await PatchedOpenApiDocument.GetDocumentAsync();
        List<OpenApiOperationEntry> entries = OpenApiOperations.List(document);
        string[] operationIds = [.. entries.Select(static entry => entry.Operation.OperationId!)];
        string[] pagedIds = [.. entries.Where(static entry => entry.IsPaged).Select(static entry => entry.Operation.OperationId!)];
        string[] listed = [.. (await File.ReadAllLinesAsync(OpenApiFiles.UncoveredOperations, TestContext.Current.CancellationToken)).Select(static line => line.Trim()).Where(static line => line.Length is > 0)];

        List<string> problems = OperationCoverage.Check(operationIds, pagedIds, ReadClaims(), listed);

        Assert.True(problems.Count is 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public void AnUnknownOperationAndADoubleClaimAreProblems()
    {
        List<string> problems = OperationCoverage.Check
        (
            ["a", "b"],
            [],
            [("First", "a", false), ("Second", "a", false), ("Third", "c", false)],
            ["b"]
        );

        Assert.Equal(2, problems.Count);
        Assert.Contains(problems, static problem => problem.Contains("Third", StringComparison.Ordinal) && problem.Contains("'c'", StringComparison.Ordinal));
        Assert.Contains(problems, static problem => problem.Contains("'a'", StringComparison.Ordinal) && problem.Contains("First and Second", StringComparison.Ordinal));
    }

    [Fact]
    public void ADifferenceToTheListNamesWhatToAddAndWhatToRemove()
    {
        List<string> problems = OperationCoverage.Check(["a", "b", "c"], [], [("First", "a", false)], ["a", "b"]);

        Assert.Equal(2, problems.Count);
        Assert.Contains(problems, static problem => problem.StartsWith("Add", StringComparison.Ordinal) && problem.Contains(Environment.NewLine + "c", StringComparison.Ordinal));
        Assert.Contains(problems, static problem => problem.StartsWith("Remove", StringComparison.Ordinal) && problem.Contains(Environment.NewLine + "a", StringComparison.Ordinal));
    }

    [Fact]
    public void AnUnsortedListIsAProblem()
    {
        List<string> problems = OperationCoverage.Check(["a", "b"], [], [], ["b", "a"]);

        Assert.Equal([$"{OperationCoverage.ListPath} is not sorted ordinally."], problems);
    }

    [Fact]
    public void APagedOperationWithOneWholeAndOnePageMethodIsNoProblem()
    {
        List<string> problems = OperationCoverage.Check(["a"], ["a"], [("Whole", "a", false), ("Page", "a", true)], []);

        Assert.Empty(problems);
    }

    [Fact]
    public void APagedOperationWithoutAPageMethodIsAProblem()
    {
        List<string> problems = OperationCoverage.Check(["a", "b"], ["a", "b"], [("Whole", "a", false)], ["b"]);

        Assert.Equal(["Add a page method (IsPage = true) for these operations, which the document marks with x-pagedAnswer:" + Environment.NewLine + "a"], problems);
    }

    [Fact]
    public void APageMethodOfAnOperationThatIsNotPagedIsAProblem()
    {
        List<string> problems = OperationCoverage.Check(["a"], [], [("Whole", "a", false), ("Page", "a", true)], []);

        Assert.Equal(["Page reads a page of 'a', which the document does not mark with x-pagedAnswer."], problems);
    }

    [Fact]
    public void APageMethodWithoutAWholeListMethodIsAProblem()
    {
        List<string> problems = OperationCoverage.Check(["a"], ["a"], [("Page", "a", true)], ["a"]);

        Assert.Equal(["Page reads a page of 'a', which has no method for the whole list."], problems);
    }

    [Fact]
    public void TwoPageMethodsOfOneOperationAreAProblem()
    {
        List<string> problems = OperationCoverage.Check(["a"], ["a"], [("Whole", "a", false), ("First", "a", true), ("Second", "a", true)], []);

        Assert.Equal(["A page of the operationId 'a' is claimed by First and Second."], problems);
    }

    private static List<(string Method, string OperationId, bool IsPage)> ReadClaims()
    {
        Assembly assembly = typeof(IAzuraCastClient).Assembly;
        Type attributeType = assembly.GetType(AttributeName) ?? throw new InvalidOperationException(AttributeName + " is not in the library.");
        PropertyInfo operationId = attributeType.GetProperty("OperationId") ?? throw new InvalidOperationException(AttributeName + " has no OperationId.");
        PropertyInfo isPage = attributeType.GetProperty("IsPage") ?? throw new InvalidOperationException(AttributeName + " has no IsPage.");
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        List<(string Method, string OperationId, bool IsPage)> claims = [];
        foreach (Type type in assembly.GetTypes())
        {
            foreach (MethodInfo method in type.GetMethods(All))
            {
                foreach (object attribute in method.GetCustomAttributes(attributeType, inherit: false))
                {
                    claims.Add(($"{type.FullName}.{method.Name}", operationId.GetValue(attribute) as string ?? string.Empty, isPage.GetValue(attribute) is true));
                }
            }
        }

        return claims;
    }
}
