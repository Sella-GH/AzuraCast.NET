namespace AzuraCast.NET.Analyzers;

/// <summary>
/// The identifiers, the category and the help links of the rules of this project.
/// </summary>
internal static class DiagnosticIds
{
    /// <summary>
    /// The category of every rule.
    /// </summary>
    internal const string Category = "Style";

    /// <summary>
    /// Every body has braces, except the one-line body of an <see langword="if"/> without <see langword="else"/>, see <see cref="BracesRequiredAnalyzer"/>.
    /// </summary>
    internal const string BracesRequired = "AZN0001";

    /// <summary>
    /// A comparison of a value with constants is written as a pattern, see <see cref="RelationalPatternAnalyzer"/>.
    /// </summary>
    internal const string RelationalPattern = "AZN0002";

    /// <summary>
    /// A member exposes a read-only collection, see <see cref="ReadOnlyCollectionAnalyzer"/>.
    /// </summary>
    internal const string ReadOnlyCollection = "AZN0003";

    /// <summary>
    /// An object with an object initialiser is passed without a named local, see <see cref="ObjectInitializerArgumentAnalyzer"/>.
    /// </summary>
    internal const string ObjectInitializerArgument = "AZN0004";

    /// <summary>
    /// A method returns a named type instead of a tuple, see <see cref="TupleResultAnalyzer"/>.
    /// </summary>
    internal const string TupleResult = "AZN0005";

    /// <summary>
    /// The parentheses of a multi-line argument or parameter list are on their own lines, see <see cref="ParenthesisLayoutAnalyzer"/>.
    /// </summary>
    internal const string ParenthesisLayout = "AZN0006";

    /// <summary>
    /// The braces around a single-line body are removed, see <see cref="BracesNotNeededAnalyzer"/>.
    /// </summary>
    internal const string BracesNotNeeded = "AZN0007";

    /// <summary>
    /// A conditional expression stands on one line when it fits and over three lines otherwise, see <see cref="ConditionalLayoutAnalyzer"/>.
    /// </summary>
    internal const string ConditionalLayout = "AZN0008";

    /// <summary>
    /// A statement that holds a conditional expression over several lines is followed by a blank line, see <see cref="ConditionalBlankLineAnalyzer"/>.
    /// </summary>
    internal const string ConditionalBlankLine = "AZN0009";

    /// <summary>
    /// The help link of the rules in the section "Braces, patterns and collections" of the coding rules and the AZN analysers.
    /// </summary>
    internal const string PatternsAndCollectionsHelpLink = HelpLinkPrefix + "braces-patterns-and-collections";

    /// <summary>
    /// The help link of the rules in the section "Expressions and blocks" of the coding rules and the AZN analysers.
    /// </summary>
    internal const string ExpressionsAndBlocksHelpLink = HelpLinkPrefix + "expressions-and-blocks";

    /// <summary>
    /// The help link of the rules in the section "Types and names" of the coding rules and the AZN analysers.
    /// </summary>
    internal const string TypesAndNamesHelpLink = HelpLinkPrefix + "types-and-names";
    private const string HelpLinkPrefix = "https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/000-handbook/115-coding-rules-and-analysers.md#";
}
