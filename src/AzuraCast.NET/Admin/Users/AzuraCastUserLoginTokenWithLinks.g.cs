// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The combination UserLoginToken and HasLinks of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastUserLoginTokenWithLinks
{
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
    public required AzuraCastUser User { get; init; }

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastLoginTokenType Type { get; init; }

    /// <summary>
    /// The <c language="text">comment</c> property of the AzuraCast API.
    /// </summary>
    /// <example>SSO Login</example>
    public string? Comment { get; init; }

    /// <summary>
    /// The <c language="text">created_at</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1640998800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The <c language="text">expires_at</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1640998800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset ExpiresAt { get; init; }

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
        builder.Append(CultureInfo.CurrentCulture, $", Type = {Type}");
        builder.Append(CultureInfo.CurrentCulture, $", Comment = {Comment}");
        builder.Append(CultureInfo.CurrentCulture, $", CreatedAt = {CreatedAt}");
        builder.Append(CultureInfo.CurrentCulture, $", ExpiresAt = {ExpiresAt}");
        builder.Append(CultureInfo.CurrentCulture, $", Links = {Links}");
        return true;
    }
}
