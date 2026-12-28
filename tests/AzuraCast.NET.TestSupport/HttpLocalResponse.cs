using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// An answer of the <see cref="HttpLocalServer"/>: a status line, headers and a body, always with a length so the connection stays open.
/// </summary>
internal sealed class HttpLocalResponse
{
    public int Status { get; init; } = 200;
    public string ContentType { get; init; } = MediaTypeNames.Application.Json;
    public IReadOnlyDictionary<string, string> Headers { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
    public byte[] Body { get; init; } = [];

    /// <summary>
    /// Gets the length that the answer announces, or <see langword="null"/> for the length of <see cref="Body"/>, so a test can announce more bytes than the server sends.
    /// </summary>
    public long? ContentLength { get; init; }

    public static HttpLocalResponse Json(string body)
        => new() { Body = Encoding.UTF8.GetBytes(body) };

    public static HttpLocalResponse Redirect(Uri location)
    {
        Dictionary<string, string> headers = [with(StringComparer.Ordinal)];
        headers["Location"] = location.AbsoluteUri;
        return new HttpLocalResponse() { Status = 302, Headers = headers };
    }

    public static async Task<HttpLocalResponse> GzipAsync(string body, CancellationToken cancellationToken)
    {
        await using MemoryStream compressed = new();
        await using (GZipStream gzip = new(compressed, CompressionLevel.Fastest, leaveOpen: true))
        {
            await gzip.WriteAsync(Encoding.UTF8.GetBytes(body), cancellationToken);
        }

        Dictionary<string, string> headers = [with(StringComparer.Ordinal)];
        headers["Content-Encoding"] = "gzip";
        return new HttpLocalResponse() { Body = compressed.ToArray(), Headers = headers };
    }

    public byte[] ToBytes()
    {
        StringBuilder head = new();
        head.Append(CultureInfo.InvariantCulture, $"HTTP/1.1 {Status} Fake\r\n");
        head.Append(CultureInfo.InvariantCulture, $"Content-Type: {ContentType}\r\n");
        head.Append(CultureInfo.InvariantCulture, $"Content-Length: {ContentLength ?? Body.Length}\r\n");
        foreach (KeyValuePair<string, string> header in Headers)
        {
            head.Append(CultureInfo.InvariantCulture, $"{header.Key}: {header.Value}\r\n");
        }

        head.Append("\r\n");
        byte[] bytes = Encoding.ASCII.GetBytes(head.ToString());
        byte[] all = new byte[bytes.Length + Body.Length];
        bytes.CopyTo(all, 0);
        Body.CopyTo(all, bytes.Length);
        return all;
    }
}
