// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_Station_BulkMediaChange</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBulkMediaChange
{
    /// <summary>
    /// The <c language="text">field</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public required string Field { get; init; }

    /// <summary>
    /// The current value.
    /// </summary>
    public JsonElement? Current { get; init; }

    /// <summary>
    /// The value of the CSV file.
    /// </summary>
    public JsonElement? New { get; init; }
}
