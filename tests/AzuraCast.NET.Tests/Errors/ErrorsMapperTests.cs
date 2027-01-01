using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The mapper's choices that a matrix row does not show: the refinement by type, the Retry-After header and the bounds of a body.
/// </summary>
public sealed class ErrorsMapperTests
{
    private static readonly Uri RequestUri = new($"https://{ResponseAnonymiser.Host}/api/station/1");
    private static readonly DateTimeOffset Now = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void TheTypeRefinesTheStatus()
    {
        const string Body = """{"code":1,"type":"ValidationException","message":"Nope.","formatted_message":"Nope.","extra_data":[],"success":false}""";

        AzuraCastApiException exception = Map(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, Body);

        Assert.IsType<AzuraCastValidationException>(exception);
        Assert.Equal("ValidationException", exception.ErrorType);
    }

    [Fact]
    public async Task ARetryAfterInThePastIsNoWaitAsync()
    {
        FakeTimeProvider stubClock = new(Now);
        string date = Now.AddMinutes(-5).ToString("R", CultureInfo.InvariantCulture);
        RecordedFixture fixture = Refused(429, RetryAfter(date));

        AzuraCastApiException exception = await ErrorsTestSupport.MapWithClockAsync(fixture, NullLoggerFactory.Instance, stubClock);

        Assert.Equal(TimeSpan.Zero, Assert.IsType<AzuraCastRateLimitException>(exception).RetryAfter);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("120", 120)]
    public async Task AServerErrorHasTheWaitOfItsRetryAfterAndNoneWithoutItAsync(string? retryAfter, int? seconds)
    {
        RecordedFixture fixture = Refused(503, RetryAfter(retryAfter));

        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance);

        Assert.Equal(seconds, Assert.IsType<AzuraCastServerException>(exception).RetryAfter?.TotalSeconds);
    }

    [Fact]
    public void TheExtraDataIsKeptOnTheException()
    {
        const string Body = """{"code":500,"type":"Error","message":"Boom.","formatted_message":"x","extra_data":{"class":"Error","line":12,"trace":["a","b"]},"success":false}""";

        AzuraCastApiException exception = Map(HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, Body);

        Assert.Equal(500L, exception.ErrorCode);
        Assert.Equal("x", exception.FormattedMessage);
        Assert.Equal(3, exception.ExtraData.Count);
        Assert.Equal(12, exception.ExtraData["line"].GetInt32());
        Assert.Equal(2, exception.ExtraData["trace"].GetArrayLength());
    }

    [Theory]
    [InlineData("Application/JSON")]
    [InlineData(MediaTypeNames.Application.ProblemJson)]
    public void AJsonMediaTypeIsParsed(string contentType)
    {
        AzuraCastApiException exception = Map(HttpStatusCode.NotFound, contentType, RecordedKit.NotFoundBody);

        Assert.Equal("NotFoundException", exception.ErrorType);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("\"text\"")]
    [InlineData("123")]
    [InlineData("true")]
    [InlineData("   ")]
    [InlineData("{")]
    [InlineData("""{"code":1,"type":null,"message":null,"formatted_message":"f","extra_data":[],"success":false}""")]
    public void AJsonBodyOfNoKnownShapeIsNoErrorBody(string body)
    {
        AzuraCastApiException exception = Map(HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, body);

        Assert.IsType<AzuraCastServerException>(exception);
        Assert.Null(exception.ErrorType);
        Assert.Empty(exception.ExtraData);
        Assert.Equal(MediaTypeNames.Application.Json, exception.ContentType);
    }

    [Theory]
    [InlineData("""{"code":"not a number","type":"Error","message":"m","formatted_message":"f","extra_data":[],"success":false}""")]
    [InlineData("""{"code":1,"type":"Error","message":"m","formatted_message":"f","extra_data":"text","success":false}""")]
    public void ABodyWithAnOddFieldStillYieldsItsMessageAsApiStatus(string body)
    {
        AzuraCastApiException exception = Map(HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, body);

        Assert.Equal("GET /api/station/1 answered 500: m.", exception.Message);
        Assert.Null(exception.ErrorType);
        Assert.Null(exception.ErrorCode);
        Assert.Empty(exception.ExtraData);
    }

    [Fact]
    public void ABodyOfBytesThatAreNoUtf8IsNoErrorBody()
    {
        byte[] body = [0xFF, 0xFE, 0x00, 0x7B, 0xC3];

        AzuraCastApiException exception = Map(HttpStatusCode.BadGateway, MediaTypeNames.Application.Json, body);

        Assert.IsType<AzuraCastServerException>(exception);
    }

    [Fact]
    public void AJsonBodyUnderAnotherMediaTypeIsNotParsed()
    {
        const string Body = """{"code":404,"type":"NotFoundException","message":"Gone.","formatted_message":"Gone.","extra_data":{"trace":"SECRET-TRACE"},"success":false}""";

        AzuraCastApiException exception = Map(HttpStatusCode.NotFound, MediaTypeNames.Text.Plain, Body);

        Assert.Null(exception.ErrorType);
        Assert.Empty(exception.ExtraData);
        Assert.Equal(MediaTypeNames.Text.Plain, exception.ContentType);
        Assert.Equal("GET /api/station/1 answered 404.", exception.Message);
        Assert.DoesNotContain("SECRET-TRACE", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void OnlyTheMessageIsRedactedAndTheFieldMessagesKeepTheServersWords()
    {
        const string Body = $$"""{"code":400,"type":"ValidationException","message":"Object(App\\Entity\\Station).name:\n    Taken on {{ResponseAnonymiser.Host}}.\n","formatted_message":"f","extra_data":[],"success":false}""";

        AzuraCastApiException exception = Map(HttpStatusCode.BadRequest, MediaTypeNames.Application.Json, Body);

        AzuraCastValidationException validation = Assert.IsType<AzuraCastValidationException>(exception);
        Assert.DoesNotContain(ResponseAnonymiser.Host, validation.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal($"Taken on {ResponseAnonymiser.Host}.", Assert.Single(validation.FieldMessages["name"]));
    }

    [Fact]
    public void TheExcerptIsShortAndHasItsWhitespaceCollapsed()
    {
        byte[] body = Encoding.UTF8.GetBytes("<html>\r\n\t<body>" + new string('x', 2000) + "   </body>\n</html>");

        AzuraCastApiException exception = Map(HttpStatusCode.BadGateway, MediaTypeNames.Text.Html, body);

        string? excerpt = exception.ResponseExcerpt;
        Assert.NotNull(excerpt);
        Assert.StartsWith("<html> <body>xxx", excerpt, StringComparison.Ordinal);
        Assert.Equal(300 + 3, excerpt.Length);
        Assert.EndsWith("...", excerpt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ABodyBeyondTheLimitGivesAShortExcerptAndAShortMessageAsync()
    {
        string text = "Error: " + new string('y', 200_000);
        RecordedFixture fixture = RecordedFixture.Create("GET", "/api/big", 400, MediaTypeNames.Text.Plain, text);

        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance);

        Assert.IsType<AzuraCastValidationException>(exception);
        Assert.NotNull(exception.ResponseExcerpt);
        Assert.True(exception.ResponseExcerpt.Length is <= 303);
        Assert.True(exception.Message.Length is < 1000);
    }

    [Fact]
    public async Task AResponseWithoutARequestMessageIsRefusedAsync()
    {
        using HttpResponseMessage response = new(HttpStatusCode.NotFound);

        await Assert.ThrowsAsync<ArgumentException>(async () => await AzuraCastErrorMapper.CreateAsync(response, NullLoggerFactory.Instance, TimeProvider.System, TestContext.Current.CancellationToken));
    }

    private static AzuraCastApiException Map(HttpStatusCode status, string? contentType, string body)
        => Map(status, contentType, Encoding.UTF8.GetBytes(body));

    private static AzuraCastApiException Map(HttpStatusCode status, string? contentType, byte[] body)
        => AzuraCastErrorMapper.Create(NullLoggerFactory.Instance, HttpMethod.Get, RequestUri, status, contentType, body, retryAfter: null);

    private static Dictionary<string, string> RetryAfter(string? value)
    {
        Dictionary<string, string> headers = [with(StringComparer.OrdinalIgnoreCase)];
        if (value is not null)
            headers.Add("Retry-After", value);

        return headers;
    }

    private static RecordedFixture Refused(int status, IReadOnlyDictionary<string, string> headers)
        => new()
        {
            Method = "POST",
            Path = "/api/station/1/playlists",
            Status = status,
            ContentType = MediaTypeNames.Application.Json,
            Headers = headers,
            Body = """{"success":false,"message":"Not now.","formatted_message":"Not now."}"""
        };
}
