namespace AzuraCast.Api;

/// <summary>
/// The links of one page of a list to other pages.
/// </summary>
/// <remarks>
/// Each is a relative URL of the server, which no method of the client takes: a caller asks for another page with an <see cref="AzuraCastPageRequest"/>.
/// The server writes all four on every page, so the previous link of the first page names the first page and the next link of the last page names the last page.
/// </remarks>
public sealed record class AzuraCastPageLinks
{
    /// <summary>
    /// Gets the link to the first page.
    /// </summary>
    public required string First { get; init; }

    /// <summary>
    /// Gets the link to the page before this one.
    /// </summary>
    public required string Previous { get; init; }

    /// <summary>
    /// Gets the link to the page after this one.
    /// </summary>
    public required string Next { get; init; }

    /// <summary>
    /// Gets the link to the last page.
    /// </summary>
    public required string Last { get; init; }
}
