using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes a union as a C# 15 <c language="csharp">union</c> declaration, which net10.0 compiles with the two polyfilled types of the library project.
/// </summary>
internal static class UnionEmitter
{
    public static GeneratedFile Emit(UnionNode node, IReadOnlyDictionary<string, string> folderOfType)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(folderOfType);

        List<string> remarks = [];
        foreach (UnionCase unionCase in node.Cases)
        {
            remarks.Add($"The case {XmlDocText.SeeCref(unionCase.TypeName)} is read from {KindText(unionCase.Kind)}.");
            SplitText description = XmlDocText.ToSentences(string.Join(' ', new[] { unionCase.Description, unionCase.Direction ?? DirectionOf(node) }.OfType<string>()));
            remarks.Add(description.Summary);
            remarks.AddRange(description.Remarks);
        }

        SourceWriter writer = new();
        writer.Summary(node.Description, remarks);
        if (GeneratedSuppressions.ForTypeName(node.TypeName, "a union") is { } typeSuppression)
            writer.Line(typeSuppression);

        writer.Line(GeneratedSuppressions.ForUnion());
        writer.Line($"public readonly union {node.TypeName}({string.Join(", ", node.Cases.Select(static unionCase => unionCase.TypeName))});");
        return new GeneratedFile() { RelativePath = FileLayout.PathOf(node.Folder, node.TypeName), Content = FileLayout.Wrap(writer.ToString(), node.Folder, RecordEmitter.NamespacesOf(node.Dependencies, folderOfType)) };
    }

    /// <summary>
    /// The text that says when AzuraCast sends a case that the document does not mark, from the use of its union.
    /// </summary>
    private static string DirectionOf(UnionNode node)
    {
        return node switch
        {
            { IsSent: true, IsAccepted: true } => "AzuraCast sends and accepts this case.",
            { IsAccepted: true } => "AzuraCast accepts this case in a request.",
            _ => "AzuraCast sends this case in a response."
        };
    }

    private static string KindText(JsonTokenKind kind)
    {
        return kind switch
        {
            JsonTokenKind.Boolean => "a JSON true or false",
            JsonTokenKind.Number => "a JSON number",
            JsonTokenKind.String => "a JSON string",
            JsonTokenKind.Array => "a JSON array",
            JsonTokenKind.Object => "a JSON object",
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown kind of JSON token.")
        };
    }
}
