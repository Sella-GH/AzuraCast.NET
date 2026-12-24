// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The body of a request that creates a <c language="text">StationPlaylist</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationPlaylistCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Test Playlist</example>
    public string? Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    /// <example>A playlist containing my favorite songs</example>
    public string? Description
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">type</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistType? Type
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">source</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistSource? Source
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">order</c> property of the AzuraCast API.
    /// </summary>
    public AzuraCastPlaylistOrder? Order
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">remote_url</c> property of the AzuraCast API.
    /// </summary>
    /// <example>https://remote-url.example.com/stream.mp3</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? RemoteUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">remote_type</c> property of the AzuraCast API.
    /// </summary>
    /// <example>stream</example>
    public AzuraCastPlaylistRemoteType? RemoteType
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The total time (in seconds) that Liquidsoap should buffer remote URL streams.
    /// </summary>
    /// <example>0</example>
    public long? RemoteBuffer
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// The <c language="text">is_enabled</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool? IsEnabled
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// If yes, do not send jingle metadata to AutoDJ or trigger web hooks.
    /// </summary>
    /// <example>false</example>
    public bool? IsJingle
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// The <c language="text">play_per_songs</c> property of the AzuraCast API.
    /// </summary>
    /// <example>5</example>
    public long? PlayPerSongs
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// The <c language="text">play_per_minutes</c> property of the AzuraCast API.
    /// </summary>
    /// <example>120</example>
    public long? PlayPerMinutes
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// The <c language="text">play_per_hour_minute</c> property of the AzuraCast API.
    /// </summary>
    /// <example>15</example>
    public long? PlayPerHourMinute
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    /// <summary>
    /// The relative weight of the playlist.
    /// </summary>
    /// <remarks>
    /// Larger numbers play more often than playlists with lower number weights.
    /// </remarks>
    /// <example>3</example>
    public long? Weight
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(13);
        }
    }

    /// <summary>
    /// The <c language="text">include_in_requests</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool? IncludeInRequests
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(14);
        }
    }

    /// <summary>
    /// Whether this playlist's media is included in 'on demand' download/streaming if enabled.
    /// </summary>
    /// <example>true</example>
    public bool? IncludeInOnDemand
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(15);
        }
    }

    /// <summary>
    /// The options of the AzuraCast backend for the playlist.
    /// </summary>
    [JsonConverter(typeof(AzuraCastLenientEnumListConverter<AzuraCastPlaylistBackendOption>))]
    public IReadOnlyList<AzuraCastPlaylistBackendOption>? BackendOptions
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(16);
        }
    }

    /// <summary>
    /// The <c language="text">avoid_duplicates</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool? AvoidDuplicates
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(17);
        }
    }

    /// <summary>
    /// Don't reset this playlist's queue when the station is restarted or its configuration is rewritten.
    /// </summary>
    /// <example>false</example>
    public bool? PreserveQueueOnRestart
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(18);
        }
    }

    /// <summary>
    /// The time windows of the schedule of the playlist.
    /// </summary>
    /// <remarks>
    /// A request that sends the list replaces the schedule, so the server deletes every window that the list does not name by its ID, and a request without the list or with null keeps the schedule.
    /// </remarks>
    public IReadOnlyList<AzuraCastStationScheduleRequest>? ScheduleItems
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(19);
        }
    }

    /// <summary>
    /// The <c language="text">queue_reset_at</c> property of the AzuraCast API.
    /// </summary>
    public DateTimeOffset? QueueResetAt
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(20);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "name" => _setProperties.IsMarked(0),
            "description" => _setProperties.IsMarked(1),
            "type" => _setProperties.IsMarked(2),
            "source" => _setProperties.IsMarked(3),
            "order" => _setProperties.IsMarked(4),
            "remote_url" => _setProperties.IsMarked(5),
            "remote_type" => _setProperties.IsMarked(6),
            "remote_buffer" => _setProperties.IsMarked(7),
            "is_enabled" => _setProperties.IsMarked(8),
            "is_jingle" => _setProperties.IsMarked(9),
            "play_per_songs" => _setProperties.IsMarked(10),
            "play_per_minutes" => _setProperties.IsMarked(11),
            "play_per_hour_minute" => _setProperties.IsMarked(12),
            "weight" => _setProperties.IsMarked(13),
            "include_in_requests" => _setProperties.IsMarked(14),
            "include_in_on_demand" => _setProperties.IsMarked(15),
            "backend_options" => _setProperties.IsMarked(16),
            "avoid_duplicates" => _setProperties.IsMarked(17),
            "preserve_queue_on_restart" => _setProperties.IsMarked(18),
            "schedule_items" => _setProperties.IsMarked(19),
            "queue_reset_at" => _setProperties.IsMarked(20),
            _ => true
        };
}
