// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

using AzuraCast.Api.PublicApi.NowPlaying;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The <c language="text">Api_Admin_Relay</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminRelay
{
    /// <summary>
    /// Station ID.
    /// </summary>
    /// <example>1</example>
    public long Id { get; init; }

    /// <summary>
    /// Station name.
    /// </summary>
    /// <example>AzuraTest Radio</example>
    public string? Name { get; init; }

    /// <summary>
    /// Station "short code", used for URL and folder paths.
    /// </summary>
    /// <example>azuratest_radio</example>
    public string? Shortcode { get; init; }

    /// <summary>
    /// Station description.
    /// </summary>
    /// <example>An AzuraCast station!</example>
    public string? Description { get; init; }

    /// <summary>
    /// Station homepage URL.
    /// </summary>
    /// <example>https://example.com/</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? Url { get; init; }

    /// <summary>
    /// The genre of the station.
    /// </summary>
    /// <example>Variety</example>
    public string? Genre { get; init; }

    /// <summary>
    /// Which broadcasting software (frontend) the station uses.
    /// </summary>
    /// <example>shoutcast2</example>
    public string? Type { get; init; }

    /// <summary>
    /// The port used by this station to serve its broadcasts.
    /// </summary>
    /// <example>8000</example>
    public long? Port { get; init; }

    /// <summary>
    /// The relay password for the frontend (if applicable).
    /// </summary>
    /// <example>p4ssw0rd</example>
    public string RelayPw
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The administrator password for the frontend (if applicable).
    /// </summary>
    /// <example>p4ssw0rd</example>
    public string AdminPw
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">mounts</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<AzuraCastNowPlayingStationMount> Mounts
    {
        get;
        init => field = value ?? [];
    } = [];

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Id = {Id}");
        builder.Append(CultureInfo.CurrentCulture, $", Name = {Name}");
        builder.Append(CultureInfo.CurrentCulture, $", Shortcode = {Shortcode}");
        builder.Append(CultureInfo.CurrentCulture, $", Description = {Description}");
        builder.Append(CultureInfo.CurrentCulture, $", Url = {Url}");
        builder.Append(CultureInfo.CurrentCulture, $", Genre = {Genre}");
        builder.Append(CultureInfo.CurrentCulture, $", Type = {Type}");
        builder.Append(CultureInfo.CurrentCulture, $", Port = {Port}");
        builder.Append(CultureInfo.CurrentCulture, $", Mounts = {Mounts}");
        return true;
    }
}
