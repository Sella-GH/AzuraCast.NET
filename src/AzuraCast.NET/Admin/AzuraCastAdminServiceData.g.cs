// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_ServiceData</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminServiceData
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
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// The <c language="text">running</c> property of the AzuraCast API.
    /// </summary>
    public required bool Running { get; init; }
}
