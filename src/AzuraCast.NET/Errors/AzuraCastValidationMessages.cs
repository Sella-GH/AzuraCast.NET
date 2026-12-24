using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Reads the field messages that AzuraCast writes into the message of a validation error.
/// </summary>
/// <remarks>
/// AzuraCast writes one block per field: an unindented line that holds only a property path and a colon, such as <c language="text">Object(App\Entity\Station).name:</c>, followed by indented lines such as <c language="text">This value should not be blank. (code c1051bb4-d103-4f74-8988-acbcafc7fdc3)</c>.
/// </remarks>
internal static class AzuraCastValidationMessages
{
    private const string CodeSuffixStart = " (code ";
    private const string ObjectPrefix = "Object(";

    /// <summary>
    /// Reads the field messages and drops the code suffix of each.
    /// </summary>
    /// <param name="message">The server's message.</param>
    /// <returns>The messages keyed by the field's name, or an empty dictionary when the text holds no field block.</returns>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Parse(string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        Dictionary<string, List<string>> collected = [with(StringComparer.Ordinal)];
        string? field = null;
        foreach (string rawLine in message.Split('\n'))
        {
            string line = rawLine.TrimEnd();
            if (line.Length is 0)
                continue;

            if (!char.IsWhiteSpace(line[0]))
            {
                field = ReadField(line);
                continue;
            }

            if (field is null)
                continue;

            if (!collected.TryGetValue(field, out List<string>? messages))
            {
                messages = [];
                collected.Add(field, messages);
            }

            messages.Add(DropCodeSuffix(line.Trim()));
        }

        if (collected.Count is 0)
            return ReadOnlyDictionary<string, IReadOnlyList<string>>.Empty;

        Dictionary<string, IReadOnlyList<string>> result = [with(collected.Count, StringComparer.Ordinal)];
        foreach (KeyValuePair<string, List<string>> entry in collected)
        {
            result.Add(entry.Key, entry.Value);
        }

        return result;
    }

    private static string? ReadField(string line)
    {
        if (line[^1] is not ':')
            return null;

        string path = line[..^1];
        if (path.StartsWith(ObjectPrefix, StringComparison.Ordinal))
        {
            int objectEnd = path.IndexOf(").", StringComparison.Ordinal);
            path = (objectEnd is < 0) ? string.Empty : path[(objectEnd + 2)..];
        }

        return (IsPropertyPath(path)) ? path : null;
    }

    private static bool IsPropertyPath(string path)
    {
        if (path.Length is 0)
            return false;

        foreach (char character in path)
        {
            if (!(char.IsAsciiLetterOrDigit(character) || character is '_' or '.' or '[' or ']' or '-'))
                return false;
        }

        return true;
    }

    private static string DropCodeSuffix(string text)
    {
        int start = text.LastIndexOf(CodeSuffixStart, StringComparison.Ordinal);
        return (start is >= 0 && text[^1] is ')') ? text[..start] : text;
    }
}
