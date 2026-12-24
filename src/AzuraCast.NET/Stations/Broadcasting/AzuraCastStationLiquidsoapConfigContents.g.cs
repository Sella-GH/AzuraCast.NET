// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Stations.Broadcasting;

/// <summary>
/// The custom sections of the Liquidsoap configuration of a station.
/// </summary>
public sealed record class AzuraCastStationLiquidsoapConfigContents
{
    /// <summary>
    /// The <c language="text">custom_config_top</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigTop { get; init; }

    /// <summary>
    /// The <c language="text">custom_config_pre_playlists</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigPrePlaylists { get; init; }

    /// <summary>
    /// The <c language="text">custom_config_pre_fade</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigPreFade { get; init; }

    /// <summary>
    /// The <c language="text">custom_config_pre_live</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigPreLive { get; init; }

    /// <summary>
    /// The <c language="text">custom_config</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfig { get; init; }

    /// <summary>
    /// The <c language="text">custom_config_bottom</c> property of the AzuraCast API.
    /// </summary>
    public string? CustomConfigBottom { get; init; }
}
