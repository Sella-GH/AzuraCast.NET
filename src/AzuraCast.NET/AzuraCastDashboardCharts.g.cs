// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Dashboard_Charts</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastDashboardCharts
{
    /// <summary>
    /// The <c language="text">average</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastDashboardChartSet Average { get; init; }

    /// <summary>
    /// The <c language="text">unique</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastDashboardChartSet Unique { get; init; }
}
