using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// Replaces the real IDs of the resources that a recording created by their fixed values, so that every server gives the same fixtures.
/// </summary>
internal static class CanonicalIds
{
    /// <summary>
    /// The context for a number that is the name of a property, as in "18": {}.
    /// </summary>
    internal const string KeyContext = "[key]";

    /// <summary>
    /// The context for a number at the start of a CSV line.
    /// </summary>
    internal const string LineContext = "[line]";
    private const char PatternPrefix = '~';
    private const char Marker = '\u0001';
    private const int TimeoutMilliseconds = 1000;

    /// <summary>
    /// Replaces each real ID by its fixed value where the text names it in one of its contexts.
    /// </summary>
    /// <param name="text">The text of a body or a header.</param>
    /// <param name="ids">The IDs to replace.</param>
    /// <returns>The text with the fixed values.</returns>
    /// <remarks>
    /// A number is small and shared by every kind of resource, so it counts only in its contexts: a name such as station stands for /station/3, "station": 3 and station="3".
    /// <see cref="KeyContext"/> and <see cref="LineContext"/> are two more places, and a context that starts with ~ is a regular expression for the text that comes right before the number, for a number that no name can tell from another one of the same answer.
    /// A text that is not a number needs no context and counts when no letter or digit touches it.
    /// The IDs are replaced in the given order, and a place that an earlier ID took is not given to a later one.
    /// </remarks>
    internal static string Rewrite(string text, IReadOnlyList<IdRewrite> ids)
    {
        // Each real ID becomes a marker first, so that a fixed value that equals another real ID is not replaced again.
        string result = text;
        for (int index = 0; index < ids.Count; index++)
        {
            IdRewrite id = ids[index];
            if (!string.Equals(id.Real, id.Fixed, StringComparison.Ordinal))
                result = Regex.Replace(result, CreatePattern(in id), CreateMarker(index), RegexOptions.None, TimeSpan.FromMilliseconds(TimeoutMilliseconds));
        }

        for (int index = 0; index < ids.Count; index++)
        {
            result = result.Replace(CreateMarker(index), ids[index].Fixed, StringComparison.Ordinal);
        }

        return result;
    }

    private static string CreateMarker(int index)
        => string.Create(CultureInfo.InvariantCulture, $"{Marker}{index}{Marker}");

    private static string CreatePattern(in IdRewrite id)
    {
        string real = Regex.Escape(id.Real);
        if (id.Real.Length is 0 || !id.Real.All(char.IsAsciiDigit))
            return $"(?<![0-9A-Za-z]){real}(?![0-9A-Za-z])";

        List<string> places = [];
        foreach (string context in id.Contexts)
        {
            string name = Regex.Escape(context);
            places.Add(context switch
            {
                KeyContext => """(?<=")REAL(?="\s*:)""",
                LineContext => "(?<=\n|^)REAL(?=,)",
                _ when context is [PatternPrefix, ..] => $"""(?<={context[1..]})REAL(?![\w.])""",
                _ => $$"""(?<=/{{name}}/|"{{name}}"\s*:\s*"?|\b{{name}}=\\*"?)REAL(?![\w.])"""
            });
        }

        return (places.Count is 0) ? "(?!)" : string.Join('|', places).Replace("REAL", real, StringComparison.Ordinal);
    }
}
