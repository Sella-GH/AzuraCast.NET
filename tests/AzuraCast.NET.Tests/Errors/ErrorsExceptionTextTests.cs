using System;
using System.Collections.Generic;
using System.Globalization;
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
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// What <c language="csharp">ToString()</c> of the exceptions shows: every property with a value, never a secret of the request, and no value on more than its own line.
/// </summary>
public sealed class ErrorsExceptionTextTests
{
    private const string Host = "secret-host.invalid";
    private const string ApiKey = """FAKE/KEY"0123""";
    private const string JsonApiKey = """FAKE\/KEY\"0123""";
    private const string Cookie = "COOKIE-SECRET-77";

    private static readonly Uri RequestUri = new($"https://{Host}:8443/api/station/1?token=QUERY-SECRET-5521");
    private static readonly string[] Secrets = [Host, "8443", "FAKE", "0123", "QUERY-SECRET", "COOKIE-SECRET"];

    [Fact]
    public void TheTextOfAnErrorAnswerShowsTheServersValuesWithoutTheSecretsOfTheRequest()
    {
        string url = $"""https:\/\/{Host}:8443\/api\/station\/1?token=QUERY-SECRET-5521""";
        string extra = $$"""{"class":"Error","url":"See {{url}} now","trace":[{"args":["{{JsonApiKey}}","{{Cookie}}",12,"at\n{{Host}}"]}],"{{JsonApiKey}}":"under the key"}""";
        string body = $$"""{"code":400,"type":"Echo {{JsonApiKey}} end","message":"Object(App\\Entity\\Station).name:\n    Echo {{JsonApiKey}} end. (code x)\n","formatted_message":"<b>{{Host}}:8443</b> {{JsonApiKey}}","extra_data":{{extra}},"success":false}""";

        AzuraCastApiException exception = AzuraCastErrorMapper.Create(NullLoggerFactory.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.BadRequest, MediaTypeNames.Application.Json, Encoding.UTF8.GetBytes(body), retryAfter: null, ApiKey, Cookie);

        string text = exception.ToString();
        Assert.All(Secrets, secret => Assert.DoesNotContain(secret, text, StringComparison.OrdinalIgnoreCase));
        AssertLine(text, "ErrorType: Echo end");
        AssertLine(text, "FormattedMessage: <b></b>");
        AssertLine(text, "ExtraData[class]: Error");
        AssertLine(text, "ExtraData[url]: See https:///api/station/1 now");
        AssertLine(text, """ExtraData[trace]: [{"args":["","",12,"at\n"]}]""");
        AssertLine(text, "ExtraData[]: under the key");
        AssertLine(text, "FieldMessages[name]: Echo end.");
        Assert.Contains(ApiKey, exception.ErrorType, StringComparison.Ordinal);
        Assert.Contains(Host, exception.FormattedMessage, StringComparison.Ordinal);
        Assert.Contains(Host, exception.ExtraData["url"].GetString(), StringComparison.Ordinal);
        Assert.Contains(ApiKey, Assert.Single(Assert.IsType<AzuraCastValidationException>(exception).FieldMessages["name"]), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.OK)]
    public async Task TheTextOfAFailedCallHidesTheKeyOfItsConnectionAsync(HttpStatusCode status)
    {
        string body = $$"""{"code":404,"type":"Error","message":"Gone","formatted_message":"Echo {{HttpTestHost.Key}} end","success":false}""";
        using FakeHttpHandler server = FakeHttpHandler.Answering(status, MediaTypeNames.Application.Json, body);
        using HttpTestHost host = new(server);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> request = new(HttpTestDescriptions.Describe("getEcho", HttpMethod.Get, "/status", AzuraCastResponseKind.Status, AzuraCastJsonContext.Default.AzuraCastStatus));

        AzuraCastException exception = await Assert.ThrowsAnyAsync<AzuraCastException>(async () => await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken));

        string text = exception.ToString();
        AssertLine(text, "FormattedMessage: Echo end");
        Assert.DoesNotContain(HttpTestHost.Key, text, StringComparison.Ordinal);
        Assert.Contains(HttpTestHost.Key, exception.FormattedMessage, StringComparison.Ordinal);
        Assert.True(text.IndexOf("   at ", StringComparison.Ordinal) is >= 0 and var trace && trace < text.IndexOf("Method: GET", StringComparison.Ordinal));
    }

    [Fact]
    public void TheContentTypeOfAnAnswerThatCannotBeReadShowsNoHost()
    {
        const string ContentType = $"text/{Host}";
        AzuraCastResponseFormatException[] exceptions =
        [
            AzuraCastExceptionWrapper.CreateNotJson(NullLoggerFactory.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.OK, ContentType, "<html></html>"u8),
            AzuraCastExceptionWrapper.CreateUnreadable(HttpMethod.Get, RequestUri, HttpStatusCode.OK, ContentType, new InvalidOperationException("Inner.")),
            AzuraCastExceptionWrapper.CreateMissingCookie(HttpMethod.Get, RequestUri, HttpStatusCode.OK, ContentType, "app_session")
        ];

        Assert.All(exceptions, static exception => AssertLine(exception.ToString(), "ContentType: text/"));
        Assert.All(exceptions, static exception => Assert.Equal(ContentType, exception.ContentType));
    }

    [Fact]
    public async Task TheContentTypeOfSomethingThatIsNoEventStreamShowsNoHostAsync()
    {
        const string ContentType = $"text/{ResponseAnonymiser.Host}";
        using FakeHttpHandler server = FakeHttpHandler.Answering(HttpStatusCode.OK, ContentType, "x");
        using HttpTestHost host = new(server);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await LoggingTestKit.OpenEventStreamAsync(host));

        AssertLine(exception.ToString(), "ContentType: text/");
        Assert.Equal(ContentType, exception.ContentType);
    }

    [Fact]
    public async Task TheTextOfAFinalDisconnectShowsTheCodeAndTheReasonWithoutTheKeyAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(LiveFeedFrames.Publication + LiveFeedFrames.Frame($$$"""{"disconnect":{"code":3501,"reason":"Echo {{{RecordedAzuraCastClient.Key}}} end"}}"""));

        AzuraCastLiveDisconnectedException exception = await Assert.ThrowsAsync<AzuraCastLiveDisconnectedException>(async () => await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 2));

        string text = exception.ToString();
        AssertLine(text, "DisconnectCode: 3501");
        AssertLine(text, "DisconnectReason: Echo end");
        Assert.DoesNotContain(RecordedAzuraCastClient.Key, text, StringComparison.Ordinal);
        Assert.Contains(RecordedAzuraCastClient.Key, exception.DisconnectReason, StringComparison.Ordinal);
    }

    [Fact]
    public void AnExceptionWithoutARequestShowsEveryPropertyOnceAsItIsForTheInvariantCulture()
    {
        using JsonDocument data = JsonDocument.Parse("""{"class":"Error","line":-12,"list":[ 1, "two" ],"nothing":null}""");
        AzuraCastValidationException exception = new("It failed.")
        {
            Method = HttpMethod.Post,
            RequestPath = "/api/x",
            StatusCode = HttpStatusCode.BadRequest,
            ErrorType = "SomeType",
            ErrorCode = -5,
            FormattedMessage = "<b>Bad</b>",
            ContentType = "text/html",
            ResponseExcerpt = "The start",
            RetryAfter = TimeSpan.FromSeconds(90),
            ExtraData = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
            {
                ["class"] = data.RootElement.GetProperty("class"),
                ["line"] = data.RootElement.GetProperty("line"),
                ["list"] = data.RootElement.GetProperty("list"),
                ["nothing"] = data.RootElement.GetProperty("nothing")
            },
            FieldMessages = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["name"] = ["A.", "B."] }
        };
        string[] expected =
        [
            "AzuraCast.Api.Errors.AzuraCastValidationException: It failed.",
            "Method: POST",
            "RequestPath: /api/x",
            "StatusCode: 400",
            "ErrorType: SomeType",
            "ErrorCode: -5",
            "FormattedMessage: <b>Bad</b>",
            "ContentType: text/html",
            "ResponseExcerpt: The start",
            "ExtraData[class]: Error",
            "ExtraData[line]: -12",
            """ExtraData[list]: [1,"two"]""",
            "ExtraData[nothing]: null",
            "RetryAfter: 00:01:30",
            "FieldMessages[name]: A. B."
        ];

        string text = ToStringWithAnotherNegativeSign(exception);

        Assert.Equal(string.Join(Environment.NewLine, expected), text);
    }

    [Fact]
    public void AnExceptionWithoutValuesShowsNoPropertyLine()
    {
        AzuraCastValidationException validation = new("It failed.") { ErrorType = string.Empty, FormattedMessage = " \r\n " };
        AzuraCastLiveDisconnectedException disconnected = new("It ended.");

        Assert.Equal("AzuraCast.Api.Errors.AzuraCastValidationException: It failed.", validation.ToString());
        Assert.Equal("AzuraCast.Api.Errors.AzuraCastLiveDisconnectedException: It ended.", disconnected.ToString());
    }

    [Fact]
    public void AValueCannotStartALineOfItsOwn()
    {
        AzuraCastLiveDisconnectedException exception = new("It ended.") { DisconnectReason = "a\r\nERROR: forged\u001b[31m\u0085b\u2028c\0d" };

        string text = exception.ToString();

        Assert.Equal($"AzuraCast.Api.Errors.AzuraCastLiveDisconnectedException: It ended.{Environment.NewLine}DisconnectReason: a ERROR: forged [31m b c d", text);
    }

    [Fact]
    public void AValueIsCutAfterFiveHundredCharacters()
    {
        AzuraCastException exception = new("It failed.") { FormattedMessage = new string('x', 501), ErrorType = new string('y', 500) };

        string text = exception.ToString();

        AssertLine(text, $"FormattedMessage: {new string('x', 500)}...");
        AssertLine(text, $"ErrorType: {new string('y', 500)}");
    }

    [Fact]
    public void ASecretThatTheLimitWouldCutLeavesNoPartOfItself()
    {
        string body = $$"""{"code":500,"type":"Error","message":"Boom.","formatted_message":"{{new string('x', 495)}} {{JsonApiKey}}","success":false}""";

        AzuraCastApiException exception = AzuraCastErrorMapper.Create(NullLoggerFactory.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, Encoding.UTF8.GetBytes(body), retryAfter: null, ApiKey);

        Assert.DoesNotContain("FAK", exception.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void HalfASurrogatePairInTheExtraDataMakesNeitherTheMappingNorTheTextThrow()
    {
        byte[] body = """{"code":500,"type":"Error","message":"Boom.","formatted_message":"x","extra_data":{"bad":"\ud800","nested":["\udc00"]},"success":false}"""u8.ToArray();

        AzuraCastApiException exception = AzuraCastErrorMapper.Create(NullLoggerFactory.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, body, retryAfter: null);

        AssertLine(exception.ToString(), "ExtraData[bad]: (unreadable)");
        AssertLine(exception.ToString(), "ExtraData[nested]: (unreadable)");
    }

    private static void AssertLine(string text, string line)
        => Assert.Contains(line, text.Split(Environment.NewLine), StringComparer.Ordinal);

    private static string ToStringWithAnotherNegativeSign(Exception exception)
    {
        CultureInfo before = CultureInfo.CurrentCulture;
        CultureInfo other = new(string.Empty);
        other.NumberFormat.NegativeSign = "~";
        CultureInfo.CurrentCulture = other;
        try
        {
            return exception.ToString();
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }
}
