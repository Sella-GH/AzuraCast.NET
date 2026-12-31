using System;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests;

public sealed class RecordedResponseHandlerTests
{
    [Fact]
    public async Task ThrowsForAnUnmatchedRequestAndNamesMethodAndPathButNoHeaderAsync()
    {
        using RecordedClientHost host = new([RecordedFixture.Create("GET", "/api/known", 200)]);
        using HttpRequestMessage request = new(HttpMethod.Delete, "/api/unknown?x=1");
        request.Headers.Add(RecordedAzuraCastClient.KeyHeader, "secret-value-of-the-test");

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => await host.Client.SendAsync(request, TestContext.Current.CancellationToken));

        Assert.Contains("DELETE /api/unknown?x=1", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("secret-value-of-the-test", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RecordsEveryRequestWithHeadersAndBodyAsync()
    {
        using RecordedClientHost host = new([RecordedFixture.Create("PUT", "/api/items/1", 204)]);
        using HttpRequestMessage request = new(HttpMethod.Put, "/api/items/1") { Content = new StringContent("""{"a":1}""", Encoding.UTF8, MediaTypeNames.Application.Json) };
        request.Headers.Add(RecordedAzuraCastClient.KeyHeader, "key-of-the-test");

        using HttpResponseMessage response = await host.Client.SendAsync(request, TestContext.Current.CancellationToken);

        RecordedRequest recorded = Assert.Single(host.Handler.ReceivedRequests());
        Assert.Equal(HttpMethod.Put, recorded.Method);
        Assert.Equal("https://azuracast.example/api/items/1", recorded.Uri?.ToString());
        Assert.Equal("""{"a":1}""", recorded.Body);
        Assert.Equal(["key-of-the-test"], recorded.Headers["x-api-key"]);
        Assert.Equal(["application/json; charset=utf-8"], recorded.Headers["Content-Type"]);
    }

    [Fact]
    public void RejectsTwoFixturesForOneRequest()
    {
        Assert.Throws<ArgumentException>(static () => new RecordedResponseHandler
        (
        [
            RecordedFixture.Create("GET", "/api/items", 200),
            RecordedFixture.Create("get", "/api/items", 404)
        ]
        ));
    }
}
