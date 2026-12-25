using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes the request descriptions: one static class per area folder, with one description per operation and a second one for the page of a paged list.
/// </summary>
internal static partial class OperationEmitter
{
    private const string NoContent = "AzuraCastNoContent";
    internal const string OperationsNamespace = "Operations";

    /// <summary>
    /// The name of the class of an area folder: the segments joined and <c language="text">Operations</c> appended, and <c language="text">Root</c> for the root folder.
    /// </summary>
    public static string ClassNameOf(string folder)
    {
        ArgumentNullException.ThrowIfNull(folder);

        string stem = (folder.Length is 0) ? "Root" : folder.Replace("/", string.Empty, StringComparison.Ordinal);

        return stem + "Operations";
    }

    /// <summary>
    /// Writes one file for each area folder that has operations.
    /// </summary>
    /// <param name="operations">The operations of the document.</param>
    /// <param name="folderOfType">The folder of each generated type.</param>
    /// <param name="typeInfoOf">The expression that reads the type information of a type from the JSON context.</param>
    public static IReadOnlyList<GeneratedFile> Emit(IReadOnlyList<OperationNode> operations, IReadOnlyDictionary<string, string> folderOfType, Func<string, string> typeInfoOf)
    {
        ArgumentNullException.ThrowIfNull(operations);
        ArgumentNullException.ThrowIfNull(folderOfType);
        ArgumentNullException.ThrowIfNull(typeInfoOf);

        List<GeneratedFile> files = [];
        foreach (IGrouping<string, OperationNode> area in operations.GroupBy(static operation => operation.Folder, StringComparer.Ordinal).OrderBy(static group => group.Key, StringComparer.Ordinal))
        {
            files.Add(EmitArea(area.Key, [.. area.OrderBy(static operation => operation.MemberName, StringComparer.Ordinal)], folderOfType, typeInfoOf));
        }

        return files;
    }

    private static GeneratedFile EmitArea(string folder, List<OperationNode> operations, IReadOnlyDictionary<string, string> folderOfType, Func<string, string> typeInfoOf)
    {
        string className = ClassNameOf(folder);
        SortedSet<string> namespaces = [with(StringComparer.Ordinal), NameConverter.ToNamespace(OperationsNamespace), NameConverter.ToNamespace(ContextEmitter.ContextFolder)];
        SourceWriter writer = new();
        string area = (folder.Length is 0) ? "root" : folder;

        writer.Summary($"The request descriptions of the operations of the {XmlDocText.Code(area)} area.", ["Each is data for the HTTP core and builds no request."]);
        writer.Line($"internal static class {className}");
        writer.Open();
        for (int index = 0; index < operations.Count; index++)
        {
            if (index is > 0)
                writer.Line();

            EmitOperation(writer, operations[index], namespaces, folderOfType, typeInfoOf);
        }

        writer.Close();
        string body = writer.ToString();
        return new GeneratedFile() { RelativePath = FileLayout.PathOf(folder, className), Content = FileLayout.Wrap(body, folder, namespaces) };
    }

    private static void EmitOperation(SourceWriter writer, OperationNode operation, SortedSet<string> namespaces, IReadOnlyDictionary<string, string> folderOfType, Func<string, string> typeInfoOf)
    {
        string bodyType = operation.BodyKind switch
        {
            BodyKind.Json => operation.BodyTypeName!,
            BodyKind.Multipart => "AzuraCastMultipartContent",
            BodyKind.None or _ => NoContent
        };
        string responseType = operation.ResponseKind switch
        {
            ResponseKind.Status or ResponseKind.Json => operation.ResponseTypeName!,
            ResponseKind.Text => "string",
            ResponseKind.Binary => "AzuraCastBinaryContent",
            ResponseKind.None or _ => NoContent
        };
        AddNamespaces(namespaces, bodyType, folderOfType);
        AddNamespaces(namespaces, responseType, folderOfType);

        List<string> remarks = [$"The request is {XmlDocText.Code(operation.Method + " " + XmlDocText.ToXmlText(operation.PathTemplate))}."];
        if (operation.IsPage)
            remarks.Add("The answer is one page of the list.");

        writer.Summary(operation.Summary, remarks);
        writer.Line($"public static AzuraCastTypedRequestDescription<{bodyType}, {responseType}> {operation.MemberName} {{ get; }} = new");
        writer.Line("(");
        writer.Indent();
        writer.Line($"operationId: {SourceWriter.Literal(operation.OperationId)},");
        writer.Line($"method: HttpMethod.{MethodMember(operation.Method)},");
        writer.Line($"pathTemplate: {SourceWriter.Literal(operation.PathTemplate)},");
        writer.Line($"scope: AzuraCastOperationScope.{operation.Scope},");
        writer.Line($"sendsApiKey: {BoolText(operation.SendsApiKey)},");
        EmitList(writer, "parameters: ", [.. operation.Parameters.Select(static parameter => $"new(name: {SourceWriter.Literal(parameter.Name)}, location: AzuraCastParameterLocation.{parameter.Location}, isRequired: {BoolText(parameter.IsRequired)}, type: AzuraCastParameterType.{parameter.Type})")], ",");
        writer.Line($"bodyKind: AzuraCastBodyKind.{operation.BodyKind},");
        EmitList(writer, "formParts: ", [.. operation.FormParts.Select(static part => $"new(name: {SourceWriter.Literal(part.Name)}, isFile: {BoolText(part.IsFile)}, isRequired: {BoolText(part.IsRequired)})")], ",");
        string bodyTypeInfo = (operation.BodyKind is BodyKind.Json) ? typeInfoOf(operation.BodyTypeName!) : "null";

        writer.Line($"bodyTypeInfo: {bodyTypeInfo},");
        writer.Line($"responseKind: AzuraCastResponseKind.{operation.ResponseKind},");
        string responseTypeInfo = (operation.ResponseKind is ResponseKind.Json or ResponseKind.Status)
            ? typeInfoOf(operation.ResponseTypeName!)
            : "null";

        writer.Line($"responseTypeInfo: {responseTypeInfo}");
        writer.Unindent();
        writer.Line(");");
    }

    /// <summary>
    /// Writes a collection expression: on one line for at most one item, otherwise one item per line.
    /// </summary>
    private static void EmitList(SourceWriter writer, string prefix, IReadOnlyList<string> items, string suffix)
    {
        if (items.Count is <= 1)
        {
            string item = (items.Count is 0) ? string.Empty : items[0];

            writer.Line($"{prefix}[{item}]{suffix}");
            return;
        }

        writer.Line(prefix.TrimEnd());
        writer.Line("[");
        writer.Indent();
        for (int index = 0; index < items.Count; index++)
        {
            string separator = (index < items.Count - 1) ? "," : string.Empty;

            writer.Line(items[index] + separator);
        }

        writer.Unindent();
        writer.Line("]" + suffix);
    }

    private static void AddNamespaces(SortedSet<string> namespaces, string typeName, IReadOnlyDictionary<string, string> folderOfType)
    {
        foreach (Match match in IdentifierExpression.Matches(typeName))
        {
            if (folderOfType.TryGetValue(match.Value, out string? folder))
                namespaces.Add(NameConverter.ToNamespace(folder));
        }
    }

    private static string MethodMember(string method)
    {
        return method switch
        {
            "GET" => "Get",
            "POST" => "Post",
            "PUT" => "Put",
            "PATCH" => "Patch",
            "DELETE" => "Delete",
            "HEAD" => "Head",
            "OPTIONS" => "Options",
            _ => throw new InvalidOperationException($"The method {method} has no member of HttpMethod.")
        };
    }

    private static string BoolText(bool value)
        => (value) ? "true" : "false";

    [GeneratedRegex("[A-Za-z0-9_]+", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IdentifierExpression { get; }
}
