using System;
using System.Collections.Generic;
using System.Globalization;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes an enum with the wire name of each member.
/// </summary>
internal static class EnumEmitter
{
    /// <summary>
    /// Writes the file of an enum.
    /// </summary>
    /// <param name="node">The enum.</param>
    /// <param name="texts">The curated summaries, which hold an entry for every member of the enum and for the enum itself when the document gives no description.</param>
    public static GeneratedFile Emit(EnumNode node, IReadOnlyDictionary<string, string> texts)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(texts);

        SourceWriter writer = new();
        writer.Summary(node.Description ?? texts[node.TypeName]);
        if (node.IsInteger)
            writer.Line($"[JsonConverter(typeof(JsonNumberEnumConverter<{node.TypeName}>))]");

        if (GeneratedSuppressions.ForEnum(node) is { } suppression)
            writer.Line(suppression);

        if (GeneratedSuppressions.ForTypeName(node.TypeName, "an enum") is { } typeSuppression)
            writer.Line(typeSuppression);

        writer.Line($"public enum {node.TypeName}");
        writer.Open();
        for (int index = 0; index < node.Members.Count; index++)
        {
            EnumMember member = node.Members[index];
            if (index is > 0)
                writer.Line();

            writer.Summary(texts[EnumTexts.KeyOf(node.TypeName, member.WireValue)]);
            if (!node.IsInteger && !string.Equals(member.Name, member.WireValue, StringComparison.Ordinal))
                writer.Line($"[JsonStringEnumMemberName({SourceWriter.Literal(member.WireValue)})]");

            string value = (member.IntegerValue is { } number)
                ? " = " + number.ToString(CultureInfo.InvariantCulture)
                : string.Empty;

            string separator = (index < node.Members.Count - 1) ? "," : string.Empty;

            writer.Line(member.Name + value + separator);
        }

        writer.Close();
        return new GeneratedFile() { RelativePath = FileLayout.PathOf(node.Folder, node.TypeName), Content = FileLayout.Wrap(writer.ToString(), node.Folder, []) };
    }
}
