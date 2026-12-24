// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Text.Json;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The <c language="text">Api_Admin_Debug_LogEntry</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminDebugLogEntry
{
    /// <summary>
    /// The <c language="text">datetime</c> property of the AzuraCast API.
    /// </summary>
    public required DateTimeOffset Datetime { get; init; }

    /// <summary>
    /// The <c language="text">channel</c> property of the AzuraCast API.
    /// </summary>
    public required string Channel { get; init; }

    /// <summary>
    /// The <c language="text">level</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAdminDebugLogEntryLevel Level { get; init; }

    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// The <c language="text">context</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? Context { get; init; }

    /// <summary>
    /// The <c language="text">extra</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? Extra { get; init; }

    /// <summary>
    /// The <c language="text">formatted</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? Formatted { get; init; }
}
