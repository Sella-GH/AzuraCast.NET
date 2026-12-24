// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The severity of a notification that AzuraCast shows to a user.
/// </summary>
public enum AzuraCastFlashLevel
{
    /// <summary>
    /// A notification that reports success.
    /// </summary>
    [JsonStringEnumMemberName("success")]
    Success,

    /// <summary>
    /// A notification that warns the user.
    /// </summary>
    [JsonStringEnumMemberName("warning")]
    Warning,

    /// <summary>
    /// A notification that reports an error.
    /// </summary>
    [JsonStringEnumMemberName("danger")]
    Error,

    /// <summary>
    /// A notification that only informs the user.
    /// </summary>
    [JsonStringEnumMemberName("info")]
    Info
}
