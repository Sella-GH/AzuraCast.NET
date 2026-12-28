using System.Net.Http;

using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Admin;

/// <summary>
/// The checks that every test of an administration resource makes on the one request that the recorded client received.
/// </summary>
internal static class AdminResourceTestSupport
{
    /// <summary>
    /// Requires that the recorded server received exactly one request, with the method, the path and the body given, and the key of the recorded client.
    /// </summary>
    /// <param name="recorded">The recorded client of the test.</param>
    /// <param name="method">The expected HTTP method.</param>
    /// <param name="pathAndQuery">The expected path with its query, as the client sends it.</param>
    /// <param name="body">The expected request body, or <see langword="null"/> for a request without one.</param>
    /// <returns>The request.</returns>
    public static RecordedRequest AssertRequest(RecordedAzuraCastClient recorded, HttpMethod method, string pathAndQuery, string? body = null)
    {
        RecordedRequest sent = CallAssert.Sent(recorded, method, pathAndQuery);

        CallAssert.AssertSentKey(sent);
        Assert.Equal(body, sent.Body);
        return sent;
    }
}
