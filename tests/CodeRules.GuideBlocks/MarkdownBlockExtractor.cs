using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace CodeRules.GuideBlocks;

/// <summary>
/// Finds the C# code blocks of a Markdown text.
/// </summary>
public static partial class MarkdownBlockExtractor
{
    private const int TimeoutMilliseconds = 1000;
    private const string CSharpTag = "csharp";
    private const string FrameworkTabPrefix = "net";

    private static readonly FrozenSet<string> CSharpTags = FrozenSet.ToFrozenSet<string>([CSharpTag, "cs", "c#", "csx"], StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gives the C# code blocks of a Markdown text.
    /// A block with a <c language="xml">&lt;!-- not compiled: reason --&gt;</c> line directly before its fence is left out.
    /// A block in a DocFX tab whose id names a framework, such as <c language="text"># [.NET 11](#tab/net11)</c>, is for that framework, up to the <c language="text">---</c> that closes the group.
    /// A fence whose tag is <c language="text">cs</c>, <c language="text">c#</c> or <c language="text">csx</c>, or has something behind its C# name, such as <c language="text">csharp{1}</c>, comes back as a block with a problem.
    /// So does a C# fence that has a marker without a reason, stands in a tab of a framework that the tests do not target or never closes.
    /// A C# fence in a quote or an alert comes back with a problem too, because its lines are not read there.
    /// </summary>
    /// <param name="path">The repository path of the file, used in every finding.</param>
    /// <param name="markdown">The text of the file.</param>
    /// <param name="frameworkTabs">The tab ids of the target frameworks that the tests compile for, such as <c language="text">net11</c>.</param>
    /// <returns>The blocks in the order of the text.</returns>
    public static IReadOnlyList<MarkdownCodeBlock> Extract(string path, string markdown, IReadOnlyCollection<string> frameworkTabs)
    {
        ArgumentNullException.ThrowIfNull(markdown);

        string[] lines = markdown.ReplaceLineEndings("\n").Split('\n');
        List<MarkdownCodeBlock> blocks = [];

        int index = 0;
        string? tab = null;
        while (index < lines.Length)
        {
            Match opening = OpeningPattern.Match(lines[index]);
            if (!opening.Success)
            {
                if (IsQuotedCSharpFence(lines[index]))
                    blocks.Add(QuotedBlock(path, index + 1));

                tab = NextTab(lines[index], tab);
                index++;
                continue;
            }

            // The code below a fence on the line of a list marker is indented by the width of the marker.
            string indent = opening.Groups["indent"].Value + new string(' ', opening.Groups["list"].Length);
            string fence = opening.Groups["fence"].Value;
            string tag = opening.Groups["tag"].Value;
            int fenceLine = index + 1;
            Match marker = Match.Empty;
            if (index is > 0)
                marker = MarkerPattern.Match(lines[index - 1]);

            index++;
            int closing = Array.FindIndex(lines, index, line => IsClosing(line, fence));
            bool closed = closing is >= 0;
            int end = (closed) ? closing : lines.Length;
            string code = string.Join('\n', lines[index..end].Select(line => StripIndent(line, indent)));
            index = (closed) ? end + 1 : end;

            if (!IsCSharpFenceTag(tag))
                continue;

            string? framework = (tab?.StartsWith(FrameworkTabPrefix, StringComparison.Ordinal) is true) ? tab : null;

            string? problem = FindProblem(path, fenceLine, tag, marker, closed) ?? FindFrameworkProblem(path, fenceLine, framework, frameworkTabs);
            if (problem is null && marker.Success)
                continue;

            MarkdownCodeBlock block = new()
            {
                Path = path,
                Line = fenceLine + 1,
                Text = code,
                Problem = problem,
                Framework = framework
            };

            blocks.Add(block);
        }

        return blocks;
    }

    private static bool IsQuotedCSharpFence(string line)
    {
        Match quoted = QuotedOpeningPattern.Match(line);
        return quoted.Success && IsCSharpFenceTag(quoted.Groups["tag"].Value);
    }

    /// <summary>
    /// Says whether the tag of a fence starts with a name of C#.
    /// </summary>
    /// <remarks>
    /// A renderer may read more behind the name of the language, such as the lines to highlight.
    /// </remarks>
    private static bool IsCSharpFenceTag(string tag)
        => CSharpTags.Contains(LanguageNamePattern.Match(tag).Value);

    private static MarkdownCodeBlock QuotedBlock(string path, int fenceLine)
        => new()
        {
            Path = path,
            Line = fenceLine + 1,
            Text = string.Empty,
            Problem = Format(path, fenceLine, "A C# block in a quote or an alert is not compiled. Move it out of the quote."),
            Framework = null
        };

    private static string? FindProblem(string path, int fenceLine, string tag, Match marker, bool closed)
    {
        bool isCSharpTag = string.Equals(tag, CSharpTag, StringComparison.OrdinalIgnoreCase);
        bool hasNoReason = marker.Success && marker.Groups["reason"].Value.Trim().Length is 0;

        return (isCSharpTag, hasNoReason, closed) switch
        {
            (false, _, _) => Format(path, fenceLine, $"The fence tag '{tag}' is no tag for C#. Write '{CSharpTag}' so that the block is compiled."),
            (_, true, _) => Format(path, fenceLine - 1, "The marker 'not compiled' has no reason. Write '<!-- not compiled: reason -->'."),
            (_, _, false) => Format(path, fenceLine, "The fence never closes."),
            _ => null
        };
    }

    private static string? FindFrameworkProblem(string path, int fenceLine, string? framework, IReadOnlyCollection<string> frameworkTabs)
    {
        return (framework is null || frameworkTabs.Contains(framework, StringComparer.Ordinal))
            ? null
            : Format(path, fenceLine, $"The tab '{framework}' names no framework that the tests compile for. Use {string.Join(" or ", frameworkTabs.Order(StringComparer.Ordinal))}.");
    }

    private static string? NextTab(string line, string? tab)
    {
        Match heading = TabPattern.Match(line);
        return (heading.Success, line.Trim()) switch
        {
            (true, _) => heading.Groups["id"].Value,
            (false, "---") => null,
            _ => tab
        };
    }

    private static string Format(string path, int line, string message)
        => string.Create(CultureInfo.InvariantCulture, $"{path}({line},1): error DOC0001: {message}");

    private static bool IsClosing(string line, string fence)
    {
        string trimmed = line.Trim();
        return trimmed.Length >= fence.Length && trimmed.AsSpan().Trim(fence[0]).IsEmpty;
    }

    private static string StripIndent(string line, string indent)
        => (line.StartsWith(indent, StringComparison.Ordinal)) ? line[indent.Length..] : line.TrimStart();

    // A backtick later on the line makes inline code of the run, and no fence.
    [GeneratedRegex(@"^(?<indent>[ \t]*)(?<list>(?:(?:[-*+]|[0-9]{1,9}[.)])[ \t]+)*)(?<fence>`{3,}(?!.*`)|~{3,})[ \t]*(?<tag>[^`\s]*)", RegexOptions.None, matchTimeoutMilliseconds: TimeoutMilliseconds)]
    private static partial Regex OpeningPattern { get; }

    [GeneratedRegex(@"^[-*+.)0-9 \t]*>[-*+.)0-9> \t]*(?:`{3,}(?!.*`)|~{3,})[ \t]*(?<tag>[^`\s]*)", RegexOptions.None, matchTimeoutMilliseconds: TimeoutMilliseconds)]
    private static partial Regex QuotedOpeningPattern { get; }

    [GeneratedRegex(@"^[\p{L}\p{Nd}#]*", RegexOptions.None, matchTimeoutMilliseconds: TimeoutMilliseconds)]
    private static partial Regex LanguageNamePattern { get; }

    [GeneratedRegex(@"^#+[ \t]*\[[^\]]*\]\(#tab/(?<id>[^)\s]+)\)", RegexOptions.None, matchTimeoutMilliseconds: TimeoutMilliseconds)]
    private static partial Regex TabPattern { get; }

    [GeneratedRegex(@"^\s*<!--\s*not compiled\s*:?(?<reason>.*?)-->\s*$", RegexOptions.None, matchTimeoutMilliseconds: TimeoutMilliseconds)]
    private static partial Regex MarkerPattern { get; }
}
