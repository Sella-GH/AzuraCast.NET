// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">AuditLog</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAuditLog
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">timestamp</c> property of the AzuraCast API.
    /// </summary>
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The <c language="text">operation</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastAuditLogOperation Operation { get; init; }

    /// <summary>
    /// The <c language="text">operationText</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("operationText")]
    public required string OperationText { get; init; }

    /// <summary>
    /// The <see langword="class"/> property of the AzuraCast API.
    /// </summary>
    public required string Class { get; init; }

    /// <summary>
    /// The <c language="text">identifier</c> property of the AzuraCast API.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The <c language="text">targetClass</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("targetClass")]
    public string? TargetClass { get; init; }

    /// <summary>
    /// The <c language="text">target</c> property of the AzuraCast API.
    /// </summary>
    public string? Target { get; init; }

    /// <summary>
    /// The <c language="text">changes</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastAdminAuditLogChangeset> Changes { get; init; }

    /// <summary>
    /// The <c language="text">user</c> property of the AzuraCast API.
    /// </summary>
    public string? User { get; init; }
}
