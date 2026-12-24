namespace CodeRules.Analyzers;

/// <summary>
/// The identifiers and the category of the rules of this project.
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
    internal const string BracesRequired = "RUL0001";

    /// <summary>
    /// A comparison of a value with constants is written as a pattern, see <see cref="RelationalPatternAnalyzer"/>.
    /// </summary>
    internal const string RelationalPattern = "RUL0002";

    /// <summary>
    /// A member exposes a read-only collection, see <see cref="ReadOnlyCollectionAnalyzer"/>.
    /// </summary>
    internal const string ReadOnlyCollection = "RUL0003";

    /// <summary>
    /// An object with an object initialiser is passed without a named local, see <see cref="ObjectInitializerArgumentAnalyzer"/>.
    /// </summary>
    internal const string ObjectInitializerArgument = "RUL0004";

    /// <summary>
    /// A method returns a named type instead of a tuple, see <see cref="TupleResultAnalyzer"/>.
    /// </summary>
    internal const string TupleResult = "RUL0005";

    /// <summary>
    /// The parentheses of a multi-line argument or parameter list are on their own lines, see <see cref="ParenthesisLayoutAnalyzer"/>.
    /// </summary>
    internal const string ParenthesisLayout = "RUL0006";

    /// <summary>
    /// The braces around a single-line body are removed, see <see cref="BracesNotNeededAnalyzer"/>.
    /// </summary>
    internal const string BracesNotNeeded = "RUL0007";

    /// <summary>
    /// A conditional expression stands on one line when it fits and over three lines otherwise, see <see cref="ConditionalLayoutAnalyzer"/>.
    /// </summary>
    internal const string ConditionalLayout = "RUL0008";

    /// <summary>
    /// A statement that holds a conditional expression over several lines is followed by a blank line, see <see cref="ConditionalBlankLineAnalyzer"/>.
    /// </summary>
    internal const string ConditionalBlankLine = "RUL0009";
}
