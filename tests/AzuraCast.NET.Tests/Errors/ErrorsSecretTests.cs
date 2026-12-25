using System;
using System.Collections.Generic;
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
using AzuraCast.Api.Serialization;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// No exception names the host, the query, the key or the extra data of an answer.
/// </summary>
public sealed class ErrorsSecretTests
{
    private const string Host = "secret-host.invalid";
    private const string Marker = "EXTRA-DATA-MARKER-7731";

    private static readonly Uri RequestUri = new($"https://{Host}:8443/api/station/1?api_key={ErrorsTestSupport.Key}&other=1");

    [Fact]
    public void NoMappedExceptionNamesTheHostTheQueryTheKeyOrTheExtraData()
    {
        List<(HttpStatusCode Status, string ContentType, string Body)> answers = Answers();
        List<AzuraCastException> exceptions = [];
        foreach ((HttpStatusCode status, string contentType, string body) in answers)
        {
            exceptions.Add(AzuraCastErrorMapper.Create(NullLogger.Instance, HttpMethod.Get, RequestUri, status, contentType, Encoding.UTF8.GetBytes(body), TimeSpan.FromSeconds(1)));
        }

        foreach (AzuraCastException exception in exceptions)
        {
            AssertClean(exception);
        }
    }

    [Fact]
    public void NoWrapperExceptionNamesTheHostTheQueryOrTheKey()
    {
        HttpRequestException connection = new("The connection was refused.");
        TaskCanceledException timeout = new("The request timed out.", new TimeoutException());
        JsonException format = new("The JSON is invalid.");
        byte[] html = Encoding.UTF8.GetBytes($"<html>{RequestUri} {Host}:8443 {RequestUri.Query}</html>");

        AssertClean(AzuraCastExceptionWrapper.CreateTransport(HttpMethod.Get, RequestUri, connection));
        AssertClean(AzuraCastExceptionWrapper.CreateTransport(HttpMethod.Get, RequestUri, timeout));
        AssertClean(AzuraCastExceptionWrapper.CreateDeserialisation(NullLogger.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.OK, "AzuraCastStation", format));
        AssertClean(AzuraCastExceptionWrapper.CreateNotJson(NullLogger.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.OK, MediaTypeNames.Text.Html, html));
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, $$"""{"code":404,"type":"NotFoundException","message":"Echo {{HttpTestHost.Key}} end","success":false}""")]
    [InlineData(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, $$"""{"code":404,"type":"Echo {{HttpTestHost.Key}} end","message":"Gone","success":false}""")]
    [InlineData(HttpStatusCode.BadGateway, MediaTypeNames.Text.Html, $"<html>Echo {HttpTestHost.Key} end</html>")]
    [InlineData(HttpStatusCode.OK, MediaTypeNames.Text.Html, $"<html>Echo {HttpTestHost.Key} end</html>")]
    public async Task AnEchoOfTheKeyOfTheConnectionReachesNeitherTheMessageNorTheExcerptAsync(HttpStatusCode status, string contentType, string body)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(status, contentType, body);
        using HttpTestHost host = new(stubServer);

        AzuraCastException exception = await Assert.ThrowsAnyAsync<AzuraCastException>(host.GetStatusAsync);

        AssertEchoWithoutKey(exception);
    }

    [Fact]
    public async Task AFailedStatusThatEchoesTheKeyOfTheConnectionLosesItAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, $$"""{"code":200,"message":"Echo {{HttpTestHost.Key}} end","formatted_message":"x","success":false}""");
        using HttpTestHost host = new(stubServer);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> request = new(HttpTestDescriptions.Describe("getEcho", HttpMethod.Get, "/status", AzuraCastResponseKind.Status, AzuraCastJsonContext.Default.AzuraCastStatus));

        AzuraCastException exception = await Assert.ThrowsAnyAsync<AzuraCastException>(async () => await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken));

        AssertEchoWithoutKey(exception);
    }

    private static void AssertEchoWithoutKey(AzuraCastException exception)
    {
        string shown = $"{exception.Message} {exception.ResponseExcerpt}";

        Assert.Contains("Echo end", shown, StringComparison.Ordinal);
        Assert.DoesNotContain(HttpTestHost.Key, shown, StringComparison.Ordinal);
    }

    private static List<(HttpStatusCode Status, string ContentType, string Body)> Answers()
    {
        string extra = $$"""{"marker":"{{Marker}}","class":"Error"}""";
        string error = $$"""{"code":500,"type":"Error","message":"Boom.","formatted_message":"Boom.","extra_data":{{extra}},"success":false}""";
        string echo = $$"""{"code":404,"type":"NotFoundException","message":"No route for {{RequestUri}} on {{Host}}:8443 with {{RequestUri.Query}}.","formatted_message":"x","extra_data":{{extra}},"success":false}""";
        string validation = $$"""{"code":400,"type":"ValidationException","message":"Object(App\\Entity\\Station).name:\n    Bad. (code x)\n","formatted_message":"x","extra_data":{{extra}},"success":false}""";
        return
        [
            (HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, error),
            (HttpStatusCode.NotFound, MediaTypeNames.Application.Json, echo),
            (HttpStatusCode.BadRequest, MediaTypeNames.Application.Json, validation),
            (HttpStatusCode.TooManyRequests, MediaTypeNames.Application.Json, error),
            (HttpStatusCode.BadGateway, MediaTypeNames.Text.Html, $"<html>{RequestUri} {Host}:8443 {RequestUri.Query} {Marker}</html>"),
            (HttpStatusCode.BadRequest, MediaTypeNames.Text.Html, $"Error: cannot reach {Host}:8443 with {RequestUri.Query}"),
            (HttpStatusCode.BadRequest, MediaTypeNames.Text.Html, $"Error: cannot reach {RequestUri}")
        ];
    }

    private static void AssertClean(AzuraCastException exception)
    {
        foreach (string text in new[] { exception.Message, exception.ToString() })
        {
            Assert.DoesNotContain(Host, text, StringComparison.OrdinalIgnoreCase);
            ErrorsTestSupport.AssertNoKey(text);
            Assert.DoesNotContain(Marker, text, StringComparison.Ordinal);
            Assert.DoesNotContain("8443", text, StringComparison.Ordinal);
        }

        // The excerpt of a body that is no error JSON keeps the marker, because the library cannot tell the extra data there
        string excerpt = exception.ResponseExcerpt ?? string.Empty;
        Assert.DoesNotContain(Host, excerpt, StringComparison.OrdinalIgnoreCase);
        ErrorsTestSupport.AssertNoKey(excerpt);
        Assert.DoesNotContain("8443", excerpt, StringComparison.Ordinal);
    }
}
