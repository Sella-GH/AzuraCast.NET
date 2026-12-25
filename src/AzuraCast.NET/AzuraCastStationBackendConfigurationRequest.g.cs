// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">StationBackendConfiguration</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastStationBackendConfigurationRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">charset</c> property of the AzuraCast API.
    /// </summary>
    public string? Charset
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">dj_port</c> property of the AzuraCast API.
    /// </summary>
    public long? DjPort
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">telnet_port</c> property of the AzuraCast API.
    /// </summary>
    public long? TelnetPort
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">record_streams</c> property of the AzuraCast API.
    /// </summary>
    public bool? RecordStreams
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The format of the recordings: mp3, ogg, aac, opus or flac.
    /// </summary>
    /// <remarks>
    /// The server drops any other value without an error.
    /// </remarks>
    public string? RecordStreamsFormat
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">record_streams_bitrate</c> property of the AzuraCast API.
    /// </summary>
    public long? RecordStreamsBitrate
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">use_manual_autodj</c> property of the AzuraCast API.
    /// </summary>
    public bool? UseManualAutodj
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// Reset the internal queue of sequential playlists when the station is restarted or its configuration is rewritten.
    /// </summary>
    /// <example>false</example>
    public bool? ResetSequentialQueuesOnRestart
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">autodj_queue_length</c> property of the AzuraCast API.
    /// </summary>
    public long? AutodjQueueLength
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// The <c language="text">dj_mount_point</c> property of the AzuraCast API.
    /// </summary>
    public string? DjMountPoint
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">dj_buffer</c> property of the AzuraCast API.
    /// </summary>
    public long? DjBuffer
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// The audio processing of the station.
    /// </summary>
    public AzuraCastAudioProcessingMethod? AudioProcessingMethod
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The <c language="text">post_processing_include_live</c> property of the AzuraCast API.
    /// </summary>
    public bool? PostProcessingIncludeLive
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    /// <summary>
    /// The <c language="text">stereo_tool_license_key</c> property of the AzuraCast API.
    /// </summary>
    public string? StereoToolLicenseKey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(13);
        }
    }

    /// <summary>
    /// The <c language="text">stereo_tool_configuration_path</c> property of the AzuraCast API.
    /// </summary>
    public string? StereoToolConfigurationPath
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(14);
        }
    }

    /// <summary>
    /// The preset of master_me.
    /// </summary>
    public AzuraCastMasterMePreset? MasterMePreset
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(15);
        }
    }

    /// <summary>
    /// The <c language="text">master_me_loudness_target</c> property of the AzuraCast API.
    /// </summary>
    public long? MasterMeLoudnessTarget
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(16);
        }
    }

    /// <summary>
    /// The <c language="text">enable_replaygain_metadata</c> property of the AzuraCast API.
    /// </summary>
    public bool? EnableReplaygainMetadata
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(17);
        }
    }

    /// <summary>
    /// The kind of crossfade.
    /// </summary>
    /// <remarks>
    /// A request cannot clear it with null, which fails, so send <c language="text">NotSet</c>, the empty text, instead.
    /// </remarks>
    public AzuraCastCrossfadeMode? CrossfadeType
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(18);
        }
    }

    /// <summary>
    /// The <c language="text">crossfade</c> property of the AzuraCast API.
    /// </summary>
    public double? Crossfade
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(19);
        }
    }

    /// <summary>
    /// The dB level above which a track is considered 'loud' ('high' parameter in 'cross.smart').
    /// </summary>
    public double? CrossfadeSmartHigh
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(20);
        }
    }

    /// <summary>
    /// The dB level below which a track is considered 'quiet' ('medium' parameter in 'cross.smart').
    /// </summary>
    public double? CrossfadeSmartMedium
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(21);
        }
    }

    /// <summary>
    /// The dB difference above which two tracks are considered too different to overlap ('margin' parameter in 'cross.smart').
    /// </summary>
    public double? CrossfadeSmartMargin
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(22);
        }
    }

    /// <summary>
    /// The time range (in minutes) of the song history that duplicate prevention checks tracks and titles against, also applies to artists when duplicate_prevention_artist_time_range is not set.
    /// </summary>
    /// <example>120</example>
    public long? DuplicatePreventionTimeRange
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(23);
        }
    }

    /// <summary>
    /// The time range (in minutes) of the song history that duplicate prevention checks artists against, uses duplicate_prevention_time_range if set to null.
    /// </summary>
    /// <example>120</example>
    public long? DuplicatePreventionArtistTimeRange
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(24);
        }
    }

    /// <summary>
    /// What Liquidsoap is tuned for.
    /// </summary>
    public AzuraCastStationBackendPerformanceMode? PerformanceMode
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(25);
        }
    }

    /// <summary>
    /// The <c language="text">hls_segment_length</c> property of the AzuraCast API.
    /// </summary>
    public long? HlsSegmentLength
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(26);
        }
    }

    /// <summary>
    /// The <c language="text">hls_segments_in_playlist</c> property of the AzuraCast API.
    /// </summary>
    public long? HlsSegmentsInPlaylist
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(27);
        }
    }

    /// <summary>
    /// The <c language="text">hls_segments_overhead</c> property of the AzuraCast API.
    /// </summary>
    public long? HlsSegmentsOverhead
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(28);
        }
    }

    /// <summary>
    /// The <c language="text">hls_enable_on_public_player</c> property of the AzuraCast API.
    /// </summary>
    public bool? HlsEnableOnPublicPlayer
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(29);
        }
    }

    /// <summary>
    /// The <c language="text">hls_is_default</c> property of the AzuraCast API.
    /// </summary>
    public bool? HlsIsDefault
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(30);
        }
    }

    /// <summary>
    /// The <c language="text">live_broadcast_text</c> property of the AzuraCast API.
    /// </summary>
    public string? LiveBroadcastText
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(31);
        }
    }

    /// <summary>
    /// The <c language="text">enable_auto_cue</c> property of the AzuraCast API.
    /// </summary>
    public bool? EnableAutoCue
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(32);
        }
    }

    /// <summary>
    /// The <c language="text">write_playlists_to_liquidsoap</c> property of the AzuraCast API.
    /// </summary>
    public bool? WritePlaylistsToLiquidsoap
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(33);
        }
    }

    /// <summary>
    /// The <c language="text">share_encoders</c> property of the AzuraCast API.
    /// </summary>
    public bool? ShareEncoders
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(34);
        }
    }

    /// <summary>
    /// Custom Liquidsoap Configuration: Top Section.
    /// </summary>
    public string? CustomConfigTop
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(35);
        }
    }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Playlists Section.
    /// </summary>
    public string? CustomConfigPrePlaylists
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(36);
        }
    }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Live Section.
    /// </summary>
    public string? CustomConfigPreLive
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(37);
        }
    }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Fade Section.
    /// </summary>
    public string? CustomConfigPreFade
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(38);
        }
    }

    /// <summary>
    /// Custom Liquidsoap Configuration: Pre-Broadcast Section.
    /// </summary>
    public string? CustomConfig
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(39);
        }
    }

    /// <summary>
    /// Custom Liquidsoap Configuration: Post-Broadcast Section.
    /// </summary>
    public string? CustomConfigBottom
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(40);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "charset" => _setProperties.IsMarked(0),
            "dj_port" => _setProperties.IsMarked(1),
            "telnet_port" => _setProperties.IsMarked(2),
            "record_streams" => _setProperties.IsMarked(3),
            "record_streams_format" => _setProperties.IsMarked(4),
            "record_streams_bitrate" => _setProperties.IsMarked(5),
            "use_manual_autodj" => _setProperties.IsMarked(6),
            "reset_sequential_queues_on_restart" => _setProperties.IsMarked(7),
            "autodj_queue_length" => _setProperties.IsMarked(8),
            "dj_mount_point" => _setProperties.IsMarked(9),
            "dj_buffer" => _setProperties.IsMarked(10),
            "audio_processing_method" => _setProperties.IsMarked(11),
            "post_processing_include_live" => _setProperties.IsMarked(12),
            "stereo_tool_license_key" => _setProperties.IsMarked(13),
            "stereo_tool_configuration_path" => _setProperties.IsMarked(14),
            "master_me_preset" => _setProperties.IsMarked(15),
            "master_me_loudness_target" => _setProperties.IsMarked(16),
            "enable_replaygain_metadata" => _setProperties.IsMarked(17),
            "crossfade_type" => _setProperties.IsMarked(18),
            "crossfade" => _setProperties.IsMarked(19),
            "crossfade_smart_high" => _setProperties.IsMarked(20),
            "crossfade_smart_medium" => _setProperties.IsMarked(21),
            "crossfade_smart_margin" => _setProperties.IsMarked(22),
            "duplicate_prevention_time_range" => _setProperties.IsMarked(23),
            "duplicate_prevention_artist_time_range" => _setProperties.IsMarked(24),
            "performance_mode" => _setProperties.IsMarked(25),
            "hls_segment_length" => _setProperties.IsMarked(26),
            "hls_segments_in_playlist" => _setProperties.IsMarked(27),
            "hls_segments_overhead" => _setProperties.IsMarked(28),
            "hls_enable_on_public_player" => _setProperties.IsMarked(29),
            "hls_is_default" => _setProperties.IsMarked(30),
            "live_broadcast_text" => _setProperties.IsMarked(31),
            "enable_auto_cue" => _setProperties.IsMarked(32),
            "write_playlists_to_liquidsoap" => _setProperties.IsMarked(33),
            "share_encoders" => _setProperties.IsMarked(34),
            "custom_config_top" => _setProperties.IsMarked(35),
            "custom_config_pre_playlists" => _setProperties.IsMarked(36),
            "custom_config_pre_live" => _setProperties.IsMarked(37),
            "custom_config_pre_fade" => _setProperties.IsMarked(38),
            "custom_config" => _setProperties.IsMarked(39),
            "custom_config_bottom" => _setProperties.IsMarked(40),
            _ => true
        };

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
