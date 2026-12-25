using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Turns a patched OpenAPI document into the response records, request records, enums, the generated part of the JSON context and the request descriptions of the operations.
/// </summary>
internal static class GeneratorPipeline
{
    /// <summary>
    /// Generates everything from a patched document.
    /// </summary>
    /// <param name="document">The patched document.</param>
    /// <param name="redirectsToBinary">The operations typed as a binary answer because the server redirects, or <see langword="null"/> for <see cref="GeneratorRules.RedirectsToBinary"/>.</param>
    /// <param name="enumTexts">The summaries of the enums and their members, or <see langword="null"/> for <see cref="EnumTexts.All"/>.</param>
    public static GenerationResult Generate(OpenApiDocument document, IReadOnlyDictionary<string, string>? redirectsToBinary = null, IReadOnlyDictionary<string, string>? enumTexts = null)
    {
        ArgumentNullException.ThrowIfNull(document);

        redirectsToBinary ??= GeneratorRules.RedirectsToBinary;
        enumTexts ??= EnumTexts.All;
        GeneratorReport report = new();
        ModelBuilder builder = new(document, report);
        AreaPlanner planner = new(builder, report);
        OperationDescriber describer = new(document, builder, report, redirectsToBinary);
        List<OperationNode> operations = CollectUsage(document, builder, planner, describer, report);
        EnsureRedirectsExist(operations, redirectsToBinary);
        builder.BuildLeftovers();
        EnsureSecretsDecided(builder.UndecidedSecrets);
        EnsureEnumTexts(builder.Enums.Values, enumTexts);
        planner.Assign();
        foreach (string defect in describer.Defects)
        {
            report.Add("Operations that a request description cannot type correctly (must be empty)", defect);
        }

        return new GenerationResult() { Files = EmitFiles(builder, operations, enumTexts), ContractMap = ContractMapEmitter.Emit(builder), Report = report, Operations = operations, Defects = describer.Defects };
    }

    private static List<OperationNode> CollectUsage(OpenApiDocument document, ModelBuilder builder, AreaPlanner planner, OperationDescriber describer, GeneratorReport report)
    {
        List<OperationNode> operations = [];
        HashSet<string> operationIds = [with(StringComparer.Ordinal)];
        List<string> paths = [.. document.Paths.Keys];
        paths.Sort(StringComparer.Ordinal);
        foreach (string path in paths)
        {
            IOpenApiPathItem item = document.Paths[path];
            List<HttpMethod> methods = (item.Operations is null) ? [] : [.. item.Operations.Keys];

            methods.Sort(static (left, right) => string.CompareOrdinal(left.Method, right.Method));
            foreach (HttpMethod method in methods)
            {
                OpenApiOperation operation = item.Operations![method];
                string tag = TagOf(operation, path, method);
                string folder = FolderOf(tag, path, method);
                string operationId = operation.OperationId ?? throw new InvalidOperationException($"{method.Method} {path} has no operation ID.");

                if (operation.Responses is not null)
                {
                    foreach ((string code, IOpenApiResponse response) in operation.Responses)
                    {
                        IOpenApiSchema? schema = MediaTypes.JsonSchemaOf(response.Content);
                        // No description types the body of an error, so an inline one needs no name.
                        if (schema is not null && (code[0] is '2' || schema is OpenApiSchemaReference))
                            planner.AddUsage(folder, builder.ResolveResponseRoot(schema, operationId).Dependencies);
                    }
                }

                IOpenApiSchema? body = MediaTypes.JsonSchemaOf(operation.RequestBody?.Content);
                RootType? request = (body is null) ? null : builder.BuildRequestRoot(operationId, method.Method, body);

                if (request is not null)
                {
                    planner.AddUsage(folder, request.Dependencies);
                }
                else if (operation.RequestBody?.Content is { } content && body is null && HasOnlyOtherMediaTypes(content))
                {
                    report.Add("Request bodies not generated", $"{operationId}: the body is {string.Join(", ", content.Keys)}, not JSON");
                }

                planner.AddUsage(folder, (operation.Parameters ?? []).Concat(item.Parameters ?? []).Select(parameter => builder.ResolveParameterEnum(parameter.Schema)).OfType<string>());

                if (!operationIds.Add(operationId))
                    throw new InvalidOperationException($"The operation ID {operationId} is used twice.");

                OperationNode described = describer.Describe(path, method, item, operation, tag, folder, request);
                operations.AddRange(PagedOperations.Expand(operation, described, builder));
            }
        }

        EnsureUniqueMembers(operations);
        return operations;
    }

    private static void EnsureRedirectsExist(List<OperationNode> operations, IReadOnlyDictionary<string, string> redirectsToBinary)
    {
        string[] missing = [.. redirectsToBinary.Keys.Where(id => !operations.Exists(operation => string.Equals(operation.OperationId, id, StringComparison.Ordinal))).Order(StringComparer.Ordinal)];
        if (missing.Length is > 0)
            throw new InvalidOperationException("GeneratorRules.RedirectsToBinary lists operations that the document does not have: " + string.Join(", ", missing) + ". Remove the entries.");
    }

    /// <summary>
    /// Stops the generator while a property that looks like a secret has no decision, so that a new one is never written without it.
    /// </summary>
    private static void EnsureSecretsDecided(IReadOnlySet<string> undecided)
    {
        if (undecided.Count is 0)
            return;

        throw new InvalidOperationException($"These properties look like a secret and have no decision, each named as schema and property: {string.Join(", ", undecided)}. Add each to SecretProperties.Secrets, so that the text of a record leaves it out, or to SecretProperties.Others with the reason why it holds no secret.");
    }

    /// <summary>
    /// Stops the generator unless the texts hold a summary for every member and for every enum without a description in the document, and nothing else.
    /// </summary>
    private static void EnsureEnumTexts(IEnumerable<EnumNode> enums, IReadOnlyDictionary<string, string> enumTexts)
    {
        HashSet<string> needed = [with(StringComparer.Ordinal)];
        foreach (EnumNode node in enums)
        {
            if (node.Description is null)
                needed.Add(node.TypeName);

            foreach (EnumMember member in node.Members)
            {
                needed.Add(EnumTexts.KeyOf(node.TypeName, member.WireValue));
            }
        }

        string[] missing = [.. needed.Where(key => !enumTexts.ContainsKey(key)).Order(StringComparer.Ordinal)];
        string[] unused = [.. enumTexts.Keys.Where(key => !needed.Contains(key)).Order(StringComparer.Ordinal)];
        List<string> problems = [];
        if (missing.Length is > 0)
            problems.Add("EnumTexts.All has no summary for: " + string.Join(", ", missing) + ". Add one for each.");

        if (unused.Length is > 0)
            problems.Add("EnumTexts.All has summaries that no enum needs, for a value the document does not list or an enum the document describes: " + string.Join(", ", unused) + ". Remove them.");

        if (problems.Count is > 0)
            throw new InvalidOperationException(string.Join(' ', problems));
    }

    private static void EnsureUniqueMembers(List<OperationNode> operations)
    {
        string[] duplicates = [.. operations.GroupBy(static operation => (operation.Folder, operation.MemberName)).Where(static group => group.Skip(1).Any()).Select(static group => $"{group.Key.MemberName} ({string.Join(", ", group.Select(static operation => operation.OperationId))})")];
        if (duplicates.Length is 0)
            return;

        throw new InvalidOperationException($"Two operations of one area give the same member name: {string.Join(", ", duplicates)}.");
    }

    private static List<GeneratedFile> EmitFiles(ModelBuilder builder, IReadOnlyList<OperationNode> operations, IReadOnlyDictionary<string, string> enumTexts)
    {
        Dictionary<string, string> folderOfType = [with(StringComparer.Ordinal)];
        foreach (ObjectNode node in builder.Objects.Values)
        {
            folderOfType[node.TypeName] = node.Folder;
        }

        foreach (EnumNode node in builder.Enums.Values)
        {
            folderOfType[node.TypeName] = node.Folder;
        }

        foreach (UnionNode node in builder.Unions.Values)
        {
            folderOfType[node.TypeName] = node.Folder;
        }

        List<GeneratedFile> files = [];
        foreach (ObjectNode node in builder.Objects.Values)
        {
            files.Add(RecordEmitter.Emit(node, folderOfType));
        }

        foreach (EnumNode node in builder.Enums.Values)
        {
            files.Add(EnumEmitter.Emit(node, enumTexts));
        }

        foreach (UnionNode node in builder.Unions.Values)
        {
            files.Add(UnionEmitter.Emit(node, folderOfType));
        }

        files.Add(ContextEmitter.Emit(builder));
        IReadOnlySet<string> trackedTypes = ContextEmitter.TrackedTypesOf(builder);
        files.AddRange(OperationEmitter.Emit(operations, folderOfType, typeName => ContextEmitter.TypeInfoExpression(builder.ContextTypeOf(typeName), trackedTypes)));
        files.Add(ParameterNameEmitter.Emit(operations));
        files.Sort(static (left, right) => string.CompareOrdinal(left.RelativePath, right.RelativePath));
        EnsureNamesDifferBeyondCase(files);
        return files;
    }

    /// <summary>
    /// Stops the generator when two files differ only in the case of their names, because Windows and macOS would write one over the other.
    /// </summary>
    private static void EnsureNamesDifferBeyondCase(List<GeneratedFile> files)
    {
        IGrouping<string, GeneratedFile>? clash = files.GroupBy(static file => file.RelativePath, StringComparer.OrdinalIgnoreCase).FirstOrDefault(static group => group.Skip(1).Any());
        if (clash is not null)
            throw new InvalidOperationException($"The files {string.Join(" and ", clash.Select(static file => file.RelativePath))} differ only in letter case, so one would overwrite the other on Windows and macOS. Add a name to GeneratorRules.");
    }

    private static bool HasOnlyOtherMediaTypes(IDictionary<string, IOpenApiMediaType> content)
        => content.Count is > 0 && !content.Keys.Any(MediaTypes.IsJson);

    private static string TagOf(OpenApiOperation operation, string path, HttpMethod method)
    {
        if (operation.Tags is not { Count: > 0 })
            throw new InvalidOperationException($"{method.Method} {path} has no tag.");

        string? first = null;
        foreach (OpenApiTagReference tag in operation.Tags)
        {
            string name = tag.Name ?? throw new InvalidOperationException($"{method.Method} {path} has a tag without a name.");
            if (first is null || string.CompareOrdinal(name, first) is < 0)
                first = name;
        }

        return first!;
    }

    private static string FolderOf(string tag, string path, HttpMethod method)
    {
        return (GeneratorRules.TagFolders.TryGetValue(tag, out string? folder))
            ? folder
            : throw new InvalidOperationException($"The tag '{tag}' of {method.Method} {path} has no folder. Add it to GeneratorRules.TagFolders.");
    }
}
