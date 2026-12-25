using System;
using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api;

/// <summary>
/// The page of a list that a call asks for.
/// </summary>
/// <remarks>
/// The server gives a call without a key at most 25 rows per page, whatever size it asks for, so a loop over the pages follows <see cref="AzuraCastPage{T}.TotalPages"/> of the answer.
/// A page request cannot change after it was made, so calls that run at the same time can share it.
/// </remarks>
public sealed record class AzuraCastPageRequest
{
    /// <summary>
    /// Gets the number of the page, where the first page is 1.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is below 1.</exception>
    /// <remarks>
    /// Defaults to 1.
    /// </remarks>
    public long Number
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-23).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-23).")]
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(Number));
            field = value;
        }
    } = 1;

    /// <summary>
    /// Gets the number of rows of a page.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is below 1.</exception>
    /// <remarks>
    /// A size of 0 or less is refused, because the server reads it as every row and would answer the whole list as one page.
    /// </remarks>
    public required long Size
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-23).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-23).")]
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(Size));
            field = value;
        }
    }
}
