using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// The capture language of the operations list: a name in braces in a path stands for a value that an earlier answer held.
/// </summary>
internal static class CaptureLanguage
{
    /// <summary>
    /// Replaces each name in braces by the value that an earlier operation captured, or by its fixed value when <paramref name="canonical"/> has one.
    /// </summary>
    internal static string? ResolvePath(string path, IReadOnlyDictionary<string, string> captured, IReadOnlyDictionary<string, string>? canonical = null)
    {
        string result = path;
        foreach (KeyValuePair<string, string> value in captured)
        {
            string shown = canonical?.GetValueOrDefault(value.Key) ?? value.Value;
            result = result.Replace("{" + value.Key + "}", Uri.EscapeDataString(shown), StringComparison.Ordinal);
        }

        return (result.Contains('{', StringComparison.Ordinal)) ? null : result;
    }

    /// <summary>
    /// Replaces each name in braces in the text of a request body by the value that an earlier operation captured, and leaves an unknown name as it is.
    /// </summary>
    internal static string ResolveBody(string body, IReadOnlyDictionary<string, string>? captured)
    {
        if (captured is null)
            return body;

        string result = body;
        foreach (KeyValuePair<string, string> value in captured)
        {
            result = result.Replace("{" + value.Key + "}", value.Value, StringComparison.Ordinal);
        }

        return result;
    }

    /// <summary>
    /// Finds a value of an answer by its place, the properties and array indices (a negative one counts from the end) separated by dots, an array element by a property value as [name=value], with the suffix #last for the part of a link after its last slash, or the suffix ~ and a regular expression for its first group in the text of the value.
    /// </summary>
    internal static string? FindValue(in JsonElement root, string place)
    {
        int tilde = place.IndexOf('~', StringComparison.Ordinal);
        if (tilde is >= 0)
        {
            string? text = FindValue(in root, place[..tilde]);
            return (text is not null && Regex.Match(text, place[(tilde + 1)..], RegexOptions.None, TimeSpan.FromSeconds(1)) is { Success: true } match)
                ? match.Groups[1].Value
                : null;
        }

        const string LastSuffix = "#last";
        bool wantsLast = place.EndsWith(LastSuffix, StringComparison.Ordinal);
        JsonElement current = root;
        string path = (wantsLast) ? place[..^LastSuffix.Length] : place;

        foreach (string segment in SplitPlace(path))
        {
            if (TrySelect(in current, segment, out JsonElement selected))
            {
                current = selected;
            }
            else
            {
                return null;
            }
        }

        string? value = current.ValueKind switch
        {
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.String or JsonValueKind.Number or JsonValueKind.Null or _ => GetText(in current)
        };

        return (wantsLast && value is not null)
            ? value[(value.LastIndexOf('/', StringComparison.Ordinal) + 1)..]
            : value;
    }

    private static List<string> SplitPlace(string place)
    {
        List<string> segments = [];
        int start = 0;
        int depth = 0;
        for (int index = 0; index < place.Length; index++)
        {
            char character = place[index];
            if (character is '[')
            {
                depth++;
            }
            else if (character is ']')
            {
                depth--;
            }
            else if (character is '.' && depth is 0)
            {
                segments.Add(place[start..index]);
                start = index + 1;
            }
        }

        segments.Add(place[start..]);
        return segments;
    }

    private static bool TrySelect(in JsonElement current, string segment, out JsonElement selected)
    {
        selected = default;
        int equals = segment.IndexOf('=', StringComparison.Ordinal);
        if (current.ValueKind is JsonValueKind.Array && segment.Length is > 2 && segment[0] is '[' && segment[^1] is ']' && equals is > 1)
        {
            string name = segment[1..equals];
            string wanted = segment[(equals + 1)..^1];
            foreach (JsonElement item in current.EnumerateArray())
            {
                if (item.ValueKind is JsonValueKind.Object && item.TryGetProperty(name, out JsonElement property) && string.Equals(GetText(in property), wanted, StringComparison.Ordinal))
                {
                    selected = item;
                    return true;
                }
            }

            return false;
        }

        if (current.ValueKind is JsonValueKind.Array && int.TryParse(segment, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int index))
        {
            int length = current.GetArrayLength();
            int position = (index is < 0) ? length + index : index;

            if (position is < 0 || position >= length)
                return false;

            selected = current[position];
            return true;
        }

        return current.ValueKind is JsonValueKind.Object && current.TryGetProperty(segment, out selected);
    }

    private static string? GetText(in JsonElement element)
        => element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.GetRawText(),
            JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Array or JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null or _ => null
        };
}
