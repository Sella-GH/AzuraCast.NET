using System;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The query of <see cref="IAzuraCastAdminApi.ListAuditLogAsync"/> and <see cref="IAzuraCastAdminApi.ListAuditLogPageAsync"/>: the range of dates and how to search the actions.
/// </summary>
/// <remarks>
/// A date is sent in UTC, whatever offset it has.
/// </remarks>
public sealed record class AzuraCastAdminListAuditLogQuery
{
    /// <summary>
    /// Gets the start of the range, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to two weeks before today when the range has no end either.
    /// </remarks>
    public DateTimeOffset? Start { get; init; }

    /// <summary>
    /// Gets the end of the range, or <see langword="null"/> for the default of the server.
    /// </summary>
    /// <remarks>
    /// Defaults to the end of today.
    /// An end needs a <see cref="Start"/>.
    /// The server includes the whole minute of the end.
    /// </remarks>
    public DateTimeOffset? End { get; init; }

    /// <summary>
    /// Gets the text to search for in the user, the identifier and the target, or <see langword="null"/> for every action.
    /// </summary>
    public string? SearchPhrase { get; init; }
}
