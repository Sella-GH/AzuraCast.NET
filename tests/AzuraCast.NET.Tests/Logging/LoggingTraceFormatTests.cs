using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api.Logging;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The text of the Trace events: the URL, the headers and the bodies, masked while the switch is off and raw while it is on.
/// </summary>
public sealed class LoggingTraceFormatTests
{
    private const string Page = "/api/station/1/files";

    public static TheoryData<Uri, string> MaskedUrls { get; } = new()
    {
        { new Uri($"https://{LoggingTestKit.Host}{Page}?flag&page=2"), $"{Page}?***&page=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?a=1&&b=2"), $"{Page}?a=***&&b=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?q=a=b"), $"{Page}?q=***" }
    };

    [Theory]
    [MemberData(nameof(MaskedUrls))]
    public void TheUrlIsThePathWithMaskedQueryValuesWhileTheSwitchIsOff(Uri url, string expected)
        => Assert.Equal(expected, AzuraCastTraceFormat.Url(url, logSensitiveData: false));

    [Fact]
    public void TheSecretHeadersShowOnlyMaskCharactersWhileTheSwitchIsOff()
    {
        using HttpRequestMessage request = CreateRequest();
        request.Headers.TryAddWithoutValidation("x-api-key", HttpTestHost.Key);
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer FAKE-TOKEN");
        request.Headers.TryAddWithoutValidation("Proxy-Authorization", "Basic FAKE");
        request.Headers.TryAddWithoutValidation("Cookie", LoggingTestKit.Cookie);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

        string headers = AzuraCastTraceFormat.Headers(request.Headers, contentHeaders: null, request.RequestUri!, logSensitiveData: false);

        Assert.Equal("x-api-key: ***\nAuthorization: ***\nProxy-Authorization: ***\nCookie: ***\nAccept: application/json", headers);
    }

    [Theory]
    [InlineData($"//{LoggingTestKit.Host}/api/file/1?a=1#x", "/api/file/1?a=***")]
    [InlineData($"""https:\\{LoggingTestKit.Host}\x?a=1""", """https:\\\x?a=***""")]
    public void ALocationShowsItsPathAndMaskedQueryOnly(string location, string expected)
    {
        using HttpResponseMessage response = new();
        response.Headers.TryAddWithoutValidation("location", location);

        using HttpRequestMessage request = CreateRequest();

        string headers = AzuraCastTraceFormat.Headers(response.Headers, contentHeaders: null, request.RequestUri!, logSensitiveData: false);

        Assert.Equal($"Location: {expected}", headers);
    }

    [Fact]
    public void AMessageWithoutHeadersSaysSo()
    {
        using HttpRequestMessage request = CreateRequest();

        Assert.Equal("no headers", AzuraCastTraceFormat.Headers(request.Headers, contentHeaders: null, request.RequestUri!, logSensitiveData: false));
    }

    [Fact]
    public void ABodyIsDescribedByItsContentTypeAndLength()
    {
        using StringContent text = new("12345", Encoding.UTF8, MediaTypeNames.Text.Plain);
        using ByteArrayContent bare = new([1, 2, 3]);
        using ByteArrayContent empty = new([]);

        Assert.Equal("text/plain; charset=utf-8, 5 bytes", AzuraCastTraceFormat.DescribeBody(text));
        Assert.Equal("no content type, 3 bytes", AzuraCastTraceFormat.DescribeBody(bare));
        Assert.Equal("no body", AzuraCastTraceFormat.DescribeBody(content: null));
        Assert.Equal("no body", AzuraCastTraceFormat.DescribeBody(empty));
    }

    [Fact]
    public async Task ABodyOfUnknownLengthIsDescribedAsSuchAsync()
    {
        await using FakeHttpForwardOnlyStream stubStream = new(new MemoryStream([1, 2, 3]));
        using StreamContent content = new(stubStream);
        content.Headers.ContentType = new MediaTypeHeaderValue(RecordedKit.AudioType);

        Assert.Equal("audio/mpeg, length unknown", AzuraCastTraceFormat.DescribeBody(content));
        Assert.Equal("audio/mpeg, length unknown", await AzuraCastTraceFormat.RequestBodyAsync(content, logSensitiveData: true, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("windows-1252")]
    [InlineData("")]
    public async Task AnAnswerWithAnUnknownCharsetIsWrittenAsUtf8Async(string charset)
    {
        using ByteArrayContent content = new(Encoding.UTF8.GetBytes("Bad gateway"));
        content.Headers.TryAddWithoutValidation("Content-Type", $"text/html; charset={charset}");

        Assert.Equal("Bad gateway", await AzuraCastTraceFormat.ResponseBodyAsync(content, logSensitiveData: true, TestContext.Current.CancellationToken));
        Assert.Equal("Bad gateway", await AzuraCastTraceFormat.RequestBodyAsync(content, logSensitiveData: true, TestContext.Current.CancellationToken));
    }

    private static HttpRequestMessage CreateRequest()
        => new(HttpMethod.Get, new Uri($"https://{LoggingTestKit.Host}{Page}?currentDirectory={LoggingTestKit.QueryValue}"));
}
