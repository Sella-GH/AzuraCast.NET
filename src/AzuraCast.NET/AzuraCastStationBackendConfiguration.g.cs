// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationBackendConfiguration</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationBackendConfiguration
{
    /// <summary>
    /// The <c language="text">charset</c> property of the AzuraCast API.
    /// </summary>
    public string Charset
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">dj_port</c> property of the AzuraCast API.
    /// </summary>
    public long? DjPort { get; init; }

    /// <summary>
    /// The <c language="text">telnet_port</c> property of the AzuraCast API.
    /// </summary>
    public long? TelnetPort { get; init; }

    /// <summary>
    /// The <c language="text">record_streams</c> property of the AzuraCast API.
    /// </summary>
    public bool RecordStreams { get; init; }

    /// <summary>
    /// The format of the recordings: mp3, ogg, aac, opus or flac.
    /// </summary>
    /// <remarks>
    /// The server drops any other value without an error.
    /// </remarks>
    public string RecordStreamsFormat
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">record_streams_bitrate</c> property of the AzuraCast API.
    /// </summary>
    public long RecordStreamsBitrate { get; init; }

    /// <summary>
    /// The <c language="text">use_manual_autodj</c> property of the AzuraCast API.
    /// </summary>
    public bool UseManualAutodj { get; init; }

    /// <summary>
    /// Reset the internal queue of sequential playlists when the station is restarted or its configuration is rewritten.
    /// </summary>
    /// <example>false</example>
    public bool ResetSequentialQueuesOnRestart { get; init; }

    /// <summary>
    /// The <c language="text">autodj_queue_length</c> property of the AzuraCast API.
    /// </summary>
    public long AutodjQueueLength { get; init; }

    /// <summary>
    /// The <c language="text">dj_mount_point</c> property of the AzuraCast API.
    /// </summary>
    public string DjMountPoint
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">dj_buffer</c> property of the AzuraCast API.
    /// </summary>
    public long DjBuffer { get; init; }

    /// <summary>
    /// The audio processing of the station.
    /// </summary>
    public AzuraCastAudioProcessingMethod AudioProcessingMethod { get; init; }

    /// <summary>
    /// The <c language="text">post_processing_include_live</c> property of the AzuraCast API.
    /// </summary>
    public bool PostProcessingIncludeLive { get; init; }

    /// <summary>
    /// The <c language="text">stereo_tool_license_key</c> property of the AzuraCast API.
    /// </summary>
    public string? StereoToolLicenseKey { get; init; }

    /// <summary>
    /// The <c language="text">stereo_tool_configuration_path</c> property of the AzuraCast API.
    /// </summary>
    public string? StereoToolConfigurationPath { get; init; }

    /// <summary>
    /// The preset of master_me.
    /// </summary>
    public AzuraCastMasterMePreset? MasterMePreset { get; init; }

    /// <summary>
    /// The <c language="text">master_me_loudness_target</c> property of the AzuraCast API.
    /// </summary>
    public long MasterMeLoudnessTarget { get; init; }

    /// <summary>
    /// The <c language="text">enable_replaygain_metadata</c> property of the AzuraCast API.
    /// </summary>
    public bool EnableReplaygainMetadata { get; init; }

    /// <summary>
    /// The kind of crossfade.
    /// </summary>
    /// <remarks>
    /// A request cannot clear it with null, which fails, so send <c language="text">NotSet</c>, the empty text, instead.
    /// The library reads a value that it does not know as <c language="text">NotSet</c>, because the server stores the value without a check and treats it like the empty text.
    /// </remarks>
    [JsonConverter(typeof(AzuraCastLenientEnumConverter<AzuraCastCrossfadeMode>))]
    public AzuraCastCrossfadeMode CrossfadeType { get; init; }

    /// <summary>
    /// The <c language="text">crossfade</c> property of the AzuraCast API.
    /// </summary>
    public double Crossfade { get; init; }

    /// <summary>
    /// The dB level above which a track is considered 'loud' ('high' parameter in 'cross.smart').
    /// </summary>
    public double CrossfadeSmartHigh { get; init; }

    /// <summary>
    /// The dB level below which a track is considered 'quiet' ('medium' parameter in 'cross.smart').
    /// </summary>
    public double CrossfadeSmartMedium { get; init; }

    /// <summary>
    /// The dB difference above which two tracks are considered too different to overlap ('margin' parameter in 'cross.smart').
    /// </summary>
    public double CrossfadeSmartMargin { get; init; }

    /// <summary>
    /// The time range (in minutes) of the song history that duplicate prevention checks tracks and titles against, also applies to artists when duplicate_prevention_artist_time_range is not set.
    /// </summary>
    /// <example>120</example>
    public long DuplicatePreventionTimeRange { get; init; }

    /// <summary>
    /// The time range (in minutes) of the song history that duplicate prevention checks artists against, uses duplicate_prevention_time_range if set to null.
    /// </summary>
    /// <example>120</example>
    public long? DuplicatePreventionArtistTimeRange { get; init; }

    /// <summary>
    /// What Liquidsoap is tuned for.
    /// </summary>
    public AzuraCastStationBackendPerformanceMode PerformanceMode { get; init; }

    /// <summary>
    /// The <c language="text">hls_segment_length</c> property of the AzuraCast API.
    /// </summary>
    public long HlsSegmentLength { get; init; }

    /// <summary>
    /// The <c language="text">hls_segments_in_playlist</c> property of the AzuraCast API.
    /// </summary>
    public long HlsSegmentsInPlaylist { get; init; }

    /// <summary>
    /// The <c language="text">hls_segments_overhead</c> property of the AzuraCast API.
    /// </summary>
    public long HlsSegmentsOverhead { get; init; }

    /// <summary>
    /// The <c language="text">hls_enable_on_public_player</c> property of the AzuraCast API.
    /// </summary>
    public bool HlsEnableOnPublicPlayer { get; init; }

    /// <summary>
    /// The <c language="text">hls_is_default</c> property of the AzuraCast API.
    /// </summary>
    public bool HlsIsDefault { get; init; }

    /// <summary>
    /// The <c language="text">live_broadcast_text</c> property of the AzuraCast API.
    /// </summary>
    public string LiveBroadcastText
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">enable_auto_cue</c> property of the AzuraCast API.
    /// </summary>
    public bool EnableAutoCue { get; init; }

    /// <summary>
    /// The <c language="text">write_playlists_to_liquidsoap</c> property of the AzuraCast API.
    /// </summary>
    public bool WritePlaylistsToLiquidsoap { get; init; }

    /// <summary>
    /// The <c language="text">share_encoders</c> property of the AzuraCast API.
    /// </summary>
    public bool ShareEncoders { get; init; }

    /// <summary>
    /// Custom Liquidsoap Configuration: Top Section.
    /// </summary>
    public string? CustomConfigTop { get; init; }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Playlists Section.
    /// </summary>
    public string? CustomConfigPrePlaylists { get; init; }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Live Section.
    /// </summary>
    public string? CustomConfigPreLive { get; init; }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Fade Section.
    /// </summary>
    public string? CustomConfigPreFade { get; init; }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Broadcast Section.
    /// </summary>
    public string? CustomConfig { get; init; }

    /// <summary>
    /// Custom Liquidsoap Configuration: Post-Broadcast Section.
    /// </summary>
    public string? CustomConfigBottom { get; init; }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "The method has one statement for each property of the record, and the AzuraCast API sets how many there are (2026-12-25).")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Charset = {Charset}");
        builder.Append(CultureInfo.CurrentCulture, $", DjPort = {DjPort}");
        builder.Append(CultureInfo.CurrentCulture, $", TelnetPort = {TelnetPort}");
        builder.Append(CultureInfo.CurrentCulture, $", RecordStreams = {RecordStreams}");
        builder.Append(CultureInfo.CurrentCulture, $", RecordStreamsFormat = {RecordStreamsFormat}");
        builder.Append(CultureInfo.CurrentCulture, $", RecordStreamsBitrate = {RecordStreamsBitrate}");
        builder.Append(CultureInfo.CurrentCulture, $", UseManualAutodj = {UseManualAutodj}");
        builder.Append(CultureInfo.CurrentCulture, $", ResetSequentialQueuesOnRestart = {ResetSequentialQueuesOnRestart}");
        builder.Append(CultureInfo.CurrentCulture, $", AutodjQueueLength = {AutodjQueueLength}");
        builder.Append(CultureInfo.CurrentCulture, $", DjMountPoint = {DjMountPoint}");
        builder.Append(CultureInfo.CurrentCulture, $", DjBuffer = {DjBuffer}");
        builder.Append(CultureInfo.CurrentCulture, $", AudioProcessingMethod = {AudioProcessingMethod}");
        builder.Append(CultureInfo.CurrentCulture, $", PostProcessingIncludeLive = {PostProcessingIncludeLive}");
        builder.Append(CultureInfo.CurrentCulture, $", StereoToolConfigurationPath = {StereoToolConfigurationPath}");
        builder.Append(CultureInfo.CurrentCulture, $", MasterMePreset = {MasterMePreset}");
        builder.Append(CultureInfo.CurrentCulture, $", MasterMeLoudnessTarget = {MasterMeLoudnessTarget}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableReplaygainMetadata = {EnableReplaygainMetadata}");
        builder.Append(CultureInfo.CurrentCulture, $", CrossfadeType = {CrossfadeType}");
        builder.Append(CultureInfo.CurrentCulture, $", Crossfade = {Crossfade}");
        builder.Append(CultureInfo.CurrentCulture, $", CrossfadeSmartHigh = {CrossfadeSmartHigh}");
        builder.Append(CultureInfo.CurrentCulture, $", CrossfadeSmartMedium = {CrossfadeSmartMedium}");
        builder.Append(CultureInfo.CurrentCulture, $", CrossfadeSmartMargin = {CrossfadeSmartMargin}");
        builder.Append(CultureInfo.CurrentCulture, $", DuplicatePreventionTimeRange = {DuplicatePreventionTimeRange}");
        builder.Append(CultureInfo.CurrentCulture, $", DuplicatePreventionArtistTimeRange = {DuplicatePreventionArtistTimeRange}");
        builder.Append(CultureInfo.CurrentCulture, $", PerformanceMode = {PerformanceMode}");
        builder.Append(CultureInfo.CurrentCulture, $", HlsSegmentLength = {HlsSegmentLength}");
        builder.Append(CultureInfo.CurrentCulture, $", HlsSegmentsInPlaylist = {HlsSegmentsInPlaylist}");
        builder.Append(CultureInfo.CurrentCulture, $", HlsSegmentsOverhead = {HlsSegmentsOverhead}");
        builder.Append(CultureInfo.CurrentCulture, $", HlsEnableOnPublicPlayer = {HlsEnableOnPublicPlayer}");
        builder.Append(CultureInfo.CurrentCulture, $", HlsIsDefault = {HlsIsDefault}");
        builder.Append(CultureInfo.CurrentCulture, $", LiveBroadcastText = {LiveBroadcastText}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableAutoCue = {EnableAutoCue}");
        builder.Append(CultureInfo.CurrentCulture, $", WritePlaylistsToLiquidsoap = {WritePlaylistsToLiquidsoap}");
        builder.Append(CultureInfo.CurrentCulture, $", ShareEncoders = {ShareEncoders}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomConfigTop = {CustomConfigTop}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomConfigPrePlaylists = {CustomConfigPrePlaylists}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomConfigPreLive = {CustomConfigPreLive}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomConfigPreFade = {CustomConfigPreFade}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomConfig = {CustomConfig}");
        builder.Append(CultureInfo.CurrentCulture, $", CustomConfigBottom = {CustomConfigBottom}");
        return true;
    }
}
