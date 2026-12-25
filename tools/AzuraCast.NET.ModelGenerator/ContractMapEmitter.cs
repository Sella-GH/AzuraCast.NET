using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes the table that the contract tests read: for each generated record, the key of its source in the document and its type information in the JSON context.
/// </summary>
internal static class ContractMapEmitter
{
    /// <summary>
    /// The path of the table, relative to the folder of the library tests.
    /// </summary>
    internal const string RelativePath = "Contract/SchemaTypes.g.cs";

    public static GeneratedFile Emit(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        SourceWriter writer = new();
        writer.Line(GeneratorRules.GeneratedMarker);
        writer.Line();
        writer.Line("using System.Collections.Generic;");
        writer.Line("using System.Diagnostics.CodeAnalysis;");
        writer.Line("using System.Text.Json.Serialization.Metadata;");
        writer.Line();
        writer.Line($"using {NameConverter.ToNamespace(ContextEmitter.ContextFolder)};");
        writer.Line();
        writer.Line("namespace AzuraCast.NET.Tests.Contract;");
        writer.Line();
        writer.Summary("""The generated records and the type information of each in the JSON context, by the key of the part of the document that the record is built from (<c language="text">schema:</c>, <c language="text">request:</c>, <c language="text">request-part:</c>, <c language="text">request-inline:</c>, <c language="text">composite:</c> or <c language="text">inline:</c>).""");
        writer.Line(GeneratedSuppressions.ForContractTable());
        writer.Line("internal static class SchemaTypes");
        writer.Open();
        IReadOnlySet<string> trackedTypes = ContextEmitter.TrackedTypesOf(builder);
        writer.Line("public static IReadOnlyDictionary<string, JsonTypeInfo> Records { get; } = new Dictionary<string, JsonTypeInfo>(System.StringComparer.Ordinal)");
        writer.Open();
        List<ObjectNode> nodes = [.. builder.Objects.Values.OrderBy(static node => node.SourceKey, StringComparer.Ordinal)];
        for (int index = 0; index < nodes.Count; index++)
        {
            ObjectNode node = nodes[index];
            string separator = (index < nodes.Count - 1) ? "," : string.Empty;

            writer.Line($"[{SourceWriter.Literal(node.SourceKey)}] = {ContextEmitter.TypeInfoExpression(node.TypeName, trackedTypes)}{separator}");
        }

        writer.Unindent();
        writer.Line("};");
        writer.Close();
        return new GeneratedFile() { RelativePath = RelativePath, Content = writer.ToString() };
    }
}
