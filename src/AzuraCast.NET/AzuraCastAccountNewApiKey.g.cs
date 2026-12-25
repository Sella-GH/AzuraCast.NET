// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The combination Api_Account_NewApiKey and ApiKey and HasLinks of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountNewApiKey
{
    /// <summary>
    /// The newly generated API key.
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public string Id
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">verifier</c> property of the AzuraCast API.
    /// </summary>
    public string Verifier
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">user</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastUser? User { get; init; }

    /// <summary>
    /// The <c language="text">comment</c> property of the AzuraCast API.
    /// </summary>
    public string Comment
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">links</c> property of the AzuraCast API.
    /// </summary>
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<string>))]
    public IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = value ?? new Dictionary<string, string>(StringComparer.Ordinal);
    } = new Dictionary<string, string>(StringComparer.Ordinal);

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", User = {User}");
        builder.Append(CultureInfo.CurrentCulture, $", Comment = {Comment}");
        builder.Append(CultureInfo.CurrentCulture, $", Links = {Links}");
        return true;
    }
}
