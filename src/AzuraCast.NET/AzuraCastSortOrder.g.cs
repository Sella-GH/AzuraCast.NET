// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The direction in which a list is sorted.
/// </summary>
public enum AzuraCastSortOrder
{
    /// <summary>
    /// From the lowest value to the highest, and a text from A to Z.
    /// </summary>
    [JsonStringEnumMemberName("asc")]
    Ascending,

    /// <summary>
    /// From the highest value to the lowest, and a text from Z to A.
    /// </summary>
    [JsonStringEnumMemberName("desc")]
    Descending
}
