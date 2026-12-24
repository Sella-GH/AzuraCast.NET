// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The <c language="text">Api_Admin_Debug_LogResult</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminDebugLogResult
{
    /// <summary>
    /// The <c language="text">logs</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastAdminDebugLogEntry> Logs { get; init; }
}
