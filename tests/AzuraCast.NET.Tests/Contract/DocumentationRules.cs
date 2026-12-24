using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Checks the XML documentation file of the library against the rules of 055-xml-documentation.md in the handbook.
/// </summary>
internal static partial class DocumentationRules
{
    private static readonly HashSet<string> Keywords = [with(StringComparer.Ordinal), "bool", "byte", "char", "decimal", "double", "float", "int", "long", "object", "short", "string", "uint", "ulong", "ushort", "void"];
    private static readonly HashSet<string> FrameworkRoots = [with(StringComparer.Ordinal), "System", "Microsoft", "Polly"];

    private const string ArgumentNull = "T:System.ArgumentNullException";
    private const string ArgumentOutOfRange = "T:System.ArgumentOutOfRangeException";
    private const string ClientError = "T:AzuraCast.Api.Errors.AzuraCastException";
    private const string ErrorsPrefix = "T:AzuraCast.Api.Errors.";
    private const string Cancelled = "T:System.OperationCanceledException";

    /// <summary>
    /// Returns the members whose summary holds more than one sentence.
    /// </summary>
    /// <param name="documentation">The XML documentation file.</param>
    public static List<string> CheckSummaries(XDocument documentation)
    {
        List<string> problems = [];

        foreach (XElement member in Members(documentation))
        {
            XElement? summary = member.Element("summary");

            if (summary is not null && SentenceBreak.IsMatch(Text(summary)))
                problems.Add($"{Id(member)} has a summary of more than one sentence. Move the rest into <remarks>.");
        }

        return problems;
    }

    /// <summary>
    /// Returns the members whose summary does not end with a full stop.
    /// </summary>
    /// <param name="documentation">The XML documentation file.</param>
    public static List<string> CheckSummaryEnds(XDocument documentation)
    {
        List<string> problems = [];

        foreach (XElement member in Members(documentation))
        {
            XElement? summary = member.Element("summary");

            if (summary is not null && Text(summary) is not [.., '.'])
                problems.Add($"{Id(member)} has a summary that does not end with a full stop.");
        }

        return problems;
    }

    /// <summary>
    /// Returns the members with an exception element of more than one sentence.
    /// </summary>
    /// <param name="documentation">The XML documentation file.</param>
    public static List<string> CheckExceptionSentences(XDocument documentation)
    {
        List<string> problems = [];

        foreach (XElement member in Members(documentation))
        {
            foreach (XElement exception in member.Elements("exception").Where(static exception => SentenceBreak.IsMatch(Text(exception))))
            {
                problems.Add($"{Id(member)} has an <exception> for {(string?)exception.Attribute("cref")} of more than one sentence. Move the rest into <remarks>.");
            }
        }

        return problems;
    }

    /// <summary>
    /// Returns the crefs of the source files that are not written relative to <c language="text">AzuraCast.Api</c> or that lack the <c language="text">System.</c> of a framework type.
    /// </summary>
    /// <param name="sources">The text of each source file by its path.</param>
    /// <param name="resolvable">The first names of a cref that the library resolves itself: its namespaces, its types and the names of its members.</param>
    public static List<string> CheckCrefForms(IReadOnlyDictionary<string, string> sources, IReadOnlySet<string> resolvable)
    {
        List<string> problems = [];

        foreach ((string path, string text) in sources)
        {
            string[] lines = text.Split('\n');

            for (int index = 0; index < lines.Length; index++)
            {
                foreach (Match match in CrefAttribute.Matches(lines[index]))
                {
                    string first = FirstName(match.Groups["cref"].Value);

                    if (!IsRelativeToLibrary(first, resolvable))
                        problems.Add(string.Create(CultureInfo.InvariantCulture, $"{path}:{index + 1} cref '{match.Groups["cref"].Value}' is not relative to AzuraCast.Api or lacks the System. of a framework type."));
                }
            }
        }

        return problems;
    }

    /// <summary>
    /// Returns what each client method lacks of the form: a param, the returns, the order of the elements, the exception for an ID of zero or less, and the Needs remark.
    /// </summary>
    /// <param name="documentation">The XML documentation file.</param>
    /// <param name="methods">The public methods of the client interfaces.</param>
    public static List<string> CheckClientMethods(XDocument documentation, IReadOnlyCollection<ClientMethod> methods)
    {
        Dictionary<string, XElement> members = Members(documentation).ToDictionary(Id, StringComparer.Ordinal);
        List<string> problems = [];

        foreach (ClientMethod method in methods)
        {
            if (!members.TryGetValue(method.Id, out XElement? member))
            {
                problems.Add($"{method.Id} has no documentation.");
                continue;
            }

            problems.AddRange(CheckClientMethod(method, member));
        }

        return problems;
    }

    private static IEnumerable<string> CheckClientMethod(ClientMethod method, XElement member)
    {
        HashSet<string?> documented = [with(StringComparer.Ordinal), .. member.Elements("param").Select(static param => (string?)param.Attribute("name"))];

        foreach (string parameter in method.Parameters.Where(parameter => !documented.Contains(parameter)))
        {
            yield return $"{method.Id} has no <param> for '{parameter}'.";
        }

        XElement[] elements = [.. member.Elements()];
        int returns = Array.FindIndex(elements, static element => element.Name == "returns");

        if (method.ReturnsValue && returns is < 0)
            yield return $"{method.Id} has no <returns>.";

        string[] exceptions = [.. elements.Where(static element => element.Name == "exception").Select(static element => (string?)element.Attribute("cref") ?? string.Empty)];
        int firstException = Array.FindIndex(elements, static element => element.Name == "exception");

        if (returns is >= 0 && firstException is >= 0 && returns > firstException)
            yield return $"{method.Id} has <returns> after an <exception>.";

        for (int index = 1; index < exceptions.Length; index++)
        {
            if (Rank(exceptions[index]) < Rank(exceptions[index - 1]))
            {
                yield return $"{method.Id} lists {exceptions[index]} after {exceptions[index - 1]}. Order the exceptions: ArgumentNullException, the other argument exceptions, AzuraCastException, the other Errors types, OperationCanceledException.";
                break;
            }
        }

        HashSet<string> refusedIds = new
        (
            member.Elements("exception")
                .Where(static exception => string.Equals((string?)exception.Attribute("cref"), ArgumentOutOfRange, StringComparison.Ordinal))
                .SelectMany(static exception => exception.Elements("paramref"))
                .Select(static paramref => (string?)paramref.Attribute("name") ?? string.Empty),
            StringComparer.Ordinal
        );

        foreach (string id in method.IdParameters.Where(id => !refusedIds.Contains(id)))
        {
            yield return $"{method.Id} has no <exception> for ArgumentOutOfRangeException that names '{id}'.";
        }

        if (!member.Elements("remarks").Any(static remarks => NeedsLine.IsMatch(remarks.Value)))
            yield return $"{method.Id} has no <remarks> with a line that starts with 'Needs'.";
    }

    private static bool IsRelativeToLibrary(string first, IReadOnlySet<string> resolvable)
        => Keywords.Contains(first) || FrameworkRoots.Contains(first) || resolvable.Contains(first);

    private static string FirstName(string cref)
    {
        string name = (cref.Length is > 1 && cref[1] is ':') ? cref[2..] : cref;

        int end = name.IndexOfAny(['.', '(', '{', '`']);

        return (end is < 0) ? name : name[..end];
    }

    private static int Rank(string cref)
        => cref switch
        {
            ArgumentNull => 0,
            ClientError => 2,
            Cancelled => 4,
            _ when cref.StartsWith(ErrorsPrefix, StringComparison.Ordinal) => 3,
            _ => 1
        };

    private static IEnumerable<XElement> Members(XDocument documentation)
        => documentation.Descendants("member");

    private static string Id(XElement member)
        => (string?)member.Attribute("name") ?? string.Empty;

    private static string Text(XElement element)
        => Whitespace.Replace(string.Concat(element.DescendantNodes().OfType<XText>().Select(static text => text.Value)), " ").Trim();

    [GeneratedRegex(@"[.!?](?<!\b(?:i\.e|e\.g)\.)\s+[A-Z0-9]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SentenceBreak { get; }

    [GeneratedRegex("cref=\"(?<cref>[^\"]+)\"", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CrefAttribute { get; }

    [GeneratedRegex(@"^\s*Needs ", RegexOptions.Multiline | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NeedsLine { get; }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Whitespace { get; }
}
