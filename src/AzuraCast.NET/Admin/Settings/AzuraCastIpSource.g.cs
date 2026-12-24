// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Settings;

/// <summary>
/// The source from which AzuraCast reads the IP address of a remote user.
/// </summary>
public enum AzuraCastIpSource
{
    /// <summary>
    /// The address of the direct connection to the server.
    /// </summary>
    [JsonStringEnumMemberName("local")]
    Local,

    /// <summary>
    /// The address in the <c language="text">X-Forwarded-For</c> header, for servers behind a reverse proxy.
    /// </summary>
    [JsonStringEnumMemberName("xff")]
    XForwardedFor,

    /// <summary>
    /// The address in the <c language="text">CF-Connecting-IP</c> header that Cloudflare sets.
    /// </summary>
    [JsonStringEnumMemberName("cloudflare")]
    Cloudflare
}
