using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Tests;

/// <summary>
/// The frames of the recorded live feed and the variations of them that a test builds by hand: another station, another offset, other triggers.
/// </summary>
internal static partial class LiveFeedFrames
{
    public const string ConnectQuery = "%7B%22subs%22%3A%7B%22station%3Astation_1%22%3A%7B%22recover%22%3Atrue%7D%7D%7D";
    private const string RecordedFeed = "public-nowplaying-live-station-1";
    private const string RecordedNowPlaying = "nowplaying-1";

    /// <summary>
    /// Gets the recorded feed, a connect message with the last publication of the station, three publications and a ping.
    /// </summary>
    public static RecordedFixture Feed { get; } = FixtureFiles.Read(RecordedFeed);

    /// <summary>
    /// Gets the frames of the recorded feed, each one a complete <c language="text">data:</c> event with its blank line.
    /// </summary>
    public static IReadOnlyList<string> Frames { get; } = Split(Feed.Body ?? string.Empty);

    /// <summary>
    /// Gets the recorded publication with the offset 195, which is the second frame of the feed.
    /// </summary>
    public static string Publication
        => Frames[1];

    /// <summary>
    /// Creates the fixture of a station's now-playing call, from the recorded one of the first station.
    /// </summary>
    /// <param name="number">The number of the station, which gives its ID and its short name.</param>
    /// <param name="reference">How the call names the station in its path.</param>
    public static RecordedFixture NowPlaying(int number, string reference)
    {
        RecordedFixture recorded = FixtureFiles.Read(RecordedNowPlaying);
        return RecordedFixture.Create("GET", "/api/nowplaying/" + reference, 200, recorded.ContentType, ForStation(recorded.Body ?? string.Empty, number));
    }

    /// <summary>
    /// Creates a frame for a station from a recorded one.
    /// </summary>
    /// <param name="frame">The recorded frame.</param>
    /// <param name="number">The number of the station.</param>
    public static string ForStation(string frame, int number)
    {
        string text = number.ToString(CultureInfo.InvariantCulture);
        return frame
            .Replace("station_1", "station_" + text, StringComparison.Ordinal)
            .Replace("Station 1", "Station " + text, StringComparison.Ordinal)
            .Replace("\"station\":{\"id\":1", "\"station\":{\"id\":" + text, StringComparison.Ordinal);
    }

    /// <summary>
    /// Creates a publication frame from the recorded one with another offset.
    /// </summary>
    public static string WithOffset(string frame, long offset)
        => OffsetPattern.Replace(frame, $"\"offset\":{offset.ToString(CultureInfo.InvariantCulture)}}}}}");

    /// <summary>
    /// Creates a publication frame from the recorded one with other triggers.
    /// </summary>
    public static string WithTriggers(string frame, string triggers)
        => frame.Replace("\"triggers\":[]", $"\"triggers\":{triggers}", StringComparison.Ordinal);

    /// <summary>
    /// Creates a frame from a JSON message.
    /// </summary>
    public static string Frame(string json)
        => $"data: {json}\n\n";

    [GeneratedRegex(@"""offset"":\d+\}\}", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex OffsetPattern { get; }

    private static List<string> Split(string body)
    {
        List<string> frames = [];
        foreach (string part in body.Replace("\r\n", "\n", StringComparison.Ordinal).Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            frames.Add(part + "\n\n");
        }

        return frames;
    }
}
