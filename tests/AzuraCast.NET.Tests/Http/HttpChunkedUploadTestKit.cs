using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// What the tests of uploads in chunks share: the bytes and the streams of a file, and the answers of a server that takes the chunks.
/// </summary>
internal static class HttpChunkedUploadTestKit
{
    public const string ImportAnswer = """{"success":true,"message":"Done.","formatted_message":"Done.","import_results":[]}""";

    public static byte[] CreateBytes(int length)
        => [.. Enumerable.Range(0, length).Select(static index => Convert.ToByte(index + 1))];

    public static Stream CreateStream(byte[] bytes, bool canSeek)
        => (canSeek) ? new MemoryStream(bytes) : new FakeHttpForwardOnlyStream(new MemoryStream(bytes));

    public static Stream CreateStream(int length, bool canSeek)
        => CreateStream(CreateBytes(length), canSeek);

    public static bool IsLast(HttpSeenRequest request)
    {
        HttpFormBody body = HttpFormBody.Read(request);
        return string.Equals(body.Field("flowChunkNumber"), body.Field("flowTotalChunks"), StringComparison.Ordinal);
    }

    public static HttpResponseMessage AnswerChunk(HttpSeenRequest request)
        => (IsLast(request))
            ? FakeHttpHandler.Json(RecordedKit.StatusBody)
            : new HttpResponseMessage(HttpStatusCode.OK);

    public static FakeHttpHandler CreateFlowServer()
        => FakeHttpHandler.Answering(AnswerChunk);

    /// <summary>
    /// Creates a server that takes every chunk and answers the last one with status 204.
    /// </summary>
    public static FakeHttpHandler CreateNoContentServer()
        => FakeHttpHandler.Answering(static request => new HttpResponseMessage((IsLast(request))
            ? HttpStatusCode.NoContent
            : HttpStatusCode.OK));
}
