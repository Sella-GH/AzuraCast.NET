using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.AotCheck;

/// <summary>
/// Answers every request with a body that fits its path, and with the status of the server for any path without a body of its own.
/// </summary>
internal sealed class AreaHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string path = request.RequestUri!.AbsolutePath;
        bool isDownload = request.Method == HttpMethod.Get && path.Contains("/file/", StringComparison.Ordinal);
        string json = path switch
        {
            _ when path.EndsWith("/history", StringComparison.Ordinal) => HistoryPage(request.RequestUri.Query),
            _ when path.EndsWith("/reports/requests", StringComparison.Ordinal) => PlayedRequests(request.RequestUri.Query),
            _ when path.EndsWith("/webhooks", StringComparison.Ordinal) => """{"id":1,"type":"discord","config":{}}""",
            _ when path.EndsWith("/files/upload", StringComparison.Ordinal) => """{"success":true,"message":"ok","formatted_message":"ok"}""",
            _ => """{"online":true,"timestamp":1700000000}"""
        };
        HttpContent content = (isDownload)
            ? new ByteArrayContent([1, 2, 3])
            : new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);

        HttpResponseMessage response = new(HttpStatusCode.OK) { Content = content };

        return Task.FromResult(response);
    }

    /// <summary>
    /// The played requests, with one row for the query of the check and none for any other, so the check fails when an enum is not written as the API spells it.
    /// </summary>
    private static string PlayedRequests(string query)
    {
        return (string.Equals(query, "?type=history&sort=artist&sortOrder=desc", StringComparison.Ordinal))
            ? """[{"id":1,"timestamp":"2026-12-20T20:23:07Z","played_at":"2026-12-20T20:24:07Z","skip_delay":false,"ip":"127.0.0.1","track":{"id":2,"song_id":"a","unique_id":"b","length":6,"size":1,"path":"a.mp3","mtime":1700000000,"uploaded_at":1700000000,"art_updated_at":0}}]"""
            : "[]";
    }

    /// <summary>
    /// A history of two pages with one row each, followed by a page without rows.
    /// </summary>
    private static string HistoryPage(string query)
    {
        const string Row = """{"sh_id":1,"played_at":1700000000,"duration":6,"is_request":false,"song":{}}""";
        (int number, string rows) = query switch
        {
            _ when query.EndsWith("&page=1", StringComparison.Ordinal) => (1, Row),
            _ when query.EndsWith("&page=2", StringComparison.Ordinal) => (2, Row),
            _ => (3, string.Empty)
        };

        return string.Create(CultureInfo.InvariantCulture, $$$"""{"page":{{{number}}},"per_page":1,"total":2,"total_pages":2,"links":{"first":"/a","previous":"/a","next":"/a","last":"/a"},"rows":[{{{rows}}}]}""");
    }
}
