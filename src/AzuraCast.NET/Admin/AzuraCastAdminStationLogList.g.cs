// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_StationLogList</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminStationLogList
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The <c language="text">logs</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastLogType> Logs { get; init; }
}
