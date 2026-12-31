using System;
using System.IO;
using System.Linq;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The server that the tests of the recorder record from, and the files that a recording wrote.
/// </summary>
internal static class RecorderServers
{
    /// <summary>
    /// The address that the server listens on, because Windows tries the name <c language="text">localhost</c> over IPv6 first and waits two seconds for it.
    /// </summary>
    public const string Host = "127.0.0.1";

    public const string Stations = """
        [
          {
            "name": "Moonlight Radio",
            "shortcode": "moonlight",
            "listen_url": "https://stream.moonlight-radio.test/radio.mp3",
            "hls_url": "https://hls.moonlight-radio.test/live.m3u8",
            "mounts": [ { "url": "https://mount.moonlight-radio.test/radio.mp3" } ]
          }
        ]
        """;

    /// <summary>
    /// The list of the administration, which also holds two stations without a public page, one of them with the name of the public one.
    /// </summary>
    public const string AdminStations = """[ { "name": "Moonlight Radio", "short_name": "moonlight" }, { "name": "Hidden Radio", "short_name": "hidden_radio" }, { "name": "Moonlight Radio", "short_name": "moonlight_two" } ]""";
    public const string Users = """[ { "name": "Jane Doe" }, { "name": "Al" } ]""";
    public const string Settings = """{ "instance_name": "Mooncast", "base_url": "https://panel.moonlight-radio.test" }""";

    /// <summary>
    /// Starts a server that answers the lists from which the recorder collects the names and origins.
    /// </summary>
    public static HttpLocalServer WithCollections()
    {
        HttpLocalServer server = new(RequestSender.ApiKeyHeader);
        server.Answer("/api/stations", Stations);
        server.Answer("/api/admin/stations", AdminStations);
        server.Answer("/api/admin/users", Users);
        server.Answer("/api/admin/settings", Settings);
        return server;
    }

    public static string[] WrittenFiles(string folder)
        => (Directory.Exists(folder))
            ? [.. new DirectoryInfo(folder).EnumerateFiles().Select(static file => file.Name).Order(StringComparer.Ordinal)]
            : [];
}
