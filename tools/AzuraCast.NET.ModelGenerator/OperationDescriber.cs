using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

using AzuraCast.NET.ModelGenerator.Model;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Reads one operation of the patched document into its request description, and records every operation that a description cannot type correctly.
/// </summary>
internal sealed class OperationDescriber
{
    private const string StatusSchemaId = "Api_Status";

    private readonly OpenApiDocument _document;
    private readonly ModelBuilder _builder;
    private readonly GeneratorReport _report;
    private readonly IReadOnlyDictionary<string, string> _redirectsToBinary;
    private readonly List<string> _defects = [];

    public OperationDescriber(OpenApiDocument document, ModelBuilder builder, GeneratorReport report, IReadOnlyDictionary<string, string> redirectsToBinary)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(redirectsToBinary);

        _redirectsToBinary = redirectsToBinary;
        _document = document;
        _builder = builder;
        _report = report;
    }

    /// <summary>
    /// The operations that a description cannot type correctly because the document is wrong about them. It is empty when every description is right.
    /// </summary>
    public IReadOnlyList<string> Defects
        => _defects;

    /// <summary>
    /// Describes an operation.
    /// </summary>
    /// <param name="path">The path template.</param>
    /// <param name="method">The HTTP method.</param>
    /// <param name="item">The path item that holds the operation.</param>
    /// <param name="operation">The operation.</param>
    /// <param name="tag">The tag that names the area of the operation.</param>
    /// <param name="folder">The folder of the area.</param>
    /// <param name="request">The request type of the JSON body, or <see langword="null"/> when the operation has none.</param>
    public OperationNode Describe(string path, HttpMethod method, IOpenApiPathItem item, OpenApiOperation operation, string tag, string folder, RootType? request)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(tag);
        ArgumentNullException.ThrowIfNull(folder);

        string operationId = operation.OperationId ?? throw new InvalidOperationException($"{method.Method} {path} has no operation ID.");
        string label = $"{operationId} ({method.Method} {path})";
        List<ParameterNode> parameters = ParametersOf(path, label, item, operation);
        (BodyKind bodyKind, string? bodyType, List<FormPartNode> formParts) = BodyOf(operation, method, label, request);
        (ResponseKind responseKind, string? responseType) = ResponseOf(operation, operationId, label);
        CheckDefects(method, operationId, label, operation, responseKind);
        if (bodyKind is BodyKind.Multipart)
            _report.Add("Multipart bodies described by their parts", operationId);

        return new OperationNode()
        {
            OperationId = operationId,
            MemberName = NameConverter.ToPascalCase(operationId),
            Method = method.Method.ToUpperInvariant(),
            PathTemplate = path,
            Summary = (string.IsNullOrWhiteSpace(operation.Summary))
                ? $"The {XmlDocText.Code(operationId)} operation of the AzuraCast API."
                : XmlDocText.ToXmlText(operation.Summary),
            Folder = folder,
            Scope = ScopeOf(operationId, tag),
            SendsApiKey = SendsApiKey(operation),
            Parameters = parameters,
            BodyKind = bodyKind,
            BodyTypeName = bodyType,
            FormParts = formParts,
            ResponseKind = responseKind,
            ResponseTypeName = responseType
        };
    }

    private static OperationScope ScopeOf(string operationId, string tag)
    {
        return (GeneratorRules.OperationScopes.TryGetValue(operationId, out OperationScope scope) || GeneratorRules.TagScopes.TryGetValue(tag, out scope))
            ? scope
            : throw new InvalidOperationException($"The tag '{tag}' of {operationId} has no scope. Add the tag to GeneratorRules.TagScopes or the operation to GeneratorRules.OperationScopes.");
    }

    /// <summary>
    /// An operation sends the key unless it lists an empty security requirement. One without a list inherits the requirement of the document.
    /// </summary>
    private bool SendsApiKey(OpenApiOperation operation)
        => (operation.Security is not null) ? operation.Security.Count is > 0 : _document.Security is { Count: > 0 };

    private static List<ParameterNode> ParametersOf(string path, string label, IOpenApiPathItem item, OpenApiOperation operation)
    {
        EnsureDeclaredOnce(label, item.Parameters);
        EnsureDeclaredOnce(label, operation.Parameters);

        // A parameter of the operation replaces the parameter of the path item with the same name and location.
        List<IOpenApiParameter> declared = [.. (operation.Parameters ?? []).Concat(item.Parameters ?? []).GroupBy(static parameter => (parameter.Name, parameter.In)).Select(static group => group.First())];

        List<string> segmentNames = SegmentNames(path);
        List<ParameterNode> result = [];
        foreach (string name in segmentNames)
        {
            IOpenApiParameter parameter = declared.FirstOrDefault(other => other.In is ParameterLocation.Path && string.Equals(other.Name, name, StringComparison.Ordinal)) ??
                throw new InvalidOperationException($"The path {path} has the segment {{{name}}} without a path parameter.");
            ParameterNode pathParameter = new() { Name = name, Location = RequestParameterLocation.Path, IsRequired = true, Type = TypeOf(parameter.Schema, label, name) };
            result.Add(pathParameter);
        }

        foreach (IOpenApiParameter parameter in declared)
        {
            string name = parameter.Name ?? throw new InvalidOperationException($"{path} has a parameter without a name.");
            if (parameter.In is ParameterLocation.Query)
            {
                ParameterNode queryParameter = new() { Name = name, Location = RequestParameterLocation.Query, IsRequired = parameter.Required, Type = TypeOf(parameter.Schema, label, name) };
                result.Add(queryParameter);
            }
            else if (parameter.In is not ParameterLocation.Path)
            {
                throw new InvalidOperationException($"{path} has the parameter {name} in {parameter.In}. A description holds path and query parameters only.");
            }
            else if (!segmentNames.Contains(name, StringComparer.Ordinal))
            {
                throw new InvalidOperationException($"{path} declares the path parameter {name}, which is not in the template.");
            }
        }

        return result;
    }

    /// <summary>
    /// Stops the generator when one list holds a parameter twice, as it does after a patch adds one that the document gained since, because only the first would be described.
    /// </summary>
    private static void EnsureDeclaredOnce(string label, IList<IOpenApiParameter>? parameters)
    {
        IGrouping<(string? Name, ParameterLocation? In), IOpenApiParameter>? twice = (parameters ?? []).GroupBy(static parameter => (parameter.Name, parameter.In)).FirstOrDefault(static group => group.Skip(1).Any());
        if (twice is not null)
            throw new InvalidOperationException($"{label} declares the parameter {twice.Key.Name} in {twice.Key.In} twice, so one of the two would be dropped without a word. Remove the patch that adds it.");
    }

    private static List<string> SegmentNames(string path)
    {
        List<string> names = [];
        int start = path.IndexOf('{', StringComparison.Ordinal);
        while (start is >= 0)
        {
            int end = path.IndexOf('}', start + 1, StringComparison.Ordinal);
            if (end is < 0)
                throw new InvalidOperationException($"The path {path} has an unclosed segment.");

            names.Add(path[(start + 1)..end]);
            start = path.IndexOf('{', end + 1, StringComparison.Ordinal);
        }

        return names;
    }

    /// <summary>
    /// The kind of value of a parameter. A description holds one value, so an array or an object stops the generator, and a schema of several kinds is a text when a text is one of them.
    /// </summary>
    private static ParameterType TypeOf(IOpenApiSchema? schema, string label, string name)
    {
        if (schema is null)
            return ParameterType.String;

        JsonSchemaType type = KindsOf(schema);
        if (type.HasFlag(JsonSchemaType.Array) || type.HasFlag(JsonSchemaType.Object))
            throw new InvalidOperationException($"{label}: the parameter {name} is an array or an object, which a description does not hold. Correct its schema with a patch.");

        // A combination of several kinds matches none of the single ones.
        return type switch
        {
            JsonSchemaType.Integer => ParameterType.Integer,
            JsonSchemaType.Number => ParameterType.Number,
            JsonSchemaType.Boolean => ParameterType.Boolean,
            JsonSchemaType.String when string.Equals(schema.Format, "date", StringComparison.Ordinal) => ParameterType.Date,
            JsonSchemaType.String when string.Equals(schema.Format, TypeResolver.DateTimeFormat, StringComparison.Ordinal) => ParameterType.DateTime,
            _ when type == default || type.HasFlag(JsonSchemaType.String) => ParameterType.String,
            JsonSchemaType.Null or JsonSchemaType.Object or JsonSchemaType.Array or _ => throw new InvalidOperationException($"{label}: the parameter {name} takes several kinds of value without a string ({type}). Correct its schema with a patch.")
        };
    }

    /// <summary>
    /// Every kind of value apart from null that the schema of a parameter allows, with the kinds of the schemas that it combines.
    /// </summary>
    private static JsonSchemaType KindsOf(IOpenApiSchema schema)
    {
        JsonSchemaType kinds = schema.Type.GetValueOrDefault();
        if (schema.Items is not null)
            kinds |= JsonSchemaType.Array;

        if (schema.Properties is { Count: > 0 } || schema.AdditionalProperties is not null)
            kinds |= JsonSchemaType.Object;

        IEnumerable<IOpenApiSchema> members = [.. schema.AllOf ?? [], .. schema.AnyOf ?? [], .. schema.OneOf ?? []];
        foreach (IOpenApiSchema member in members.Where(static member => !TypeResolver.IsNullMember(member)))
        {
            kinds |= KindsOf(member);
        }

        return kinds & ~JsonSchemaType.Null;
    }

    private (BodyKind Kind, string? TypeName, List<FormPartNode> Parts) BodyOf(OpenApiOperation operation, HttpMethod method, string label, RootType? request)
    {
        IDictionary<string, IOpenApiMediaType>? content = operation.RequestBody?.Content;
        if (content is null || content.Count is 0)
            return (BodyKind.None, null, []);

        if (MediaTypes.JsonSchemaOf(content) is not null)
        {
            if (request is not null)
                return (BodyKind.Json, request.TypeName, []);

            _defects.Add($"{label}: the document gives the operation a JSON body, but {method.Method} has no request type");
            return (BodyKind.None, null, []);
        }

        KeyValuePair<string, IOpenApiMediaType> multipart = content.FirstOrDefault(static pair => pair.Key.StartsWith("multipart/", StringComparison.OrdinalIgnoreCase));
        if (multipart.Value?.Schema is { } schema)
        {
            if (schema.AllOf is { Count: > 0 })
                _defects.Add($"{label}: the parts of the {multipart.Key} body stand in an allOf, which a description does not read");

            return (BodyKind.Multipart, null, PartsOf(schema, label));
        }

        string mediaTypes = string.Join(", ", content.Keys);
        _defects.Add((multipart.Value is not null || content.Keys.Any(MediaTypes.IsJson))
            ? $"{label}: the body is {mediaTypes} without a schema. A patch adds the schema"
            : $"{label}: the body is {mediaTypes}, which a description does not hold");

        return (BodyKind.None, null, []);
    }

    private static List<FormPartNode> PartsOf(IOpenApiSchema schema, string label)
    {
        List<FormPartNode> parts = [];
        foreach ((string name, IOpenApiSchema property) in schema.Properties ?? new Dictionary<string, IOpenApiSchema>(StringComparer.Ordinal))
        {
            if (property.Items is { } items && IsFile(items))
                throw new InvalidOperationException($"{label}: the part {name} is a list of files, which a description does not hold. Correct the body with a patch.");

            FormPartNode part = new() { Name = name, IsFile = IsFile(property), IsRequired = schema.Required?.Contains(name) is true };
            parts.Add(part);
        }

        return parts;
    }

    private static bool IsFile(IOpenApiSchema schema)
        => schema.Type.GetValueOrDefault().HasFlag(JsonSchemaType.String) && string.Equals(schema.Format, "binary", StringComparison.Ordinal);

    private (ResponseKind Kind, string? TypeName) ResponseOf(OpenApiOperation operation, string operationId, string label)
    {
        // The success answer is the one with the lowest 2xx code.
        IEnumerable<string> codes = (operation.Responses is null) ? [] : operation.Responses.Keys;

        string? code = codes.Where(static key => key[0] is '2').Order(StringComparer.Ordinal).FirstOrDefault();
        bool redirects = _redirectsToBinary.TryGetValue(operationId, out string? reason);
        if (redirects && code is not null)
            throw new InvalidOperationException($"{label}: GeneratorRules.RedirectsToBinary lists the operation, but the document documents the answer {code} itself. Remove the entry.");

        if (redirects)
        {
            _report.Add("Redirects described as a binary answer (the source redirects)", $"{operationId}: {reason}");
            return (ResponseKind.Binary, null);
        }

        if (code is null)
        {
            _defects.Add($"{label}: the operation documents no 2xx answer ({string.Join(", ", codes.Order(StringComparer.Ordinal))})");
            return (ResponseKind.None, null);
        }

        IDictionary<string, IOpenApiMediaType>? content = operation.Responses![code].Content;
        if (content is null || content.Count is 0)
            return (ResponseKind.None, null);

        if (MediaTypes.JsonSchemaOf(content) is { } schema)
        {
            RootType root = _builder.ResolveResponseRoot(schema, operationId);
            _builder.RegisterContextType(root.TypeName);
            bool isStatus = schema is OpenApiSchemaReference reference && string.Equals(reference.Reference.Id, StatusSchemaId, StringComparison.Ordinal);
            return (isStatus) ? (ResponseKind.Status, root.TypeName) : (ResponseKind.Json, root.TypeName);
        }

        if (content.Keys.FirstOrDefault(MediaTypes.IsJson) is { } jsonType)
        {
            _defects.Add($"{label}: the answer {code} is {jsonType} without a schema, so its description cannot name what it returns. A patch adds the schema");
            return (ResponseKind.None, null);
        }

        return (content.Keys.First().StartsWith("text/", StringComparison.OrdinalIgnoreCase))
            ? (ResponseKind.Text, null)
            : (ResponseKind.Binary, null);
    }

    private void CheckDefects(HttpMethod method, string operationId, string label, OpenApiOperation operation, ResponseKind responseKind)
    {
        if (responseKind is ResponseKind.Status && method == HttpMethod.Get)
            _defects.Add($"{label}: a GET is typed only as {StatusSchemaId}, so its description cannot name what it returns");

        bool isWrite = method == HttpMethod.Post || method == HttpMethod.Put || method == HttpMethod.Patch;
        bool hasRequestBody = operation.RequestBody?.Content is { Count: > 0 };
        bool listed = GeneratorRules.WritesWithoutBody.TryGetValue(operationId, out string? reason);
        if (isWrite && !hasRequestBody && !listed)
        {
            _defects.Add($"{label}: a write without a body. The AzuraCast source says whether it reads one, and a patch adds the body or GeneratorRules.WritesWithoutBody lists the evidence that it needs none");
        }
        else if (listed && (!isWrite || hasRequestBody))
        {
            _defects.Add($"{label}: GeneratorRules.WritesWithoutBody lists the operation, but it is not a write without a body any more. Remove the entry.");
        }
        else if (listed)
        {
            _report.Add("Writes described without a body (the source reads none)", $"{operationId}: {reason}");
        }
    }
}
