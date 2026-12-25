using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// One page of a list that the server pages.
/// </summary>
/// <typeparam name="T">The type of a row, which is the type of an entry of the whole list.</typeparam>
/// <remarks>
/// A loop over the pages stops after the page whose <see cref="Number"/> has reached <see cref="TotalPages"/>.
/// An empty list has one page without rows, and a page after the last one has no rows either.
/// The library does not change a page after it returned it, so several threads can read it at once.
/// </remarks>
public sealed record class AzuraCastPage<T>
{
    /// <summary>
    /// Gets the number of the page, where the first page is 1.
    /// </summary>
    [JsonPropertyName("page")]
    public required long Number { get; init; }

    /// <summary>
    /// Gets the number of rows of a page that the server applied.
    /// </summary>
    /// <remarks>
    /// It is smaller than the size of the request where the server caps it.
    /// </remarks>
    [JsonPropertyName("per_page")]
    public required long Size { get; init; }

    /// <summary>
    /// Gets the number of rows of the whole list.
    /// </summary>
    [JsonPropertyName("total")]
    public required long TotalCount { get; init; }

    /// <summary>
    /// Gets the number of pages of the whole list, which is at least 1.
    /// </summary>
    public required long TotalPages { get; init; }

    /// <summary>
    /// Gets the links of the server to other pages.
    /// </summary>
    public required AzuraCastPageLinks Links { get; init; }

    /// <summary>
    /// Gets the entries of this page.
    /// </summary>
    public required IReadOnlyList<T> Rows { get; init; }
}
