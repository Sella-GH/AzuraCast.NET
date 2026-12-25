using System;
using System.Collections.Generic;
using System.Text;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Writes the properties of an exception behind the text that the framework gives for it, one line for each value, for <see cref="System.Exception.ToString()"/>.
/// </summary>
/// <remarks>
/// A value can hold text of the server, so it never starts a line of its own: every run of whitespace and control characters in it becomes one space, and it is cut to <see cref="MaxValueLength"/>.
/// </remarks>
internal static class AzuraCastExceptionText
{
    /// <summary>
    /// The most UTF-16 code units of one value, the same as of a server's text in a message.
    /// </summary>
    internal const int MaxValueLength = AzuraCastText.MaxMessageLength;

    /// <summary>
    /// Appends each property that has a value as a line of its own, in the form <c language="text">name: value</c>.
    /// </summary>
    /// <param name="text">The text so far.</param>
    /// <param name="properties">The names and the values, already formatted for the invariant culture, where a value that is <see langword="null"/> or blank leaves its line out.</param>
    /// <returns>The text with the lines.</returns>
    public static string Append(string text, params ReadOnlySpan<(string Name, string? Value)> properties)
    {
        ArgumentNullException.ThrowIfNull(text);

        StringBuilder builder = new(text);
        foreach ((string name, string? value) in properties)
        {
            AppendLine(builder, name, value);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Appends each entry of a collection as a line of its own, in the form <c language="text">name[key]: value</c>.
    /// </summary>
    /// <param name="text">The text so far.</param>
    /// <param name="name">The name of the property that holds the collection.</param>
    /// <param name="entries">The keys and the values, where a value that is blank leaves its line out.</param>
    /// <returns>The text with the lines.</returns>
    public static string AppendEntries(string text, string name, IReadOnlyList<KeyValuePair<string, string>> entries)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(entries);

        StringBuilder builder = new(text);
        foreach ((string key, string value) in entries)
        {
            AppendLine(builder, $"{name}[{key}]", value);
        }

        return builder.ToString();
    }

    private static void AppendLine(StringBuilder builder, string name, string? value)
    {
        string shown = (value is null) ? string.Empty : Neutralise(value);
        if (shown.Length is not 0)
            builder.AppendLine().Append(Neutralise(name)).Append(": ").Append(shown);
    }

    private static string Neutralise(string value)
    {
        // A terminal obeys control characters that are no whitespace too, so each of them becomes a space before the runs are collapsed.
        string spaced = string.Create(value.Length, value, static (characters, source) =>
        {
            for (int index = 0; index < characters.Length; index++)
            {
                characters[index] = (char.IsControl(source[index])) ? ' ' : source[index];
            }
        });

        return AzuraCastText.CollapseWhitespace(spaced, MaxValueLength);
    }
}
