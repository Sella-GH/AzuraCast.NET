// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Stations.HlsStreams;

/// <summary>
/// The <c language="text">StationHlsStream</c> schema of the AzuraCast API.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "The name follows the schema in the AzuraCast API, and the type is a plain record, not a .NET Stream (2026-12-13).")]
public sealed record class AzuraCastStationHlsStream
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>aac_lofi</example>
    public string Name
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">format</c> property of the AzuraCast API.
    /// </summary>
    /// <example>aac</example>
    public AzuraCastHlsStreamProfile? Format { get; init; }

    /// <summary>
    /// The <c language="text">bitrate</c> property of the AzuraCast API.
    /// </summary>
    /// <example>128</example>
    public long? Bitrate { get; init; }
}
