using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;

using AzuraCast.Api;
using AzuraCast.Api.Stations;

using Xunit;

namespace AzuraCast.NET.Tests.Contract;

public sealed class DocumentationContractTests
{
    private const string OutOfRangeForId = "<exception cref='T:System.ArgumentOutOfRangeException'><paramref name='id'/> is zero or less.</exception>";

    private static readonly string[] GoodMember =
    [
        "<member name='M:A.B.GetAsync(System.String,System.Threading.CancellationToken)'>",
        "<summary>Gets one.</summary>",
        "<param name='id'>The ID.</param>",
        "<param name='cancellationToken'>A token.</param>",
        "<returns>The one.</returns>",
        "<exception cref='T:System.ArgumentNullException'>One.</exception>",
        "<exception cref='T:System.ArgumentException'>Two.</exception>",
        "<exception cref='T:AzuraCast.Api.Errors.AzuraCastException'>Three.</exception>",
        "<exception cref='T:AzuraCast.Api.Errors.AzuraCastNotFoundException'>Four.</exception>",
        "<exception cref='T:System.OperationCanceledException'>Five.</exception>",
        "<remarks>Needs no key.</remarks>",
        "</member>"
    ];

    private static readonly ClientMethod Method = new()
    {
        Id = "M:A.B.GetAsync(System.String,System.Threading.CancellationToken)",
        ReturnsValue = true,
        Parameters = ["id", "cancellationToken"]
    };

    private static readonly ClientMethod IdMethod = Method with { IdParameters = ["id"] };

    [Fact]
    public async Task EverySummaryOfTheLibraryIsOneSentenceAsync()
    {
        List<string> problems = DocumentationRules.CheckSummaries(await LoadAsync());

        Assert.True(problems.Count is 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public async Task EverySummaryOfTheLibraryEndsWithAFullStopAsync()
    {
        List<string> problems = DocumentationRules.CheckSummaryEnds(await LoadAsync());

        Assert.True(problems.Count is 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public async Task EveryExceptionOfTheLibraryIsOneSentenceAsync()
    {
        List<string> problems = DocumentationRules.CheckExceptionSentences(await LoadAsync());

        Assert.True(problems.Count is 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public async Task EveryCrefOfTheLibraryIsRelativeToTheApiNamespaceWithSystemForTheFrameworkAsync()
    {
        List<string> problems = DocumentationRules.CheckCrefForms(await LibrarySourcesAsync(), LibraryNames());

        Assert.True(problems.Count is 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public async Task TheSourceOfTheLibraryIsInTheOutputFolderAsync()
        => Assert.True((await LibrarySourcesAsync()).Count is > 100);

    [Fact]
    public async Task EveryClientMethodHasTheDocumentedFormAsync()
    {
        List<string> problems = DocumentationRules.CheckClientMethods(await LoadAsync(), ClientMethods());

        Assert.True(problems.Count is 0, string.Join(Environment.NewLine, problems));
    }

    [Fact]
    public void TheClientInterfacesHoldTheMethodsThatTheRulesCheck()
    {
        List<ClientMethod> methods = ClientMethods();

        Assert.Contains(methods, static method => method.Id.StartsWith("M:AzuraCast.Api.Stations.Podcasts.IAzuraCastStationPodcastsApi.GetAsync(", StringComparison.Ordinal));
        Assert.Contains(methods, static method => method.Id.StartsWith("M:AzuraCast.Api.Stations.IAzuraCastStation.GetProfileAsync(", StringComparison.Ordinal));
    }

    [Fact]
    public void ASummaryOfTwoSentencesIsAProblemAndAnAbbreviationIsNot()
    {
        XDocument documentation = Document
        (
            "<member name='P:A.B'><summary>One. Two.</summary></member>",
            "<member name='P:A.C'><summary>One <see cref='T:A.B'/> of 0.24.1 or so.</summary></member>"
        );

        List<string> problems = DocumentationRules.CheckSummaries(documentation);

        string problem = Assert.Single(problems);
        Assert.Contains("P:A.B", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void ASummaryWithoutAFullStopIsAProblem()
    {
        XDocument documentation = Document
        (
            "<member name='P:A.B'><summary>One</summary></member>",
            "<member name='P:A.C'><summary>One <see langword='null'/>.</summary></member>",
            "<member name='P:A.D'><inheritdoc/></member>"
        );

        List<string> problems = DocumentationRules.CheckSummaryEnds(documentation);

        string problem = Assert.Single(problems);
        Assert.Contains("P:A.B", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void AnExceptionOfTwoSentencesIsAProblem()
    {
        XDocument documentation = Document
        (
            "<member name='M:A.B'><exception cref='T:System.ArgumentException'>One. Two.</exception></member>",
            "<member name='M:A.C'><exception cref='T:System.ArgumentException'><paramref name='a'/> is <see langword='null'/>, empty or e.g. a dot segment.</exception></member>"
        );

        List<string> problems = DocumentationRules.CheckExceptionSentences(documentation);

        string problem = Assert.Single(problems);
        Assert.Contains("M:A.B", problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("""/// <see cref="ArgumentException"/>""")]
    [InlineData("""/// <see cref="AzuraCast.Api.Errors.AzuraCastException"/>""")]
    [InlineData("""/// <exception cref="OperationCanceledException">Cancelled.</exception>""")]
    public void AnUnqualifiedFrameworkCrefOrOneWithTheApiNamespaceIsAProblem(string line)
    {
        Dictionary<string, string> sources = new(StringComparer.Ordinal) { ["A.cs"] = line };
        HashSet<string> names = [with(StringComparer.Ordinal), "Errors", "AzuraCastException"];

        List<string> problems = DocumentationRules.CheckCrefForms(sources, names);

        string problem = Assert.Single(problems);
        Assert.StartsWith("A.cs:1 ", problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("""/// <see cref="System.ArgumentException"/>""")]
    [InlineData("""/// <see cref="Errors.AzuraCastException"/>""")]
    [InlineData("""/// <see cref="AzuraCastException"/>""")]
    [InlineData("""/// <see cref="string"/>""")]
    [InlineData("""/// <see cref="Dispose()"/>""")]
    public void AQualifiedOrRelativeCrefIsNoProblem(string line)
    {
        Dictionary<string, string> sources = new(StringComparer.Ordinal) { ["A.cs"] = line };
        HashSet<string> names = [with(StringComparer.Ordinal), "Errors", "AzuraCastException", "Dispose"];

        Assert.Empty(DocumentationRules.CheckCrefForms(sources, names));
    }

    [Fact]
    public void AMethodInTheDocumentedFormHasNoProblem()
        => Assert.Empty(DocumentationRules.CheckClientMethods(Document(GoodMember), [Method]));

    [Theory]
    [InlineData("<param name='id'>The ID.</param>", "has no <param> for 'id'")]
    [InlineData("<returns>The one.</returns>", "has no <returns>")]
    [InlineData("<remarks>Needs no key.</remarks>", "has no <remarks>")]
    public void AMissingElementIsAProblem(string removed, string expected)
    {
        List<string> problems = DocumentationRules.CheckClientMethods(Document(GoodMember.Where(line => !string.Equals(line, removed, StringComparison.Ordinal))), [Method]);

        Assert.Contains(problems, problem => problem.Contains(expected, StringComparison.Ordinal));
    }

    [Fact]
    public void ARemarkWithoutNeedsIsAProblem()
    {
        List<string> problems = DocumentationRules.CheckClientMethods(Document(GoodMember.Select(static line => line.Replace("Needs no key.", "Sends nothing.", StringComparison.Ordinal))), [Method]);

        Assert.Single(problems);
    }

    [Fact]
    public void ReturnsAfterAnExceptionIsAProblem()
    {
        string[] lines = [.. GoodMember[..4], .. GoodMember[5..10], GoodMember[4], .. GoodMember[10..]];

        List<string> problems = DocumentationRules.CheckClientMethods(Document(lines), [Method]);

        Assert.Contains(problems, static problem => problem.Contains("after an <exception>", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("T:System.ArgumentNullException", "T:System.ArgumentException")]
    [InlineData("T:System.ArgumentException", "T:AzuraCast.Api.Errors.AzuraCastException")]
    [InlineData("T:AzuraCast.Api.Errors.AzuraCastException", "T:AzuraCast.Api.Errors.AzuraCastNotFoundException")]
    [InlineData("T:AzuraCast.Api.Errors.AzuraCastNotFoundException", "T:System.OperationCanceledException")]
    public void ExceptionsOutOfOrderAreAProblem(string first, string second)
    {
        string[] lines = [.. GoodMember.Select(line => Swap(line, first, second))];

        List<string> problems = DocumentationRules.CheckClientMethods(Document(lines), [Method]);

        string problem = Assert.Single(problems);
        Assert.Contains("lists", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void AnIdThatAnOutOfRangeExceptionNamesIsNoProblem()
    {
        string[] lines = [.. GoodMember[..7], OutOfRangeForId, .. GoodMember[7..]];

        Assert.Empty(DocumentationRules.CheckClientMethods(Document(lines), [IdMethod]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("<exception cref='T:System.ArgumentOutOfRangeException'><paramref name='other'/> is zero or less.</exception>")]
    [InlineData("<exception cref='T:System.ArgumentException'><paramref name='id'/> is zero or less.</exception>")]
    public void AnIdThatNoOutOfRangeExceptionNamesIsAProblem(string element)
    {
        string[] lines = [.. GoodMember[..7], element, .. GoodMember[7..]];

        List<string> problems = DocumentationRules.CheckClientMethods(Document(lines), [IdMethod]);

        string problem = Assert.Single(problems);
        Assert.Contains("ArgumentOutOfRangeException that names 'id'", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void AMethodWithoutDocumentationIsAProblem()
        => Assert.Single(DocumentationRules.CheckClientMethods(Document(), [Method]));

    [Fact]
    public void ADocumentationIdFollowsTheCompilerForGenericAndArrayTypes()
    {
        MethodInfo join = typeof(string).GetMethod(nameof(string.Join), [typeof(string), typeof(string[])])!;
        MethodInfo whenAll = typeof(Task).GetMethod(nameof(Task.WhenAll), [typeof(IEnumerable<Task>)])!;
        MethodInfo fromResult = typeof(Task).GetMethod(nameof(Task.FromResult))!;

        Assert.Equal("M:System.String.Join(System.String,System.String[])", DocumentationId.For(join));
        Assert.Equal("M:System.Threading.Tasks.Task.WhenAll(System.Collections.Generic.IEnumerable{System.Threading.Tasks.Task})", DocumentationId.For(whenAll));
        Assert.Equal("M:System.Threading.Tasks.Task.FromResult``1(``0)", DocumentationId.For(fromResult));
    }

    private static async Task<Dictionary<string, string>> LibrarySourcesAsync()
    {
        string root = Path.Join(AppContext.BaseDirectory, "LibrarySource");
        Dictionary<string, string> sources = [with(StringComparer.Ordinal)];

        foreach (string path in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories))
        {
            sources[Path.GetRelativePath(root, path).Replace('\\', '/')] = await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken);
        }

        return sources;
    }

    private static HashSet<string> LibraryNames()
    {
        HashSet<string> names = [with(StringComparer.Ordinal)];
        const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        foreach (Type type in typeof(IAzuraCastClient).Assembly.GetTypes())
        {
            foreach (string segment in (type.Namespace ?? string.Empty).Split('.').Skip(2))
            {
                names.Add(segment);
            }

            names.Add(BareName(type.Name));
            foreach (MemberInfo member in type.GetMembers(All))
            {
                names.Add(BareName(member.Name));
            }
        }

        return names;
    }

    private static string BareName(string name)
        => name.Split('`')[0];

    private static XDocument Document(params IEnumerable<string> members)
        => XDocument.Parse($"<doc><members>{string.Concat(members)}</members></doc>");

    private static async Task<XDocument> LoadAsync()
    {
        string path = Path.ChangeExtension(typeof(IAzuraCastClient).Assembly.Location, ".xml");

        await using FileStream stream = File.OpenRead(path);

        return await XDocument.LoadAsync(stream, LoadOptions.None, TestContext.Current.CancellationToken);
    }

    private static List<ClientMethod> ClientMethods()
        => [.. typeof(IAzuraCastClient).Assembly.GetExportedTypes()
            .Where(static type => type == typeof(IAzuraCastStation) || (type.IsInterface && type.Name.StartsWith("IAzuraCast", StringComparison.Ordinal) && type.Name.EndsWith("Api", StringComparison.Ordinal)))
            .SelectMany(static type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(static method => !method.IsSpecialName)
            .Select(ToClientMethod)];

    private static ClientMethod ToClientMethod(MethodInfo method)
    {
        return new()
        {
            Id = DocumentationId.For(method),
            ReturnsValue = method.ReturnType != typeof(void),
            Parameters = [.. method.GetParameters().Select(static parameter => parameter.Name!)],
            IdParameters = [.. method.GetParameters().Where(static parameter => parameter.ParameterType == typeof(long)).Select(static parameter => parameter.Name!)]
        };
    }

    private static string Swap(string line, string first, string second)
        => line.Replace(first, "\u0001", StringComparison.Ordinal).Replace(second, first, StringComparison.Ordinal).Replace("\u0001", second, StringComparison.Ordinal);
}
