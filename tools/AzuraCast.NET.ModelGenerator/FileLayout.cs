using System;
using System.Collections.Generic;
using System.Linq;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The header, the using directives and the namespace of a generated file.
/// </summary>
internal static class FileLayout
{
    private const string JsonNamespace = "System.Text.Json";

    /// <summary>
    /// Wraps the body of a file: the marker line, the using directives that the body and the referenced types need, and the file-scoped namespace.
    /// </summary>
    /// <param name="body">The declarations of the file.</param>
    /// <param name="folder">The folder of the file, relative to the library project.</param>
    /// <param name="referencedNamespaces">The namespaces of other generated types the body names.</param>
    public static string Wrap(string body, string folder, IEnumerable<string> referencedNamespaces)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(folder);
        ArgumentNullException.ThrowIfNull(referencedNamespaces);

        string ownNamespace = NameConverter.ToNamespace(folder);
        SortedSet<string> system = [with(StringComparer.Ordinal)];
        SortedSet<string> other = [with(StringComparer.Ordinal)];
        AddImplicitUsings(body, system, other);
        other.UnionWith(referencedNamespaces.Where(referenced => !IsVisibleFrom(ownNamespace, referenced)));

        SourceWriter writer = new();
        writer.Line(GeneratorRules.GeneratedMarker);
        writer.Line();
        foreach (string name in system)
        {
            writer.Line($"using {name};");
        }

        if (system.Count is > 0 && other.Count is > 0)
            writer.Line();

        foreach (string name in other)
        {
            writer.Line($"using {name};");
        }

        if (system.Count is > 0 || other.Count is > 0)
            writer.Line();

        bool namesReservedWord = ownNamespace.Split('.').Contains("Public", StringComparer.Ordinal);
        if (namesReservedWord)
            writer.Line($"#pragma warning disable CA1716 // Public is the name of the area in the API's own tags ({GeneratedSuppressions.Date}).");

        writer.Line($"namespace {ownNamespace};");
        if (namesReservedWord)
            writer.Line("#pragma warning restore CA1716");

        writer.Line();
        return writer + body;
    }

    private static bool IsVisibleFrom(string ownNamespace, string referenced)
        => string.Equals(referenced, ownNamespace, StringComparison.Ordinal) || ownNamespace.StartsWith(referenced + ".", StringComparison.Ordinal);

    private static void AddImplicitUsings(string body, SortedSet<string> system, SortedSet<string> other)
    {
        if (body.Contains(TypeResolver.DateTimeOffsetName, StringComparison.Ordinal))
            system.Add("System");

        if (body.Contains(TypeResolver.ListPrefix, StringComparison.Ordinal) || body.Contains(TypeResolver.DictionaryPrefix, StringComparison.Ordinal))
            system.Add("System.Collections.Generic");

        if (body.Contains("HttpMethod.", StringComparison.Ordinal))
            system.Add("System.Net.Http");

        if (body.Contains("StringBuilder ", StringComparison.Ordinal))
            system.Add("System.Text");

        if (body.Contains("CultureInfo.", StringComparison.Ordinal))
            system.Add("System.Globalization");

        if (body.Contains("ArgumentNullException.", StringComparison.Ordinal))
            system.Add("System");

        if (body.Contains(TypeResolver.JsonElementName, StringComparison.Ordinal))
            system.Add(JsonNamespace);

        if (body.Contains("[SuppressMessage(", StringComparison.Ordinal))
            system.Add("System.Diagnostics.CodeAnalysis");

        if (body.Contains("FrozenSet<Type>", StringComparison.Ordinal))
        {
            system.Add("System");
            system.Add("System.Collections.Frozen");
        }

        if (body.Contains("StringComparer.", StringComparison.Ordinal))
            system.Add("System");

        if (body.Contains("[Json", StringComparison.Ordinal))
            system.Add("System.Text.Json.Serialization");

        if (body.Contains("JsonTypeInfo<", StringComparison.Ordinal))
            system.Add("System.Text.Json.Serialization.Metadata");

        string[] serialization = [TypeResolver.UnixSecondsConverterName, TypeResolver.PhpEmptyArrayObjectConverterName, TypeResolver.PhpEmptyArrayDictionaryConverterName, TypeResolver.LenientEnumConverterName, TypeResolver.LenientEnumListConverterName, TypeResolver.LenientStringConverterName, TypeResolver.LenientStringListConverterName, TypeResolver.LenientBooleanConverterName, RecordEmitter.InterfaceName, RecordEmitter.PropertySetName];
        if (!serialization.Any(name => body.Contains(name, StringComparison.Ordinal)))
            return;

        other.Add(NameConverter.ToNamespace(ContextEmitter.ContextFolder));
    }

    /// <summary>
    /// The path of a type's file, relative to the library project.
    /// </summary>
    public static string PathOf(string folder, string typeName)
        => (folder.Length is 0) ? typeName + ".g.cs" : $"{folder}/{typeName}.g.cs";
}
