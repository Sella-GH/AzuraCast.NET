// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The avatar URLs of the account and the service that serves them.
/// </summary>
public sealed record class AzuraCastAccountAvatar
{
    /// <summary>
    /// The <c language="text">url_32</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("url_32")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string Url32 { get; init; }

    /// <summary>
    /// The <c language="text">url_64</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("url_64")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string Url64 { get; init; }

    /// <summary>
    /// The <c language="text">url_128</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("url_128")]
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string Url128 { get; init; }

    /// <summary>
    /// The <c language="text">service_name</c> property of the AzuraCast API.
    /// </summary>
    public required string ServiceName { get; init; }

    /// <summary>
    /// The <c language="text">service_url</c> property of the AzuraCast API.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public required string ServiceUrl { get; init; }
}
