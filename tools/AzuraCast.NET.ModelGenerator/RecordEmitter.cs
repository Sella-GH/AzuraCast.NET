using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes a response record or a request record.
/// </summary>
internal static class RecordEmitter
{
    internal const string InterfaceName = "IAzuraCastRequestBody";
    internal const string PropertySetName = "RequestPropertySet";
    private const string TrackerField = "_setProperties";

    /// <summary>
    /// The number of statements that MA0051 allows in a method.
    /// </summary>
    private const int MaxStatements = 40;

    public static GeneratedFile Emit(ObjectNode node, IReadOnlyDictionary<string, string> folderOfType)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(folderOfType);

        bool isPolymorphicBase = node.DerivedTypes.Count is > 0;
        SourceWriter writer = new();
        writer.Summary(node.Description);
        if (isPolymorphicBase)
            EmitPolymorphism(writer, node);

        if (GeneratedSuppressions.ForTypeName(node.TypeName, "a plain record") is { } typeSuppression)
            writer.Line(typeSuppression);

        string modifiers = ModifiersOf(node);
        string baseList = node switch
        {
            { BaseTypeName: { } baseName } => " : " + baseName,
            { IsRequest: true } => " : " + InterfaceName,
            _ => string.Empty
        };

        bool isDerivedWithoutMembers = node.Properties.Count is 0 && (!node.IsRequest || node.BaseTypeName is not null);
        if (isDerivedWithoutMembers)
        {
            writer.Line($"{modifiers} {node.TypeName}{baseList};");
            return ToFile(node, writer, folderOfType);
        }

        writer.Line($"{modifiers} {node.TypeName}{baseList}");

        writer.Open();

        bool tracksProperties = node.IsRequest && node.Properties.Count is > 0;
        if (tracksProperties)
        {
            writer.Line($"private {PropertySetName} {TrackerField};");
            writer.Line();
        }

        for (int index = 0; index < node.Properties.Count; index++)
        {
            if (index is > 0)
                writer.Line();

            EmitProperty(writer, node, node.Properties[index], index);
        }

        if (node.IsRequest)
            EmitTracking(writer, node, isPolymorphicBase);

        if (node.Properties.Any(static property => property.IsSecret))
            EmitPrintMembers(writer, node, isPolymorphicBase);

        writer.Close();

        return ToFile(node, writer, folderOfType);
    }

    /// <summary>
    /// A request base is abstract, because only its derived types are sent.
    /// A response base stays concrete, so that a type the library does not know is read as the base, and every other record is sealed.
    /// </summary>
    private static string ModifiersOf(ObjectNode node)
    {
        return node switch
        {
            { DerivedTypes.Count: > 0, IsRequest: true } => "public abstract record class",
            { DerivedTypes.Count: > 0 } => "public record class",
            _ => "public sealed record class"
        };
    }

    private static void EmitPolymorphism(SourceWriter writer, ObjectNode node)
    {
        writer.Line($"[JsonPolymorphic(TypeDiscriminatorPropertyName = {SourceWriter.Literal(node.DiscriminatorProperty!)}, IgnoreUnrecognizedTypeDiscriminators = true)]");
        foreach (DerivedType derived in node.DerivedTypes)
        {
            writer.Line($"[JsonDerivedType(typeof({derived.TypeName}), {SourceWriter.Literal(derived.WireValue)})]");
        }
    }

    private static GeneratedFile ToFile(ObjectNode node, SourceWriter writer, IReadOnlyDictionary<string, string> folderOfType)
        => new() { RelativePath = FileLayout.PathOf(node.Folder, node.TypeName), Content = FileLayout.Wrap(writer.ToString(), node.Folder, NamespacesOf(node.Dependencies, folderOfType)) };

    /// <summary>
    /// The namespaces of the generated types among the dependencies of a type.
    /// </summary>
    internal static IReadOnlySet<string> NamespacesOf(IReadOnlySet<string> dependencies, IReadOnlyDictionary<string, string> folderOfType)
    {
        SortedSet<string> namespaces = [with(StringComparer.Ordinal)];
        foreach (string dependency in dependencies)
        {
            if (folderOfType.TryGetValue(dependency, out string? folder))
                namespaces.Add(NameConverter.ToNamespace(folder));
        }

        return namespaces;
    }

    private static void EmitProperty(SourceWriter writer, ObjectNode node, PropertyNode property, int index)
    {
        writer.Summary(property.Description);
        if (property.Example is not null)
            writer.Line($"/// <example>{property.Example}</example>");

        if (!string.Equals(JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name), property.WireName, StringComparison.Ordinal))
            writer.Line($"[JsonPropertyName({SourceWriter.Literal(property.WireName)})]");

        if (property.Converter is not null)
            writer.Line($"[JsonConverter(typeof({property.Converter}))]");

        if (GeneratedSuppressions.ForProperty(property) is { } suppression)
            writer.Line(suppression);

        if (node.IsRequest)
        {
            EmitDeclaration(writer, property, string.Empty);
            writer.Open();
            writer.Line("get;");
            writer.Line("init");
            writer.Open();
            writer.Line("field = value;");
            writer.Line($"{TrackerField}.Mark({index.ToString(CultureInfo.InvariantCulture)});");
            writer.Close();
            writer.Close();
        }
        else if (property.Initializer is null)
        {
            EmitDeclaration(writer, property, " { get; init; }");
        }
        else
        {
            // The .NET 10 source generator sets every init-only property in its object initialiser and passes null for one the JSON leaves out, which would overwrite the default.
            EmitDeclaration(writer, property, string.Empty);
            writer.Open();
            writer.Line("get;");
            writer.Line($"init => field = value ?? {property.Initializer};");
            writer.Unindent();
            writer.Line($"}} = {property.Initializer};");
        }
    }

    /// <summary>
    /// Writes the declaration of a property up to its accessors.
    /// </summary>
    private static void EmitDeclaration(SourceWriter writer, PropertyNode property, string accessors)
    {
        string nullableMark = (property.IsNullable) ? "?" : string.Empty;

        string hides = (property.HidesBase) ? " new" : string.Empty;

        string required = (property.IsRequiredMember) ? " required" : string.Empty;

        writer.Line($"public{hides}{required} {property.TypeName}{nullableMark} {property.Name}{accessors}");
    }

    /// <summary>
    /// Writes the members of the text of a record that holds a secret, in the form that the compiler gives them and without the secret ones.
    /// </summary>
    private static void EmitPrintMembers(SourceWriter writer, ObjectNode node, bool isPolymorphicBase)
    {
        bool isDerived = node.BaseTypeName is not null;
        PropertyNode[] shown = [.. node.Properties.Where(static property => !property.IsSecret)];

        writer.Line();
        if (shown.Length is 0 && !isDerived && !isPolymorphicBase)
        {
            foreach (string attribute in GeneratedSuppressions.ForEmptyPrintMembers())
            {
                writer.Line(attribute);
            }

            writer.Line("private bool PrintMembers(StringBuilder builder)");
            writer.Line("    => false;");
            return;
        }

        // A statement for each property and the return, and for a protected method the check of the builder and the call of the base.
        bool isProtected = isDerived || isPolymorphicBase;
        int statements = shown.Length + 1 + ((isProtected) ? 1 : 0) + ((isDerived) ? 1 : 0);
        EmitPrintMembersDeclaration(writer, isDerived, isPolymorphicBase, statements is > MaxStatements);
        writer.Open();
        if (isProtected)
        {
            writer.Line("ArgumentNullException.ThrowIfNull(builder);");
            writer.Line();
        }

        if (isDerived && shown.Length is 0)
        {
            writer.Line("return base.PrintMembers(builder);");
            writer.Close();
            return;
        }

        if (isDerived)
        {
            writer.Line("if (base.PrintMembers(builder))");
            writer.Line("""    builder.Append(", ");""");
            writer.Line();
        }

        for (int index = 0; index < shown.Length; index++)
        {
            string separator = (index is 0) ? string.Empty : ", ";

            string name = shown[index].Name;

            writer.Line($$"""builder.Append(CultureInfo.CurrentCulture, $"{{separator}}{{name}} = {{{name}}}");""");
        }

        writer.Line((shown.Length is 0) ? "return false;" : "return true;");
        writer.Close();
    }

    private static void EmitPrintMembersDeclaration(SourceWriter writer, bool isDerived, bool isPolymorphicBase, bool isLong)
    {
        if (isPolymorphicBase && !isDerived)
        {
            writer.Summary("Writes the members of the record into its text.");
            writer.Line("""/// <param name="builder">The text that the members are appended to.</param>""");
            writer.Line("""/// <returns><see langword="true"/> when a member was written.</returns>""");
        }
        else if (isDerived)
        {
            writer.Line("/// <inheritdoc/>");
        }

        if (isLong)
            writer.Line(GeneratedSuppressions.ForLongPrintMembers());

        string modifiers = (isDerived, isPolymorphicBase) switch
        {
            (true, _) => "protected override",
            (false, true) => "protected virtual",
            _ => "private"
        };

        writer.Line($"{modifiers} bool PrintMembers(StringBuilder builder)");
    }

    private static void EmitTracking(SourceWriter writer, ObjectNode node, bool isPolymorphicBase)
    {
        bool isDerived = node.BaseTypeName is not null;
        if (node.Properties.Count is 0 && isDerived)
            return;

        writer.Line();
        if (isDerived)
        {
            writer.Line("/// <inheritdoc/>");
            writer.Line("private protected override bool IsPropertySetCore(string jsonPropertyName)");
        }
        else if (isPolymorphicBase)
        {
            writer.Line($"bool {InterfaceName}.IsPropertySet(string jsonPropertyName)");
            writer.Line("    => IsPropertySetCore(jsonPropertyName);");
            writer.Line();
            writer.Summary("Tells whether the property of the JSON name was set, for the contract of the JSON context.");
            writer.Line("""/// <param name="jsonPropertyName">The name of the property in the JSON.</param>""");
            writer.Line("""/// <returns><see langword="true"/> when the property is written.</returns>""");
            writer.Line("private protected virtual bool IsPropertySetCore(string jsonPropertyName)");
        }
        else
        {
            writer.Line($"bool {InterfaceName}.IsPropertySet(string jsonPropertyName)");
        }

        writer.Line("    => jsonPropertyName switch");
        writer.Line("    {");
        for (int index = 0; index < node.Properties.Count; index++)
        {
            writer.Line($"        {SourceWriter.Literal(node.Properties[index].WireName)} => {TrackerField}.IsMarked({index.ToString(CultureInfo.InvariantCulture)}),");
        }

        string fallback = (isDerived) ? "        _ => base.IsPropertySetCore(jsonPropertyName)" : "        _ => true";

        writer.Line(fallback);
        writer.Line("    };");
    }
}
