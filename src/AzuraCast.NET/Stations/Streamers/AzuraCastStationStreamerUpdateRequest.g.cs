// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The body of a request that updates a <c language="text">StationStreamer</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationStreamerUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">streamer_username</c> property of the AzuraCast API.
    /// </summary>
    /// <example>dj_test</example>
    public string? StreamerUsername
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The <c language="text">streamer_password</c> property of the AzuraCast API.
    /// </summary>
    public string? StreamerPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The <c language="text">display_name</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Test DJ</example>
    public string? DisplayName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// The <c language="text">comments</c> property of the AzuraCast API.
    /// </summary>
    /// <example>This is a test DJ account.</example>
    public string? Comments
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// The <c language="text">is_active</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public bool? IsActive
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// The <c language="text">enforce_schedule</c> property of the AzuraCast API.
    /// </summary>
    /// <example>false</example>
    public bool? EnforceSchedule
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// The <c language="text">reactivate_at</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset? ReactivateAt
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// The time windows of the schedule of the streamer.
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
            _setProperties.Mark(7);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "streamer_username" => _setProperties.IsMarked(0),
            "streamer_password" => _setProperties.IsMarked(1),
            "display_name" => _setProperties.IsMarked(2),
            "comments" => _setProperties.IsMarked(3),
            "is_active" => _setProperties.IsMarked(4),
            "enforce_schedule" => _setProperties.IsMarked(5),
            "reactivate_at" => _setProperties.IsMarked(6),
            "schedule_items" => _setProperties.IsMarked(7),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"StreamerUsername = {StreamerUsername}");
        builder.Append(CultureInfo.CurrentCulture, $", DisplayName = {DisplayName}");
        builder.Append(CultureInfo.CurrentCulture, $", Comments = {Comments}");
        builder.Append(CultureInfo.CurrentCulture, $", IsActive = {IsActive}");
        builder.Append(CultureInfo.CurrentCulture, $", EnforceSchedule = {EnforceSchedule}");
        builder.Append(CultureInfo.CurrentCulture, $", ReactivateAt = {ReactivateAt}");
        builder.Append(CultureInfo.CurrentCulture, $", ScheduleItems = {ScheduleItems}");
        return true;
    }
}
