// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The <c language="text">Api_FileList</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastFileList
{
    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// The <c language="text">path</c> property of the AzuraCast API.
    /// </summary>
    public string Path
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">path_short</c> property of the AzuraCast API.
    /// </summary>
    public string PathShort
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">text</c> property of the AzuraCast API.
    /// </summary>
    public string Text
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastFileType Type { get; init; }

    /// <summary>
    /// The <c language="text">timestamp</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// The <c language="text">size</c> property of the AzuraCast API.
    /// </summary>
    public long? Size { get; init; }

    /// <summary>
    /// The <c language="text">media</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastStationMedia? Media { get; init; }

    /// <summary>
    /// The <c language="text">dir</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastFileListDir? Dir { get; init; }
}
