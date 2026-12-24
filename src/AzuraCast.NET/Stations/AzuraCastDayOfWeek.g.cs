// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace AzuraCast.Api.Stations;

/// <summary>
/// A day of the week as an ISO-8601 number (1 for Monday, 7 for Sunday).
/// </summary>
[JsonConverter(typeof(JsonNumberEnumConverter<AzuraCastDayOfWeek>))]
[SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "The members are the numbers that the AzuraCast API sends, and the API has no zero for this enum (2026-12-13).")]
public enum AzuraCastDayOfWeek
{
    /// <summary>
    /// Monday, day 1 of the ISO-8601 week.
    /// </summary>
    Monday = 1,

    /// <summary>
    /// Tuesday, day 2 of the ISO-8601 week.
    /// </summary>
    Tuesday = 2,

    /// <summary>
    /// Wednesday, day 3 of the ISO-8601 week.
    /// </summary>
    Wednesday = 3,

    /// <summary>
    /// Thursday, day 4 of the ISO-8601 week.
    /// </summary>
    Thursday = 4,

    /// <summary>
    /// Friday, day 5 of the ISO-8601 week.
    /// </summary>
    Friday = 5,

    /// <summary>
    /// Saturday, day 6 of the ISO-8601 week.
    /// </summary>
    Saturday = 6,

    /// <summary>
    /// Sunday, day 7 of the ISO-8601 week.
    /// </summary>
    Sunday = 7
}
