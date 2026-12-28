using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Stations.Webhooks;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Webhooks;

/// <summary>
/// The parser of webhook bodies reads every recorded body of the generic webhook and rejects what is no payload with the library's exception.
/// </summary>
public sealed class WebhookPayloadTests
{
    private static string WebhookDirectory { get; } = Path.Join(FixtureFiles.Directory, "Webhooks");

    private static readonly (string File, bool IsOnline, bool IsLive, int Listeners)[] Expected =
    [
        ("listener-gained.json", true, false, 1),
        ("listener-lost.json", true, false, 0),
        ("live-connect.json", true, true, 0),
        ("live-disconnect.json", true, false, 0),
        ("song-changed-live.json", true, true, 0),
        ("song-changed.json", true, false, 0),
        ("station-offline.json", false, false, 0),
        ("station-online.json", true, false, 0),
        ("test-button.json", true, false, 0)
    ];

    public static TheoryData<string, bool, bool, int> Recordings()
    {
        TheoryData<string, bool, bool, int> data = [];
        foreach ((string file, bool isOnline, bool isLive, int listeners) in Expected)
        {
            data.Add(file, isOnline, isLive, listeners);
        }

        return data;
    }

    public static TheoryData<string> Malformed()
        => [string.Empty, "   ", "null", "[]", "42", "\"text\"", "{}", """{"ping":1}""", """{"station":""", "<html></html>", "not json"];

    [Theory]
    [MemberData(nameof(Recordings))]
    public void ARecordedBodyParsesIntoItsNowPlayingObject(string file, bool isOnline, bool isLive, int listeners)
    {
        AzuraCastNowPlaying payload = AzuraCastWebhookPayload.Parse(ReadBody(file));

        Assert.Equal(isOnline, payload.IsOnline);
        Assert.Equal(isLive, payload.Live.IsLive);
        Assert.Equal(listeners, payload.Listeners.Current);
        Assert.NotEmpty(payload.Station.Shortcode);
        Assert.NotEmpty(payload.SongHistory);
    }

    [Fact]
    public void EveryRecordedBodyIsListed()
        => Assert.Empty(Directory.EnumerateFiles(WebhookDirectory, "*.json").Select(Path.GetFileName).Except(Expected.Select(static row => row.File), StringComparer.Ordinal));

    [Theory]
    [InlineData("""{"station":""", """{"is_online":true,"station":""")]
    [InlineData("\"is_online\":", "\"is_online\":true,\"is_online\":")]
    public void ABodyWithADuplicatePropertyFailsWithTheLibraryException(string anchor, string replacement)
    {
        string text = Encoding.UTF8.GetString(ReadBody("test-button.json"));
        Assert.Contains(anchor, text, StringComparison.Ordinal);
        byte[] body = Encoding.UTF8.GetBytes(text.Replace(anchor, replacement, StringComparison.Ordinal));

        AzuraCastResponseFormatException exception = Assert.Throws<AzuraCastResponseFormatException>(() => AzuraCastWebhookPayload.Parse(body));

        Assert.IsType<JsonException>(exception.InnerException, exactMatch: false);
    }

    [Fact]
    public void ALiveBodyNamesTheDjAndKeepsTheSongOfTheDj()
    {
        AzuraCastNowPlaying payload = AzuraCastWebhookPayload.Parse(ReadBody("song-changed-live.json"));

        Assert.Equal("Probe DJ", payload.Live.StreamerName);
        Assert.Equal("Probe DJ", payload.NowPlaying?.Streamer);
    }

    [Theory]
    [MemberData(nameof(Recordings))]
    public async Task AStreamGivesTheSameResultAsTheSpanAsync(string file, bool isOnline, bool isLive, int listeners)
    {
        byte[] body = ReadBody(file);
        await using MemoryStream stream = new(body);

        AzuraCastNowPlaying fromStream = await AzuraCastWebhookPayload.ParseAsync(stream, cancellationToken: TestContext.Current.CancellationToken);
        AzuraCastNowPlaying fromSpan = AzuraCastWebhookPayload.Parse(body);

        Assert.Equal(fromSpan.Station.Shortcode, fromStream.Station.Shortcode);
        Assert.Equal(fromSpan.NowPlaying?.ShId, fromStream.NowPlaying?.ShId);
        Assert.Equal(fromSpan.SongHistory.Count, fromStream.SongHistory.Count);
        Assert.Equal(isOnline, fromStream.IsOnline);
        Assert.Equal(isLive, fromStream.Live.IsLive);
        Assert.Equal(listeners, fromStream.Listeners.Current);
    }

    [Fact]
    public async Task AStreamStaysOpenAsync()
    {
        await using MemoryStream stream = new(ReadBody("test-button.json"));

        _ = await AzuraCastWebhookPayload.ParseAsync(stream, cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(stream.CanRead);
    }

    [Fact]
    public async Task ATruncatedBodyOfAStreamFailsWithTheLibraryExceptionAsync()
    {
        byte[] body = ReadBody("test-button.json");
        await using MemoryStream stream = new(body, 0, body.Length / 2);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await AzuraCastWebhookPayload.ParseAsync(stream, cancellationToken: TestContext.Current.CancellationToken));

        Assert.IsType<JsonException>(exception.InnerException, exactMatch: false);
    }

    [Fact]
    public async Task ABodyAtTheLimitParsesAsync()
    {
        byte[] body = ReadBody("test-button.json");
        await using MemoryStream stream = new(body);

        AzuraCastNowPlaying payload = await AzuraCastWebhookPayload.ParseAsync(stream, body.Length, TestContext.Current.CancellationToken);

        Assert.NotEmpty(payload.Station.Shortcode);
    }

    [Fact]
    public async Task ABodyOneByteOverTheLimitFailsAsync()
    {
        byte[] body = ReadBody("test-button.json");
        await using FakeWebhookCountingStream mockStream = new(body);

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await AzuraCastWebhookPayload.ParseAsync(mockStream, body.Length - 1, TestContext.Current.CancellationToken));

        Assert.Null(exception.InnerException);
        Assert.Null(exception.ResponseExcerpt);
    }

    [Fact]
    public async Task AStreamThatNeverEndsIsReadOnlyOneByteOverTheLimitAsync()
    {
        const int Limit = 200_000;
        await using FakeWebhookCountingStream mockStream = new();

        _ = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await AzuraCastWebhookPayload.ParseAsync(mockStream, Limit, TestContext.Current.CancellationToken));

        Assert.Equal(Limit + 1, mockStream.BytesRead);
    }

    [Fact]
    public async Task AStreamThatNeverEndsIsReadUpToTheDefaultLimitAsync()
    {
        await using FakeWebhookCountingStream mockStream = new();

        _ = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await AzuraCastWebhookPayload.ParseAsync(mockStream, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal(AzuraCastWebhookPayload.DefaultMaxBytes + 1, mockStream.BytesRead);
    }

    [Fact]
    public async Task ASeekableStreamLongerThanTheLimitFailsWithoutReadingAsync()
    {
        await using FakeWebhookCountingStream mockStream = new(length: 1001);

        _ = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await AzuraCastWebhookPayload.ParseAsync(mockStream, 1000, TestContext.Current.CancellationToken));

        Assert.Equal(0, mockStream.BytesRead);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ALimitThatIsNotPositiveIsRejectedAsync(long limit)
    {
        await using MemoryStream stream = new(ReadBody("test-button.json"));

        ArgumentOutOfRangeException exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await AzuraCastWebhookPayload.ParseAsync(stream, limit, TestContext.Current.CancellationToken));

        Assert.Equal("maxBytes", exception.ParamName);
    }

    [Fact]
    public async Task ANullStreamIsRejectedAsync()
    {
        ArgumentNullException exception = await Assert.ThrowsAsync<ArgumentNullException>(static async () => await AzuraCastWebhookPayload.ParseAsync(NullArgument.Of<Stream>(), cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("utf8Json", exception.ParamName);
    }

    [Fact]
    public async Task ACancelledTokenCancelsTheReadOfAStreamAsync()
    {
        await using MemoryStream stream = new(ReadBody("test-button.json"));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await AzuraCastWebhookPayload.ParseAsync(stream, cancellationToken: new CancellationToken(canceled: true)));
    }

    [Theory]
    [MemberData(nameof(Malformed))]
    public void ABodyThatIsNoPayloadFailsWithTheLibraryException(string body)
    {
        AzuraCastResponseFormatException exception = Assert.Throws<AzuraCastResponseFormatException>(() => AzuraCastWebhookPayload.Parse(Encoding.UTF8.GetBytes(body)));

        string? expected = (string.IsNullOrWhiteSpace(body)) ? null : body;

        Assert.Equal(expected, exception.ResponseExcerpt);
        Assert.True(exception.InnerException is null or JsonException);
    }

    [Fact]
    public void ATruncatedBodyFailsWithTheJsonExceptionAsInnerException()
    {
        byte[] body = ReadBody("test-button.json");

        AzuraCastResponseFormatException exception = Assert.Throws<AzuraCastResponseFormatException>(() => AzuraCastWebhookPayload.Parse(body.AsSpan(0, body.Length / 2)));

        Assert.IsType<JsonException>(exception.InnerException, exactMatch: false);
    }

    [Fact]
    public void TheExcerptIsShort()
    {
        byte[] body = Encoding.UTF8.GetBytes("[" + new string('1', 5000));

        AzuraCastResponseFormatException exception = Assert.Throws<AzuraCastResponseFormatException>(() => AzuraCastWebhookPayload.Parse(body));

        Assert.Equal("[" + new string('1', 299) + "...", exception.ResponseExcerpt);
    }

    [Fact]
    public void AnExcerptThatCutsAUtf8SequenceKeepsNoReplacementCharacter()
    {
        byte[] body = Encoding.UTF8.GetBytes("x" + new string(' ', 1198) + "\U0001F600 tail");

        AzuraCastResponseFormatException exception = Assert.Throws<AzuraCastResponseFormatException>(() => AzuraCastWebhookPayload.Parse(body));

        Assert.Equal("x", exception.ResponseExcerpt);
    }

    private static byte[] ReadBody(string file)
        => Encoding.UTF8.GetBytes(FixtureStore.Read(Path.Join(WebhookDirectory, file)).Body ?? string.Empty);
}
