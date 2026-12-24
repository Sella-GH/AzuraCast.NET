// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The <c language="text">Api_Admin_NewLoginTokenResponse</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminNewLoginTokenResponse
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
    /// The <c language="text">record</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastUserLoginToken Record { get; init; }

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public required IReadOnlyDictionary<string, string> Links { get; init; }
}
