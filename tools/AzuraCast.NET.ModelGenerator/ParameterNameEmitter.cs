using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Writes the one class with a constant for every parameter name of the request descriptions, so that a client method names a parameter without a string literal.
/// </summary>
internal static class ParameterNameEmitter
{
    private const string ClassName = "AzuraCastParameterNames";

    /// <summary>
    /// Writes the file: a constant for each distinct name of a path, query or form parameter, in order of the name.
    /// </summary>
    public static GeneratedFile Emit(IReadOnlyList<OperationNode> operations)
    {
        ArgumentNullException.ThrowIfNull(operations);

        string[] names =
        [
            .. operations
                .SelectMany(static operation => operation.Parameters.Select(static parameter => parameter.Name).Concat(operation.FormParts.Select(static part => part.Name)))
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
        ];

        SourceWriter writer = new();
        writer.Summary("The names of the parameters of the request descriptions, as the API spells them.", ["A client method passes one of these to the request builder, which checks it against the description of its operation."]);
        writer.Line($"internal static class {ClassName}");
        writer.Open();
        Dictionary<string, string> members = [with(StringComparer.Ordinal)];
        for (int index = 0; index < names.Length; index++)
        {
            string member = NameConverter.ToPascalCase(names[index]);
            if (!members.TryAdd(member, names[index]))
                throw new InvalidOperationException($"The parameter names {members[member]} and {names[index]} both become {member}.");

            if (index is > 0)
                writer.Line();

            writer.Summary($"The parameter {XmlDocText.Code(XmlDocText.ToXmlText(names[index]))}.");
            writer.Line($"internal const string {member} = {SourceWriter.Literal(names[index])};");
        }

        writer.Close();
        return new GeneratedFile() { RelativePath = FileLayout.PathOf(OperationEmitter.OperationsNamespace, ClassName), Content = FileLayout.Wrap(writer.ToString(), OperationEmitter.OperationsNamespace, []) };
    }
}
