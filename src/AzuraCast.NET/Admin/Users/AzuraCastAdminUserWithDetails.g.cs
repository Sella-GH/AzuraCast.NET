// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The <c language="text">Api_Admin_UserWithDetails</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminUserWithDetails
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">email</c> property of the AzuraCast API.
    /// </summary>
    /// <example>demo@example.com</example>
    public string Email
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">auth_password</c> property of the AzuraCast API.
    /// </summary>
    public string AuthPassword
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Demo Account</example>
    public string? Name { get; init; }

    /// <summary>
    /// The <c language="text">locale</c> property of the AzuraCast API.
    /// </summary>
    /// <example>en_US</example>
    public string? Locale { get; init; }

    /// <summary>
    /// The <c language="text">show_24_hour_time</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    [JsonPropertyName("show_24_hour_time")]
    public bool? Show24HourTime { get; init; }

    /// <summary>
    /// The first day of the week in the web interface, from 0 for Sunday to 6 for Saturday, or null for the default of the system.
    /// </summary>
    /// <example>1</example>
    public long? StartOfWeek { get; init; }

    /// <summary>
    /// The <c language="text">two_factor_secret</c> property of the AzuraCast API.
    /// </summary>
    /// <example>A1B2C3D4</example>
    public string? TwoFactorSecret { get; init; }

    /// <summary>
    /// The <c language="text">created_at</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The <c language="text">updated_at</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The <c language="text">roles</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastUserRole> Roles
    {
        get;
        init => field = value ?? [];
    } = [];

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
    /// Whether this user record represents the currently logged-in user.
    /// </summary>
    /// <example>true</example>
    public required bool IsMe { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", Email = {Email}");
        builder.Append(CultureInfo.CurrentCulture, $", Name = {Name}");
        builder.Append(CultureInfo.CurrentCulture, $", Locale = {Locale}");
        builder.Append(CultureInfo.CurrentCulture, $", Show24HourTime = {Show24HourTime}");
        builder.Append(CultureInfo.CurrentCulture, $", StartOfWeek = {StartOfWeek}");
        builder.Append(CultureInfo.CurrentCulture, $", CreatedAt = {CreatedAt}");
        builder.Append(CultureInfo.CurrentCulture, $", UpdatedAt = {UpdatedAt}");
        builder.Append(CultureInfo.CurrentCulture, $", Roles = {Roles}");
        builder.Append(CultureInfo.CurrentCulture, $", Links = {Links}");
        builder.Append(CultureInfo.CurrentCulture, $", IsMe = {IsMe}");
        return true;
    }
}
