// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Globalization;
using System.Text;

namespace AzuraCast.Api.Stations.Broadcasting;

/// <summary>
/// The <c language="text">Api_Station_LiquidsoapConfigArea</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationLiquidsoapConfigArea
{
    /// <summary>
    /// True for an editable section (field_name is set), false for generated configuration (markup is set).
    /// </summary>
    public required bool IsField { get; init; }

    /// <summary>
    /// The <c language="text">field_name</c> property of the AzuraCast API.
    /// </summary>
    public string FieldName
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">markup</c> property of the AzuraCast API.
    /// </summary>
    public string Markup
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"IsField = {IsField}");
        builder.Append(CultureInfo.CurrentCulture, $", FieldName = {FieldName}");
        return true;
    }
}
