// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The <c language="text">Api_Account_Me</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountMe
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">email</c> property of the AzuraCast API.
    /// </summary>
    public required string Email { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The <c language="text">locale</c> property of the AzuraCast API.
    /// </summary>
    public string? Locale { get; init; }

    /// <summary>
    /// The <c language="text">show_24_hour_time</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("show_24_hour_time")]
    public bool? Show24HourTime { get; init; }

    /// <summary>
    /// The first day of the week in the web interface, from 0 for Sunday to 6 for Saturday, or null for the default of the system.
    /// </summary>
    public long? StartOfWeek { get; init; }

    /// <summary>
    /// The <c language="text">roles</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastAccountMeRole> Roles { get; init; }

    /// <summary>
    /// The avatar URLs of the account and the service that serves them.
    /// </summary>
    public required AzuraCastAccountAvatar Avatar { get; init; }
}
