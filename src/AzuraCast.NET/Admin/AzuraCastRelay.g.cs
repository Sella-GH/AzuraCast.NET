// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Relay</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastRelay
{
    /// <summary>
    /// The <c language="text">base_url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://custom-url.example.com</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string BaseUrl
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Relay</example>
    public string? Name { get; init; }

    /// <summary>
    /// The <c language="text">is_visible_on_public_pages</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool IsVisibleOnPublicPages { get; init; }

    /// <summary>
    /// The <c language="text">created_at</c> property of the AzuraCast API.
    /// </summary>
    /// <example>2025-01-31T21:31:58+00:00</example>
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The <c language="text">updated_at</c> property of the AzuraCast API.
    /// </summary>
    /// <example>2025-01-31T21:31:58+00:00</example>
    public DateTimeOffset UpdatedAt { get; init; }
}
