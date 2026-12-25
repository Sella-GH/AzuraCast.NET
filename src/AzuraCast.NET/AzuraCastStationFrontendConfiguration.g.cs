// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationFrontendConfiguration</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationFrontendConfiguration
{
    /// <summary>
    /// The <c language="text">custom_config</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfig { get; init; }

    /// <summary>
    /// The <c language="text">source_pw</c> property of the AzuraCast API.
    /// </summary>
    public string SourcePw
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">admin_pw</c> property of the AzuraCast API.
    /// </summary>
    public string AdminPw
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">relay_pw</c> property of the AzuraCast API.
    /// </summary>
    public string RelayPw
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">streamer_pw</c> property of the AzuraCast API.
    /// </summary>
    public string StreamerPw
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">port</c> property of the AzuraCast API.
    /// </summary>
    public long? Port { get; init; }

    /// <summary>
    /// The <c language="text">max_listeners</c> property of the AzuraCast API.
    /// </summary>
    public long? MaxListeners { get; init; }

    /// <summary>
    /// The <c language="text">banned_ips</c> property of the AzuraCast API.
    /// </summary>
    public string? BannedIps { get; init; }

    /// <summary>
    /// The <c language="text">banned_user_agents</c> property of the AzuraCast API.
    /// </summary>
    public string? BannedUserAgents { get; init; }

    /// <summary>
    /// The <c language="text">banned_countries</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string>? BannedCountries { get; init; }

    /// <summary>
    /// The <c language="text">allowed_ips</c> property of the AzuraCast API.
    /// </summary>
    public string? AllowedIps { get; init; }

    /// <summary>
    /// The <c language="text">sc_license_id</c> property of the AzuraCast API.
    /// </summary>
    public string? ScLicenseId { get; init; }

    /// <summary>
    /// The <c language="text">sc_user_id</c> property of the AzuraCast API.
    /// </summary>
    public string? ScUserId { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"CustomConfig = {CustomConfig}");
        builder.Append(CultureInfo.CurrentCulture, $", Port = {Port}");
        builder.Append(CultureInfo.CurrentCulture, $", MaxListeners = {MaxListeners}");
        builder.Append(CultureInfo.CurrentCulture, $", BannedIps = {BannedIps}");
        builder.Append(CultureInfo.CurrentCulture, $", BannedUserAgents = {BannedUserAgents}");
        builder.Append(CultureInfo.CurrentCulture, $", BannedCountries = {BannedCountries}");
        builder.Append(CultureInfo.CurrentCulture, $", AllowedIps = {AllowedIps}");
        builder.Append(CultureInfo.CurrentCulture, $", ScUserId = {ScUserId}");
        return true;
    }
}
