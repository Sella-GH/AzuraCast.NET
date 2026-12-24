// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_Station_BulkMediaPreview</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBulkMediaPreview
{
    /// <summary>
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public required bool Success { get; init; }

    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Changes saved successfully.</example>
    public required string Message { get; init; }

    /// <summary>
    /// The <c language="text">formatted_message</c> property of the AzuraCast API.
    /// </summary>
    /// <example>&lt;b&gt;Changes saved successfully.&lt;/b&gt;</example>
    public required string FormattedMessage { get; init; }

    /// <summary>
    /// The <c language="text">previewResults</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("previewResults")]
    public IReadOnlyList<AzuraCastStationBulkMediaPreviewRow> PreviewResults
    {
        get;
        init => field = value ?? [];
    } = [];

    /// <summary>
    /// The <c language="text">totalChanges</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("totalChanges")]
    public long TotalChanges { get; init; }
}
