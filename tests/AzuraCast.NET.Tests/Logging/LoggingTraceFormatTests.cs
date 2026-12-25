using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Stations.Playlists;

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
        { new Uri($"https://{LoggingTestKit.Host}{Page}"), Page },
        { new Uri($"https://{LoggingTestKit.Host}:8443{Page}?page=2&per_page=5"), $"{Page}?page=***&per_page=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?flag&page=2"), $"{Page}?***&page=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?page="), $"{Page}?page=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?a=1&&b=2"), $"{Page}?a=***&&b=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?filter%5Btype%5D=a%20b&x=%26"), $"{Page}?filter%5Btype%5D=***&x=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?page=2#top"), $"{Page}?page=***" },
        { new Uri($"https://{LoggingTestKit.Host}{Page}?q=a=b"), $"{Page}?q=***" }
    };

    [Theory]
    [MemberData(nameof(MaskedUrls))]
    public void TheUrlIsThePathWithMaskedQueryValuesWhileTheSwitchIsOff(Uri url, string expected)
        => Assert.Equal(expected, AzuraCastTraceFormat.Url(url, logSensitiveData: false));

    [Fact]
    public void ARelativeUrlIsMaskedLikeAnAbsoluteOne()
        => Assert.Equal($"{Page}?page=***", AzuraCastTraceFormat.Url(new Uri($"{Page}?page=2", UriKind.Relative), logSensitiveData: false));

    [Fact]
    public void TheUrlIsTheAbsoluteAddressAsSentWhileTheSwitchIsOn()
    {
        Uri address = new($"https://{LoggingTestKit.Host}:8443{Page}?page=2&q=a%20b");

        Assert.Equal(address.AbsoluteUri, AzuraCastTraceFormat.Url(address, logSensitiveData: true));
    }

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

    [Fact]
    public void ASetCookieOfAnAnswerIsMaskedAndTheOtherHeadersAreKept()
    {
        using HttpResponseMessage response = new();
        response.Headers.TryAddWithoutValidation("Set-Cookie", $"{LoggingTestKit.Cookie}; Secure");
        response.Headers.TryAddWithoutValidation("Server", "FAKE-SERVER");
        response.Content = new StringContent("[]", Encoding.UTF8, MediaTypeNames.Application.Json);

        using HttpRequestMessage request = CreateRequest();

        string headers = AzuraCastTraceFormat.Headers(response.Headers, response.Content.Headers, request.RequestUri!, logSensitiveData: false);

        Assert.Equal("Set-Cookie: ***\nServer: FAKE-SERVER\nContent-Type: application/json; charset=utf-8", headers);
    }

    [Fact]
    public void TheHostAndTheQueryOfARequestAreRemovedFromTheValueOfAnyOtherHeader()
    {
        using HttpRequestMessage request = CreateRequest();
        request.Headers.TryAddWithoutValidation("X-Echo", $"see https://{LoggingTestKit.Host}{Page}?currentDirectory={LoggingTestKit.QueryValue}");

        string headers = AzuraCastTraceFormat.Headers(request.Headers, contentHeaders: null, request.RequestUri!, logSensitiveData: false);

        Assert.Equal($"X-Echo: see https://{Page}", headers);
    }

    [Theory]
    [InlineData($"https://{LoggingTestKit.Host}/api/file/1?token=FAKE-TOKEN", "/api/file/1?token=***")]
    [InlineData($"https://{LoggingTestKit.Host}:8443/api/file/1", "/api/file/1")]
    [InlineData($"https://{LoggingTestKit.Host}", "/")]
    [InlineData($"//{LoggingTestKit.Host}/api/file/1?a=1#x", "/api/file/1?a=***")]
    [InlineData("/api/file/1?a=1&b", "/api/file/1?a=***&***")]
    [InlineData("file/1", "/api/station/1/file/1")]
    [InlineData($"https:{LoggingTestKit.Host}/x?a=1", "/api/station/1//x?a=***")]
    [InlineData($"https:/{LoggingTestKit.Host}/x?a=1", "//x?a=***")]
    [InlineData($"""https:\\{LoggingTestKit.Host}\x?a=1""", """https:\\\x?a=***""")]
    [InlineData($"HTTPS://user:pw@{LoggingTestKit.Host}:8443/x?a=1", "/x?a=***")]
    [InlineData($"//{LoggingTestKit.Host}", "/")]
    public void ALocationShowsItsPathAndMaskedQueryOnly(string location, string expected)
    {
        using HttpResponseMessage response = new();
        response.Headers.TryAddWithoutValidation("location", location);

        using HttpRequestMessage request = CreateRequest();

        string headers = AzuraCastTraceFormat.Headers(response.Headers, contentHeaders: null, request.RequestUri!, logSensitiveData: false);

        Assert.Equal($"Location: {expected}", headers);
    }

    [Fact]
    public void TheKeyOfTheConnectionIsRemovedFromEveryValueWhileTheSwitchIsOff()
    {
        using HttpRequestMessage request = CreateRequest();
        request.Headers.TryAddWithoutValidation("X-Copy", $"token {HttpTestHost.Key}");
        request.Headers.TryAddWithoutValidation("X-Other", "kept");

        string headers = AzuraCastTraceFormat.Headers(request.Headers, contentHeaders: null, request.RequestUri!, logSensitiveData: false, HttpTestHost.Key);
        string url = AzuraCastTraceFormat.Url(new Uri($"https://{LoggingTestKit.Host}/api/{HttpTestHost.Key}/x"), logSensitiveData: false, HttpTestHost.Key);

        Assert.Equal("X-Copy: token ***\nX-Other: kept", headers);
        Assert.Equal("/api/***/x", url);
    }

    [Theory]
    [InlineData("ab%3Acd")]
    [InlineData("ab%3acd")]
    [InlineData("AB:CD")]
    public void AnEscapedKeyIsRemovedToo(string echo)
    {
        using HttpRequestMessage request = CreateRequest();
        request.Headers.TryAddWithoutValidation("X-Copy", $"token {echo}");

        string headers = AzuraCastTraceFormat.Headers(request.Headers, contentHeaders: null, request.RequestUri!, logSensitiveData: false, "ab:cd");
        string url = AzuraCastTraceFormat.Url(new Uri($"https://{LoggingTestKit.Host}/api/{echo}/x"), logSensitiveData: false, "ab:cd");

        Assert.Equal("X-Copy: token ***", headers);
        Assert.Equal("/api/***/x", url);
    }

    [Fact]
    public void EveryHeaderIsWrittenAsItIsWhileTheSwitchIsOn()
    {
        using HttpRequestMessage request = CreateRequest();
        request.Headers.TryAddWithoutValidation(RecordedAzuraCastClient.KeyHeader, HttpTestHost.Key);
        request.Headers.TryAddWithoutValidation("Cookie", LoggingTestKit.Cookie);
        request.Headers.TryAddWithoutValidation("X-Echo", $"https://{LoggingTestKit.Host}/x?a=1");
        using StringContent content = new("abc", Encoding.UTF8, MediaTypeNames.Text.Plain);

        string headers = AzuraCastTraceFormat.Headers(request.Headers, content.Headers, request.RequestUri!, logSensitiveData: true);

        Assert.Equal($"X-API-Key: {HttpTestHost.Key}\nCookie: {LoggingTestKit.Cookie}\nX-Echo: https://{LoggingTestKit.Host}/x?a=1\nContent-Type: text/plain; charset=utf-8", headers);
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

    [Fact]
    public async Task AJsonBodyIsWrittenInFullOnlyWhileTheSwitchIsOnAsync()
    {
        using JsonContent json = CreateJson();
        using StringContent text = new("plain", Encoding.UTF8, MediaTypeNames.Text.Plain);
        using ByteArrayContent bytes = new(Encoding.UTF8.GetBytes("raw"));

        Assert.Equal(RecordedKit.PlaylistBody, await AzuraCastTraceFormat.RequestBodyAsync(json, logSensitiveData: true, TestContext.Current.CancellationToken));
        Assert.Equal("plain", await AzuraCastTraceFormat.RequestBodyAsync(text, logSensitiveData: true, TestContext.Current.CancellationToken));
        Assert.Equal("raw", await AzuraCastTraceFormat.RequestBodyAsync(bytes, logSensitiveData: true, TestContext.Current.CancellationToken));
        Assert.Equal("text/plain; charset=utf-8, 5 bytes", await AzuraCastTraceFormat.RequestBodyAsync(text, logSensitiveData: false, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task AStreamAMultipartAndAnUploadAreNeverReadAsync()
    {
        FakeLoggingCountingStream mockCounted = new([1, 2, 3, 4]);
        using StreamContent stream = new(mockCounted);
        using AzuraCastUploadContent upload = new(mockCounted, RecordedKit.AudioType);
        using MultipartFormDataContent form = new() { { upload, "file", "a.mp3" } };

        string streamBody = await AzuraCastTraceFormat.RequestBodyAsync(stream, logSensitiveData: true, TestContext.Current.CancellationToken);
        string uploadBody = await AzuraCastTraceFormat.RequestBodyAsync(upload, logSensitiveData: true, TestContext.Current.CancellationToken);
        string formBody = await AzuraCastTraceFormat.RequestBodyAsync(form, logSensitiveData: true, TestContext.Current.CancellationToken);

        Assert.Equal(0, mockCounted.Reads);
        Assert.StartsWith("audio/mpeg, 4 bytes", uploadBody, StringComparison.Ordinal);
        Assert.StartsWith("multipart/form-data; boundary=", formBody, StringComparison.Ordinal);
        Assert.EndsWith(" bytes", formBody, StringComparison.Ordinal);
        Assert.Equal("no content type, 4 bytes", streamBody);
    }

    [Fact]
    public async Task ABufferedAnswerIsWrittenInFullOnlyWhileTheSwitchIsOnAsync()
    {
        using StringContent content = new("""{"a":1}""", Encoding.UTF8, MediaTypeNames.Application.Json);

        Assert.Equal("""{"a":1}""", await AzuraCastTraceFormat.ResponseBodyAsync(content, logSensitiveData: true, TestContext.Current.CancellationToken));
        Assert.Equal("application/json; charset=utf-8, 7 bytes", await AzuraCastTraceFormat.ResponseBodyAsync(content, logSensitiveData: false, TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("windows-1252")]
    [InlineData("\"no-such-charset\"")]
    [InlineData("")]
    public async Task AnAnswerWithAnUnknownCharsetIsWrittenAsUtf8Async(string charset)
    {
        using ByteArrayContent content = new(Encoding.UTF8.GetBytes("Bad gateway"));
        content.Headers.TryAddWithoutValidation("Content-Type", $"text/html; charset={charset}");

        Assert.Equal("Bad gateway", await AzuraCastTraceFormat.ResponseBodyAsync(content, logSensitiveData: true, TestContext.Current.CancellationToken));
        Assert.Equal("Bad gateway", await AzuraCastTraceFormat.RequestBodyAsync(content, logSensitiveData: true, TestContext.Current.CancellationToken));
    }

    private static JsonContent CreateJson()
    {
        AzuraCastStationPlaylistCreateRequest body = new() { Name = "Morning" };
        return JsonContent.Create(body, StationsPlaylistsOperations.AddPlaylist.BodyTypeInfo!);
    }

    private static HttpRequestMessage CreateRequest()
        => new(HttpMethod.Get, new Uri($"https://{LoggingTestKit.Host}{Page}?currentDirectory={LoggingTestKit.QueryValue}"));
}
