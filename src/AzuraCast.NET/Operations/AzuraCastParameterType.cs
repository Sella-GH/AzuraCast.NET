namespace AzuraCast.Api.Operations;

/// <summary>
/// The kind of value that a parameter of an operation takes, which decides how it is written in the path or the query string.
/// </summary>
internal enum AzuraCastParameterType
{
    /// <summary>
    /// A text, or a value of an enum, which the document writes as text.
    /// </summary>
    /// <remarks>
    /// An integer that the document also allows as text (a station ID or short name) is a text too.
    /// </remarks>
    String,

    /// <summary>
    /// A whole number.
    /// </summary>
    Integer,

    /// <summary>
    /// A number with a fraction.
    /// </summary>
    Number,

    /// <summary>
    /// A truth value.
    /// </summary>
    Boolean,

    /// <summary>
    /// A calendar date (<c language="text">yyyy-MM-dd</c>).
    /// </summary>
    Date,

    /// <summary>
    /// A date and time (ISO 8601).
    /// </summary>
    DateTime
}
