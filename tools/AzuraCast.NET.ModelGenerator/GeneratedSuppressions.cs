using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The narrow suppressions of the generated code: where the shape of the API contradicts a design rule, the member or the type carries the attribute with the reason, as hand-written code does.
/// </summary>
internal static partial class GeneratedSuppressions
{
    /// <summary>
    /// The day on which the generator began to write these suppressions.
    /// A new suppression gets the day of its own, and never the day of the run, which would change every file each time.
    /// </summary>
    public const string Date = "2026-12-13";
    private const string ContractTableDate = "2026-12-25";
    private const string PrintMembersDate = "2026-12-25";

    private static readonly string[] IncorrectSuffixes = ["Stream", "Queue", "Permission", "Collection", "Dictionary", "Flags"];
    private static readonly FrozenSet<string> TypeNames = FrozenSets.Ordinal(["Guid", "Object", "String", "Int", "Long", "Short", "Float", "Double", "Decimal", "Char", "Byte", "Bool", "Boolean"]);

    /// <summary>
    /// The attribute of a type whose name ends in a word that the design rules reserve for a .NET type, or <see langword="null"/>.
    /// </summary>
    /// <param name="typeName">The name of the generated type.</param>
    /// <param name="kind">What the type is, with its article, for the justification.</param>
    public static string? ForTypeName(string typeName, string kind)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);

        string? suffix = IncorrectSuffixes.FirstOrDefault(suffix => typeName.EndsWith(suffix, StringComparison.Ordinal));
        return (suffix is null)
            ? null
            : Attribute("Naming", "CA1711:Identifiers should not have incorrect suffix", $"The name follows the schema in the AzuraCast API, and the type is {kind}, not a .NET {suffix}");
    }

    /// <summary>
    /// The attribute of an enum whose members are the numbers of the API and have no zero, or <see langword="null"/>.
    /// </summary>
    public static string? ForEnum(EnumNode node)
    {
        ArgumentNullException.ThrowIfNull(node);

        bool hasZero = node.Members.Any(static member => member.IntegerValue is 0);
        return (node.IsInteger && !hasZero)
            ? Attribute("Design", "CA1008:Enums should have zero value", "The members are the numbers that the AzuraCast API sends, and the API has no zero for this enum")
            : null;
    }

    /// <summary>
    /// The attribute of a union, whose struct the compiler writes, so the type cannot override the equality that the design rule asks for.
    /// </summary>
    public static string ForUnion()
        => Attribute("Design", "CA1815:Override equals and operator equals on value types", "The compiler writes the struct of a union, which holds one value of a case, and the API has no use for comparing two of them");

    /// <summary>
    /// The attribute of the table of the contract tests, which names every record and so passes the limit of the coupling rule.
    /// </summary>
    public static string ForContractTable()
        => Attribute("Maintainability", "CA1506:Avoid excessive class coupling", "The table lists every generated record with its type information, so it is coupled with each of them", ContractTableDate);

    /// <summary>
    /// The attributes of a <c language="text">PrintMembers</c> that writes nothing, whose signature the compiler sets although it uses neither the record nor the builder.
    /// </summary>
    public static IReadOnlyList<string> ForEmptyPrintMembers()
    {
        const string Justification = "The compiler calls it on the record with a builder, and a record with nothing but secrets writes nothing";

        return
        [
            Attribute("Performance", "CA1822:Mark members as static", Justification, PrintMembersDate),
            Attribute("Design", "MA0038:Make method static", Justification, PrintMembersDate),
            Attribute("Style", "IDE0060:Remove unused parameter", Justification, PrintMembersDate)
        ];
    }

    /// <summary>
    /// The attribute of a <c language="text">PrintMembers</c> with more statements than the limit of the rule, one for each property of the record.
    /// </summary>
    public static string ForLongPrintMembers()
        => Attribute("Design", "MA0051:Method is too long", "The method has one statement for each property of the record, and the AzuraCast API sets how many there are", PrintMembersDate);

    /// <summary>
    /// The attribute of a string property that holds a URL, or else of a property of any type that is named after a type, or <see langword="null"/>.
    /// </summary>
    public static string? ForProperty(PropertyNode property)
    {
        ArgumentNullException.ThrowIfNull(property);

        bool isUrl = string.Equals(property.TypeName, "string", StringComparison.Ordinal) && UrlWord.IsMatch(property.Name);
        string? url = (isUrl)
            ? Attribute("Design", "CA1056:URI-like properties should not be strings", "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI")
            : null;

        string? typeName = (TypeNames.Contains(property.Name))
            ? Attribute("Naming", "CA1720:Identifiers should not contain type names", $"The AzuraCast API names the property {property.WireName}")
            : null;

        return url ?? typeName;
    }

    private static string Attribute(string category, string rule, string justification, string date = Date)
        => $"""[SuppressMessage("{category}", "{rule}", Justification = {SourceWriter.Literal($"{justification} ({date}).")})]""";

    [GeneratedRegex("(?:Url|Uri|Urn)(?![a-z])", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UrlWord { get; }
}
