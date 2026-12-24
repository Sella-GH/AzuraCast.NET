// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The kind of change that an audit log entry records.
/// </summary>
[JsonConverter(typeof(JsonNumberEnumConverter<AzuraCastAuditLogOperation>))]
[SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "The members are the numbers that the AzuraCast API sends, and the API has no zero for this enum (2026-12-13).")]
public enum AzuraCastAuditLogOperation
{
    /// <summary>
    /// A change that created a record.
    /// </summary>
    Insert = 1,

    /// <summary>
    /// A change that modified an existing record.
    /// </summary>
    Update = 2,

    /// <summary>
    /// A change that removed a record.
    /// </summary>
    Delete = 3
}
