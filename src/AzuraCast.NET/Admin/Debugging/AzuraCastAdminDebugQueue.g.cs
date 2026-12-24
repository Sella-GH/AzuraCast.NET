// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The <c language="text">Api_Admin_Debug_Queue</c> schema of the AzuraCast API.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is a plain record, not a .NET Queue (2026-12-13).")]
public sealed record class AzuraCastAdminDebugQueue
{
    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminDebugQueueName Name { get; init; }

    /// <summary>
    /// The <c language="text">count</c> property of the AzuraCast API.
    /// </summary>
    public required long Count { get; init; }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string Url { get; init; }
}
