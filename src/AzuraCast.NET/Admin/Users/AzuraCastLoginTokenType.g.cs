// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The purpose of a login token.
/// </summary>
public enum AzuraCastLoginTokenType
{
    /// <summary>
    /// A token that opens the account recovery page, where the user sets a new password.
    /// </summary>
    [JsonStringEnumMemberName("reset_password")]
    ResetPassword,

    /// <summary>
    /// A token that logs the user in directly and leads to the dashboard.
    /// </summary>
    [JsonStringEnumMemberName("login")]
    Login
}
