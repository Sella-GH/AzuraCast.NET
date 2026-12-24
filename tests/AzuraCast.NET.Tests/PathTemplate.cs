using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Reads the segment names of an OpenAPI path template.
/// </summary>
internal static partial class PathTemplate
{
    public static HashSet<string> GetSegmentNames(string template)
    {
        HashSet<string> names = [with(StringComparer.Ordinal)];
        foreach (Match match in SegmentExpression.Matches(template))
        {
            names.Add(match.Groups["name"].Value);
        }

        return names;
    }

    [GeneratedRegex(@"\{(?<name>[^{}]+)\}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SegmentExpression { get; }
}
