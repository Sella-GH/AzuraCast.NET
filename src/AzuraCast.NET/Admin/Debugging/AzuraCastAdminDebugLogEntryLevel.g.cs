// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The severity of a log entry, as a Monolog level number.
/// </summary>
[JsonConverter(typeof(JsonNumberEnumConverter<AzuraCastAdminDebugLogEntryLevel>))]
[SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "The members are the numbers that the AzuraCast API sends, and the API has no zero for this enum (2026-12-13).")]
public enum AzuraCastAdminDebugLogEntryLevel
{
    /// <summary>
    /// Detailed information for debugging.
    /// </summary>
    Debug = 100,

    /// <summary>
    /// An interesting event, such as a normal step of a task.
    /// </summary>
    Info = 200,

    /// <summary>
    /// A normal but significant event.
    /// </summary>
    Notice = 250,

    /// <summary>
    /// An exceptional occurrence that is not an error.
    /// </summary>
    Warning = 300,

    /// <summary>
    /// A runtime error that does not need immediate action.
    /// </summary>
    Error = 400,

    /// <summary>
    /// A critical condition, such as an unavailable component.
    /// </summary>
    Critical = 500,

    /// <summary>
    /// A condition that needs action immediately.
    /// </summary>
    Alert = 550,

    /// <summary>
    /// A condition that makes the system unusable.
    /// </summary>
    Emergency = 600
}
