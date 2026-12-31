using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The send paths for JSON, status, text and empty answers.
/// </summary>
public sealed class HttpJsonTests
{
    [Fact]
    public async Task TheUserAgentIsFixedAndNeverCurlAndTheAnswerIsAskedAsJsonAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, HttpTestHost.StatusAnswer);
        using HttpTestHost host = new(mockServer);

        await host.GetStatusAsync();

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        Assert.StartsWith("AzuraCast.NET/", request.Header("User-Agent"), StringComparison.Ordinal);
        Assert.DoesNotContain("curl", request.Header("User-Agent"), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(MediaTypeNames.Application.Json, request.Header("Accept"));
    }

    [Fact]
    public async Task AnAnswerWithAnUnknownCharsetIsAFormatFailureAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, "application/json; charset=utf8mb4", HttpTestHost.StatusAnswer);
        using HttpTestHost host = new(stubServer);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(host.GetStatusAsync);

        Assert.Equal("GET /api/status answered 200 with a body that cannot be decompressed or decoded.", exception.Message);
        Assert.Equal(MediaTypeNames.Application.Json, exception.ContentType);
    }

    [Fact]
    public async Task AStatusThatSaysItFailedIsAnErrorAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, """{"success":false,"message":"The directory does not exist.","formatted_message":"The directory does not exist."}""");
        using HttpTestHost host = new(stubServer);

        AzuraCastApiException exception = await Assert.ThrowsAsync<AzuraCastApiException>(async () => await PostUploadAsync(host));

        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Contains("The directory does not exist.", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnAnswerWithoutABodyIsASuccessWithoutAValueAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => new HttpResponseMessage(HttpStatusCode.OK));
        using HttpTestHost host = new(mockServer);
        AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastNoContent> description = HttpTestDescriptions.Describe<AzuraCastNoContent>("flow", HttpMethod.Post, "/flow", AzuraCastResponseKind.None);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNoContent> request = new(description);

        await host.Sender.SendNoContentAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.Single(mockServer.Seen);
    }

    [Fact]
    public async Task ABodyThatIsNotJsonIsAFormatExceptionAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.Html, "<html>a proxy page</html>");
        using HttpTestHost host = new(stubServer);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(host.GetStatusAsync);

        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
    }

    [Fact]
    public async Task AStatusAnswerThatIsNotJsonIsNotReadInFullAsync()
    {
        byte[] head = Encoding.ASCII.GetBytes(new string('a', AzuraCastBodyReader.MaxBytes));
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => FakeHttpStallingTailStream.CreateAnswer(HttpStatusCode.OK, MediaTypeNames.Text.Html, head));
        using HttpTestHost host = new(stubServer, bodyTimeout: TimeSpan.FromSeconds(30));

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await PostUploadAsync(host));

        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
    }

    [Theory]
    [InlineData("""{"online":"yes"}""")]
    [InlineData("""{"online":true,"online":false,"timestamp":1700000000}""")]
    [InlineData("null")]
    [InlineData("{")]
    public async Task JsonThatDoesNotFitTheModelIsAFormatExceptionAsync(string body)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, body);
        using HttpTestHost host = new(stubServer);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(host.GetStatusAsync);

        Assert.IsType<JsonException>(exception.InnerException, exactMatch: false);
    }

    private static async Task<AzuraCastStatus> PostUploadAsync(HttpTestHost host)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        await using MemoryStream file = new([1, 2, 3]);
        request.With("station_id", 1).WithFile("file", file, "a.mp3");
        return await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);
    }
}
