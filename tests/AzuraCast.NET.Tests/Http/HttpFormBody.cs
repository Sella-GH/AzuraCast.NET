using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The parts of the multipart body of a request that a fake server received.
/// </summary>
internal sealed class HttpFormBody
{
    private HttpFormBody(IReadOnlyList<HttpFormPart> parts)
        => Parts = parts;

    public IReadOnlyList<HttpFormPart> Parts { get; }

    public HttpFormPart File
        => Parts.Single(static part => part.FileName is not null);

    public bool HasFlowFields
        => Parts.Any(static part => part.Name.StartsWith("flow", StringComparison.Ordinal));

    public static HttpFormBody Read(HttpSeenRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        MediaTypeHeaderValue contentType = MediaTypeHeaderValue.Parse(request.Header("Content-Type") ?? string.Empty);
        string boundary = contentType.Parameters.Single(static parameter => string.Equals(parameter.Name, "boundary", StringComparison.Ordinal)).Value!.Trim('"');
        string body = Encoding.Latin1.GetString(request.Body);
        string[] pieces = body.Split($"--{boundary}", StringSplitOptions.None);
        List<HttpFormPart> parts = [];
        for (int index = 1; index < pieces.Length - 1; index++)
        {
            int end = pieces[index].IndexOf("\r\n\r\n", StringComparison.Ordinal);
            string head = pieces[index][..end];
            string data = pieces[index][(end + 4)..^2];
            string[] lines = head.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            ContentDispositionHeaderValue disposition = ContentDispositionHeaderValue.Parse(Value(lines, "Content-Disposition")!);
            HttpFormPart part = new()
            {
                Name = disposition.Name!.Trim('"'),
                FileName = disposition.FileName?.Trim('"'),
                ContentType = Value(lines, "Content-Type"),
                Data = Encoding.Latin1.GetBytes(data)
            };

            parts.Add(part);
        }

        return new HttpFormBody(parts);
    }

    public string? Field(string name)
    {
        HttpFormPart? part = Parts.SingleOrDefault(candidate => string.Equals(candidate.Name, name, StringComparison.Ordinal));
        return (part is null) ? null : Encoding.UTF8.GetString(part.Data.Span);
    }

    private static string? Value(string[] lines, string header)
    {
        string prefix = $"{header}: ";
        string? line = lines.SingleOrDefault(candidate => candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        return line?[prefix.Length..];
    }
}
