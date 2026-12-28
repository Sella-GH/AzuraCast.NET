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
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.Reports;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The send paths for JSON, status, text and empty answers.
/// </summary>
public sealed class HttpJsonTests
{
    [Fact]
    public async Task AJsonAnswerIsReadAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, HttpTestHost.StatusAnswer);
        using HttpTestHost host = new(stubServer);

        AzuraCastSystemStatus status = await host.GetStatusAsync();

        Assert.True(status.Online);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1700000000), status.Timestamp);
    }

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
    public async Task AStatusThatSaysItSucceededIsReturnedAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, RecordedKit.StatusBody);
        using HttpTestHost host = new(stubServer);

        AzuraCastStatus status = await PostUploadAsync(host);

        Assert.True(status.Success);
        Assert.Equal("Changes saved successfully.", status.Message);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.NoContent)]
    public async Task AnAnswerWithoutABodyIsASuccessWithoutAValueAsync(HttpStatusCode status)
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(_ => new HttpResponseMessage(status));
        using HttpTestHost host = new(mockServer);
        AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastNoContent> description = HttpTestDescriptions.Describe<AzuraCastNoContent>("flow", HttpMethod.Post, "/flow", AzuraCastResponseKind.None);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNoContent> request = new(description);

        await host.Sender.SendNoContentAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.Single(mockServer.Seen);
    }

    [Fact]
    public async Task ATextAnswerIsReadAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.Csv, "a,b\n1,2\n");
        using HttpTestHost host = new(stubServer);
        AzuraCastRequestBuilder<AzuraCastNoContent, string> request = new(StationsReportsOperations.GetStationSoundExchangeReport);
        request.With("station_id", 1);

        string text = await host.Sender.SendTextAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.Equal("a,b\n1,2\n", text);
    }

    [Theory]
    [InlineData(HttpStatusCode.OK, MediaTypeNames.Text.Html, "<html>a proxy page</html>")]
    [InlineData(HttpStatusCode.NoContent, null, null)]
    public async Task ABodyThatIsNotJsonIsAFormatExceptionAsync(HttpStatusCode status, string? contentType, string? body)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => (body is null)
            ? new HttpResponseMessage(status)
            : FakeHttpHandler.Respond(status, contentType ?? MediaTypeNames.Text.Plain, body));

        using HttpTestHost host = new(stubServer);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(host.GetStatusAsync);

        Assert.Equal(status, exception.StatusCode);
        Assert.Equal(contentType, exception.ContentType);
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

    [Fact]
    public async Task AnErrorThatIsNotJsonKeepsItsStatusAndExcerptAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.BadGateway, MediaTypeNames.Text.Html, "<html>bad gateway</html>");
        using HttpTestHost host = new(stubServer, static options => options.Retry.MaxRetryAttempts = 1);

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(host.GetStatusAsync);

        Assert.Equal(HttpStatusCode.BadGateway, exception.StatusCode);
        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
        Assert.Equal("/api/status", exception.RequestPath);
        Assert.Equal("<html>bad gateway</html>", exception.ResponseExcerpt);
    }

    private static async Task<AzuraCastStatus> PostUploadAsync(HttpTestHost host)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        await using MemoryStream file = new([1, 2, 3]);
        request.With("station_id", 1).WithFile("file", file, "a.mp3");
        return await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);
    }
}
