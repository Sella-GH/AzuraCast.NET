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

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "StationUnsupportedException", typeof(AzuraCastStationUnsupportedException))]
    [InlineData(HttpStatusCode.NotFound, "ValidationException", typeof(AzuraCastValidationException))]
    [InlineData(HttpStatusCode.Unauthorized, "NotLoggedInException", typeof(AzuraCastAuthenticationException))]
    [InlineData(HttpStatusCode.Forbidden, null, typeof(AzuraCastPermissionDeniedException))]
    [InlineData(HttpStatusCode.BadRequest, "Error", typeof(AzuraCastValidationException))]
    [InlineData(HttpStatusCode.Conflict, "Error", typeof(AzuraCastApiException))]
    [InlineData(HttpStatusCode.TooManyRequests, "Error", typeof(AzuraCastRateLimitException))]
    [InlineData(HttpStatusCode.ServiceUnavailable, null, typeof(AzuraCastServerException))]
    public void TheTypeRefinesTheStatus(HttpStatusCode status, string? errorType, Type expected)
    {
        string body = (errorType is null)
            ? """{"success":false,"message":"Nope.","formatted_message":"Nope."}"""
            : $$"""{"code":1,"type":"{{errorType}}","message":"Nope.","formatted_message":"Nope.","extra_data":[],"success":false}""";

        AzuraCastApiException exception = Map(status, MediaTypeNames.Application.Json, body);

        Assert.IsType(expected, exception);
        Assert.Equal(errorType, exception.ErrorType);
    }

    [Fact]
    public async Task ARetryAfterInSecondsIsTheWaitAsync()
    {
        RecordedFixture fixture = RateLimited(RetryAfter("120"));

        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance);

        Assert.Equal(TimeSpan.FromSeconds(120), Assert.IsType<AzuraCastRateLimitException>(exception).RetryAfter);
    }

    [Fact]
    public async Task ARetryAfterAsADateIsTheWaitUntilThenAsync()
    {
        FakeTimeProvider stubClock = new(Now);
        string date = Now.AddSeconds(90).ToString("R", CultureInfo.InvariantCulture);
        RecordedFixture fixture = RateLimited(RetryAfter(date));

        AzuraCastApiException exception = await ErrorsTestSupport.MapWithClockAsync(fixture, NullLoggerFactory.Instance, stubClock);

        Assert.Equal(TimeSpan.FromSeconds(90), Assert.IsType<AzuraCastRateLimitException>(exception).RetryAfter);
    }

    [Fact]
    public async Task ARetryAfterInThePastIsNoWaitAsync()
    {
        FakeTimeProvider stubClock = new(Now);
        string date = Now.AddMinutes(-5).ToString("R", CultureInfo.InvariantCulture);
        RecordedFixture fixture = RateLimited(RetryAfter(date));

        AzuraCastApiException exception = await ErrorsTestSupport.MapWithClockAsync(fixture, NullLoggerFactory.Instance, stubClock);

        Assert.Equal(TimeSpan.Zero, Assert.IsType<AzuraCastRateLimitException>(exception).RetryAfter);
    }

    [Fact]
    public async Task ARetryAfterThatIsNeitherSecondsNorADateIsNoWaitAsync()
    {
        RecordedFixture fixture = RateLimited(RetryAfter("soon"));

        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance);

        Assert.Null(Assert.IsType<AzuraCastRateLimitException>(exception).RetryAfter);
    }

    [Fact]
    public async Task AServerErrorKeepsTheRetryAfterAsync()
    {
        RecordedFixture fixture = ServerUnavailable(RetryAfter("120"));

        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance);

        Assert.Equal(TimeSpan.FromSeconds(120), Assert.IsType<AzuraCastServerException>(exception).RetryAfter);
    }

    [Fact]
    public async Task AServerErrorKeepsTheRetryAfterDateAsTheWaitUntilThenAsync()
    {
        FakeTimeProvider stubClock = new(Now);
        string date = Now.AddSeconds(90).ToString("R", CultureInfo.InvariantCulture);
        RecordedFixture fixture = ServerUnavailable(RetryAfter(date));

        AzuraCastApiException exception = await ErrorsTestSupport.MapWithClockAsync(fixture, NullLoggerFactory.Instance, stubClock);

        Assert.Equal(TimeSpan.FromSeconds(90), Assert.IsType<AzuraCastServerException>(exception).RetryAfter);
    }

    [Fact]
    public async Task AServerErrorWithoutARetryAfterHasNoWaitAsync()
    {
        RecordedFixture fixture = ServerUnavailable(RetryAfter(value: null));

        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance);

        Assert.Null(Assert.IsType<AzuraCastServerException>(exception).RetryAfter);
    }

    [Fact]
    public async Task ARateLimitOnAPostKeepsTheMethodAsync()
    {
        RecordedFixture fixture = RateLimited(RetryAfter(value: null));

        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance);

        Assert.Equal(HttpMethod.Post, exception.Method);
        Assert.StartsWith("POST /api/station/1/playlists answered 429", exception.Message, StringComparison.Ordinal);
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
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("\"text\"")]
    [InlineData("123")]
    [InlineData("true")]
    [InlineData("[1,2")]
    [InlineData("{")]
    [InlineData("   ")]
    [InlineData("""{"code":1,"type":null,"message":null,"formatted_message":"f","extra_data":[],"success":false}""")]
    [InlineData("""{"success":false,"message":"m"}""")]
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
    public void ADeeplyNestedBodyIsNoErrorBody()
    {
        byte[] body = Encoding.UTF8.GetBytes(new string('[', 5000));

        AzuraCastApiException exception = Map(HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, body);

        Assert.IsType<AzuraCastServerException>(exception);
    }

    [Theory]
    [InlineData(MediaTypeNames.Application.Json)]
    [InlineData("Application/JSON")]
    [InlineData(MediaTypeNames.Application.ProblemJson)]
    public void AJsonMediaTypeIsParsed(string contentType)
    {
        AzuraCastApiException exception = Map(HttpStatusCode.NotFound, contentType, RecordedKit.NotFoundBody);

        Assert.Equal("NotFoundException", exception.ErrorType);
    }

    [Theory]
    [InlineData(MediaTypeNames.Text.Plain)]
    [InlineData(null)]
    public void AJsonBodyUnderAnotherMediaTypeIsNotParsed(string? contentType)
    {
        const string Body = """{"code":404,"type":"NotFoundException","message":"Gone.","formatted_message":"Gone.","extra_data":{"trace":"SECRET-TRACE"},"success":false}""";

        AzuraCastApiException exception = Map(HttpStatusCode.NotFound, contentType, Body);

        Assert.Null(exception.ErrorType);
        Assert.Empty(exception.ExtraData);
        Assert.Equal(contentType, exception.ContentType);
        Assert.Equal("GET /api/station/1 answered 404.", exception.Message);
        Assert.DoesNotContain("SECRET-TRACE", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("<html>Bad gateway</html>")]
    [InlineData("\uFEFF<html>Bad gateway</html>")]
    [InlineData("\uFEFF   <html>Bad gateway</html>")]
    [InlineData("""["Bad gateway"]""")]
    [InlineData("\uFEFF{\"message\":\"Bad gateway\"}")]
    [InlineData("\uFEFF")]
    public void NoTextOfABodyThatIsNotErrorJsonEntersTheMessage(string body)
    {
        AzuraCastApiException exception = Map(HttpStatusCode.BadGateway, MediaTypeNames.Text.Plain, body);

        Assert.Equal("GET /api/station/1 answered 502.", exception.Message);
    }

    [Fact]
    public void APlainTextBodyIsInTheExcerptButNotInTheExceptionMessage()
    {
        AzuraCastApiException exception = Map(HttpStatusCode.BadGateway, MediaTypeNames.Text.Plain, "Upstream is down");

        Assert.Equal("GET /api/station/1 answered 502.", exception.Message);
        Assert.DoesNotContain("Upstream", exception.Message, StringComparison.Ordinal);
        Assert.Equal("Upstream is down", exception.ResponseExcerpt);
    }

    [Fact]
    public void APlainTextBodyOfAValidationErrorStaysOutOfTheExceptionMessage()
    {
        AzuraCastApiException exception = Map(HttpStatusCode.BadRequest, MediaTypeNames.Text.Plain, "Object(App\\Entity\\Station).name:\n    Taken by SECRET-BODY.\n");

        AzuraCastValidationException validation = Assert.IsType<AzuraCastValidationException>(exception);
        Assert.Equal("GET /api/station/1 answered 400.", validation.Message);
        Assert.Empty(validation.FieldMessages);
        Assert.Contains("SECRET-BODY", validation.ResponseExcerpt, StringComparison.Ordinal);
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

    private static RecordedFixture ServerUnavailable(IReadOnlyDictionary<string, string> headers)
        => new()
        {
            Method = "GET",
            Path = "/api/station/1",
            Status = 503,
            ContentType = MediaTypeNames.Application.Json,
            Headers = headers,
            Body = """{"success":false,"message":"Unavailable.","formatted_message":"Unavailable."}"""
        };

    private static RecordedFixture RateLimited(IReadOnlyDictionary<string, string> headers)
        => new()
        {
            Method = "POST",
            Path = "/api/station/1/playlists",
            Status = 429,
            ContentType = MediaTypeNames.Application.Json,
            Headers = headers,
            Body = """{"success":false,"message":"Too many requests.","formatted_message":"Too many requests."}"""
        };
}
