using System;
using System.Collections.Generic;
using System.Text;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// What the generator decided by a listed rule, in stable order, so a reader can check each decision.
/// </summary>
internal sealed class GeneratorReport
{
    private readonly SortedDictionary<string, SortedSet<string>> _sections = [with(StringComparer.Ordinal)];

    /// <summary>
    /// Adds a line to a section.
    /// </summary>
    public void Add(string section, string line)
    {
        if (!_sections.TryGetValue(section, out SortedSet<string>? lines))
        {
            lines = [with(StringComparer.Ordinal)];
            _sections[section] = lines;
        }

        lines.Add(line);
    }

    /// <summary>
    /// Renders the report as text.
    /// </summary>
    public string Render()
    {
        StringBuilder builder = new();
        foreach ((string title, SortedSet<string> lines) in _sections)
        {
            builder.Append(title).Append(" (").Append(lines.Count).AppendLine("):");
            foreach (string line in lines)
            {
                builder.Append("  ").AppendLine(line);
            }
        }

        return builder.ToString();
    }
}
