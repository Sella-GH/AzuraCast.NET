// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The <c language="text">Api_Admin_Debug_SyncTask</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminDebugSyncTask
{
    /// <summary>
    /// The <c language="text">task</c> property of the AzuraCast API.
    /// </summary>
    public required string Task { get; init; }

    /// <summary>
    /// The <c language="text">pattern</c> property of the AzuraCast API.
    /// </summary>
    public string? Pattern { get; init; }

    /// <summary>
    /// The UNIX timestamp of the last run of the task.
    /// </summary>
    /// <remarks>
    /// The value is 1970-01-01 when the server knows no run of the task.
    /// </remarks>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public required DateTimeOffset Time { get; init; }

    /// <summary>
    /// The <c language="text">nextRun</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("nextRun")]
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset? NextRun { get; init; }

    /// <summary>
    /// The <c language="text">url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string Url { get; init; }
}
