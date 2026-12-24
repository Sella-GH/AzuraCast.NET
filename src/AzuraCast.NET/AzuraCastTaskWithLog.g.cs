// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_TaskWithLog</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastTaskWithLog
{
    /// <summary>
    /// The URL to view logs of the ongoing background task.
    /// </summary>
    [JsonPropertyName("logUrl")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string LogUrl { get; init; }
}
