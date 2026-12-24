// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.CustomFields;

/// <summary>
/// The combination CustomField and HasLinks of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastCustomField
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The programmatic name for the field.
    /// </summary>
    /// <remarks>
    /// Can be auto-generated from the full name.
    /// </remarks>
    public string ShortName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The media file tag this field is read from on import and written back to when the media is saved.
    /// </summary>
    public string? AutoAssign { get; init; }

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);
}
