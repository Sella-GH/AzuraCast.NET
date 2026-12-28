using System;
using System.Collections.Generic;
using System.Net.Mime;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Builds the recorded client of a test from committed and hand-built fixtures.
/// </summary>
internal static class RecordedKit
{
    public const string PlaylistBody = """{"name":"Morning"}""";
    public const string StatusBody = """{"success":true,"message":"Changes saved successfully.","formatted_message":"Changes saved successfully."}""";
    public const string RefusedBody = """{"success":false,"message":"No.","formatted_message":"No."}""";
    public const string NotFoundBody = """{"code":404,"type":"NotFoundException","message":"Gone.","formatted_message":"Gone.","extra_data":[],"success":false}""";
    public const string AudioType = "audio/mpeg";
    public const string HtmlType = $"{MediaTypeNames.Text.Html}; charset=utf-8";
    public const string UniqueId = "944cae03be361a4e25a81508";
    public const string PodcastId = "00000000-0000-4000-8000-000000000001";
    public const string EpisodeId = "00000000-0000-4000-8000-000000000002";
    public const string FirstTrackId = "ca52bdfb2ff7483ba938d14f";
    public const string StaticArt = "/static/uploads/album_art.1797523855.png";

    /// <summary>
    /// Creates the fixture of the image that the server redirects an art request to.
    /// </summary>
    /// <param name="path">The path of the image.</param>
    /// <returns>The fixture.</returns>
    public static RecordedFixture CreateImage(string path = StaticArt)
        => RecordedFixture.Create("GET", path, 200, MediaTypeNames.Image.Png, "PNG-BYTES");

    /// <summary>
    /// Creates a recorded client from committed fixtures and fixtures that the test builds.
    /// </summary>
    public static RecordedAzuraCastClient Create(IReadOnlyList<string> names, params RecordedFixture[] built)
    {
        List<RecordedFixture> fixtures = [];
        foreach (string name in names)
        {
            fixtures.Add(FixtureFiles.Read(name));
        }

        fixtures.AddRange(built);
        return new RecordedAzuraCastClient(fixtures);
    }

    /// <summary>
    /// Creates a client whose server answers one request with a response that no fixture file holds.
    /// </summary>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="pathAndQuery">The path of the request with its query.</param>
    /// <param name="contentType">The content type of the answer.</param>
    /// <param name="body">The body of the answer.</param>
    /// <param name="contentDisposition">The content disposition of the answer, or <see langword="null"/> for none.</param>
    /// <returns>The client, which the test disposes.</returns>
    public static RecordedAzuraCastClient Answering(string method, string pathAndQuery, string contentType, string body, string? contentDisposition = null)
    {
        Dictionary<string, string> headers = [with(StringComparer.Ordinal)];
        if (contentDisposition is not null)
            headers["Content-Disposition"] = contentDisposition;

        RecordedFixture fixture = new()
        {
            Method = method,
            Path = pathAndQuery,
            Status = 200,
            ContentType = contentType,
            Headers = headers,
            Body = body
        };
        return new RecordedAzuraCastClient([fixture]);
    }

    /// <summary>
    /// Creates a fixture whose answer is a status of success.
    /// </summary>
    public static RecordedFixture Status(string method, string path)
        => RecordedFixture.Create(method, path, 200, MediaTypeNames.Application.Json, StatusBody);

    /// <summary>
    /// Creates a fixture whose answer redirects to a location.
    /// </summary>
    public static RecordedFixture Redirect(string path, string location, int status = 302)
    {
        Dictionary<string, string> headers = new(StringComparer.Ordinal) { ["Location"] = location };
        return new RecordedFixture() { Method = "GET", Path = path, Status = status, ContentType = HtmlType, Headers = headers };
    }
}
