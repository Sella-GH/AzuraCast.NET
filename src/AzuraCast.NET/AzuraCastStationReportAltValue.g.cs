// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Station_Report_AltValue</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationReportAltValue
{
    /// <summary>
    /// The <c language="text">label</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public required string Label { get; init; }

    /// <summary>
    /// The kind of the value, which is time or string.
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// The time as milliseconds since 1970, only for the type time.
    /// </summary>
    public long Original { get; init; }

    /// <summary>
    /// The <c language="text">value</c> property of the AzuraCast API.
    /// </summary>
    public required string Value { get; init; }
}
