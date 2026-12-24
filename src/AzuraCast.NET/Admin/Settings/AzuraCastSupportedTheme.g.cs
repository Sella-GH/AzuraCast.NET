// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Settings;

/// <summary>
/// The base theme of the public pages and the login page.
/// </summary>
public enum AzuraCastSupportedTheme
{
    /// <summary>
    /// The theme that follows the system default of the browser.
    /// </summary>
    [JsonStringEnumMemberName("browser")]
    Browser,

    /// <summary>
    /// The light theme.
    /// </summary>
    [JsonStringEnumMemberName("light")]
    Light,

    /// <summary>
    /// The dark theme.
    /// </summary>
    [JsonStringEnumMemberName("dark")]
    Dark
}
