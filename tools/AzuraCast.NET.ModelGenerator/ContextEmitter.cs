using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes the generated part of the JSON context: the registration of every generated type and the type-info properties of the request types.
/// </summary>
internal static partial class ContextEmitter
{
    /// <summary>
    /// The folder and namespace of the serialisation types, the JSON context among them.
    /// </summary>
    internal const string ContextFolder = "Serialization";
    private const string ContextName = "AzuraCastJsonContext";

    /// <summary>
    /// The name of the type-info property of a type of the context: a generated type keeps its name, and a collection, a dictionary or a built-in type gets its words joined (<c language="text">IReadOnlyList&lt;AzuraCastStation&gt;</c> becomes <c language="text">IReadOnlyListAzuraCastStation</c>, <c language="text">long?</c> becomes <c language="text">NullableInt64</c>).
    /// A registration names its property itself, so the descriptions do not depend on the naming of the source generator for generic types.
    /// </summary>
    public static string TypeInfoName(string typeName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);

        List<string> words = [];
        foreach (Match match in TypeWord.Matches(typeName))
        {
            words.Add(match.Value);
        }

        StringBuilder builder = new();
        for (int index = 0; index < words.Count; index++)
        {
            string word = words[index];
            if (string.Equals(word, "?", StringComparison.Ordinal))
                continue;

            if (index + 1 < words.Count && string.Equals(words[index + 1], "?", StringComparison.Ordinal))
                builder.Append("Nullable");

            builder.Append(NameConverter.ToClrName(word));
        }

        return builder.ToString();
    }

    /// <summary>
    /// The request records, whose type information is a static property of the context that writes only the properties that were set.
    /// </summary>
    public static IReadOnlySet<string> TrackedTypesOf(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        HashSet<string> names = [with(StringComparer.Ordinal)];
        foreach (ObjectNode node in builder.Objects.Values.Where(static node => node.IsRequest))
        {
            names.Add(node.TypeName);
        }

        return names;
    }

    /// <summary>
    /// The expression of the type information of a type: the static property for a request record, otherwise the instance property of the default context.
    /// </summary>
    public static string TypeInfoExpression(string typeName, IReadOnlySet<string> trackedTypes)
    {
        ArgumentNullException.ThrowIfNull(trackedTypes);

        return (trackedTypes.Contains(typeName))
            ? $"{ContextName}.{typeName}"
            : $"{ContextName}.Default.{TypeInfoName(typeName)}";
    }

    public static GeneratedFile Emit(ModelBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        SortedSet<string> namespaces = [with(StringComparer.Ordinal)];
        SourceWriter writer = new();
        List<ObjectNode> requests = [];

        foreach (ObjectNode node in builder.Objects.Values)
        {
            namespaces.Add(NameConverter.ToNamespace(node.Folder));
            if (node.IsRequest)
            {
                requests.Add(node);
                writer.Line($"""[JsonSerializable(typeof({node.TypeName}), TypeInfoPropertyName = "{node.TypeName}Untracked")]""");
            }
            else
            {
                writer.Line($"[JsonSerializable(typeof({node.TypeName}))]");
            }
        }

        foreach (EnumNode node in builder.Enums.Values)
        {
            namespaces.Add(NameConverter.ToNamespace(node.Folder));
            writer.Line($"[JsonSerializable(typeof({node.TypeName}))]");
        }

        EmitUnions(builder, writer, namespaces);

        foreach (string type in builder.ExtraContextTypes)
        {
            writer.Line($"""[JsonSerializable(typeof({type}), TypeInfoPropertyName = "{TypeInfoName(type)}")]""");
        }

        writer.Line($"internal sealed partial class {ContextName}");
        writer.Open();
        EmitRequestTypeInfos(writer, requests);
        writer.Close();
        string body = writer.ToString();
        namespaces.Add(NameConverter.ToNamespace(ContextFolder));
        return new GeneratedFile() { RelativePath = FileLayout.PathOf(ContextFolder, ContextName), Content = FileLayout.Wrap(body, ContextFolder, namespaces) };
    }

    private static void EmitRequestTypeInfos(SourceWriter writer, List<ObjectNode> requests)
    {
        writer.Summary("The request records, the only types whose properties are written when they were set.");
        writer.Line("private static readonly FrozenSet<Type> RequestBodyTypes = FrozenSet.ToFrozenSet<Type>");
        writer.Line("([");
        for (int index = 0; index < requests.Count; index++)
        {
            string separator = (index < requests.Count - 1) ? "," : string.Empty;

            writer.Line($"    typeof({requests[index].TypeName}){separator}");
        }

        writer.Line("]);");
        for (int index = 0; index < requests.Count; index++)
        {
            writer.Line();

            ObjectNode request = requests[index];
            writer.Summary($"""The type info of <see cref="{request.TypeName}"/>, which writes only the properties that were set.""");
            writer.Line($"public static JsonTypeInfo<{request.TypeName}> {request.TypeName}");
            writer.Line($"    => GetTrackedTypeInfo<{request.TypeName}>();");
        }
    }

    /// <summary>
    /// Registers the unions.
    /// </summary>
    private static void EmitUnions(ModelBuilder builder, SourceWriter writer, SortedSet<string> namespaces)
    {
        if (builder.Unions.Count is 0)
            return;

        foreach (UnionNode node in builder.Unions.Values)
        {
            namespaces.Add(NameConverter.ToNamespace(node.Folder));
            writer.Line($"[JsonSerializable(typeof({node.TypeName}))]");
        }
    }

    [GeneratedRegex(@"[A-Za-z0-9_]+|\?", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TypeWord { get; }
}
