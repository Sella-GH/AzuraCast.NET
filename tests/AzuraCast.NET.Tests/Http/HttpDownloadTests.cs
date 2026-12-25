using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// Downloads: a result that owns the response, so the stream is readable after the call returns.
/// </summary>
public sealed class HttpDownloadTests
{
    private static readonly byte[] Content = [1, 2, 3, 4, 5, 250];

    [Fact]
    public async Task ADownloadIsReadableAfterTheCallReturnsAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => CreateDownload("attachment; filename=\"Rock & Roll.mp3\""));
        using HttpTestHost host = new(stubServer);

        await using AzuraCastDownload download = await host.DownloadAsync();
        await using MemoryStream copy = new();
        await download.Stream.CopyToAsync(copy, TestContext.Current.CancellationToken);

        Assert.Equal(Content, copy.ToArray());
        Assert.Equal(RecordedKit.AudioType, download.ContentType);
        Assert.Equal(Content.Length, download.ContentLength);
        Assert.Equal("Rock & Roll.mp3", download.FileName);
    }

    [Theory]
    [InlineData("attachment; filename=\"../../etc/passwd\"", "passwd")]
    [InlineData("attachment; filename*=UTF-8''Caf%C3%A9.mp3", "Café.mp3")]
    [InlineData("attachment; filename=\"Caf\u00E9.mp3\"", "Café.mp3")]
    [InlineData("attachment", null)]
    [InlineData("attachment; filename=\"..\\..\\boot.ini\"", "boot.ini")]
    [InlineData("attachment; filename=a.mp3", "a.mp3")]
    [InlineData("attachment; filename= a.mp3", "a.mp3")]
    [InlineData("attachment; filename= \"a b.mp3\"", "a b.mp3")]
    [InlineData("attachment; filename=../a.mp3", "a.mp3")]
    [InlineData("attachment; filename=a.mp3; filename*=UTF-8''Caf%C3%A9.mp3", "Café.mp3")]
    [InlineData("attachment; filename=", null)]
    [InlineData("attachment; filename=\"..\"", null)]
    [InlineData("attachment; filename=\".\"", null)]
    [InlineData("attachment; filename=\"dir/\"", null)]
    [InlineData("attachment; filename=\"a:b.mp3\"", null)]
    [InlineData("attachment; filename=\"a|b.mp3\"", null)]
    [InlineData("attachment; filename=\"a*b?.mp3\"", null)]
    [InlineData("attachment; filename*=UTF-8''a%00b.mp3", null)]
    [InlineData("attachment; filename*=UTF-8''a%0Ab.mp3", null)]
    [InlineData("attachment; filename*=UTF-8''a%7Fb.mp3", null)]
    [InlineData("attachment; filename*=UTF-8''a%C2%85b.mp3", null)]
    public async Task TheFileNameHasNoDirectoryAsync(string disposition, string? expected)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => CreateDownload(disposition));
        using HttpTestHost host = new(stubServer);

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Equal(expected, download.FileName);
    }

    [Theory]
    [InlineData("playlist_hits_(2024).m3u", "playlist_hits_(2024).m3u")]
    [InlineData("playlist_mix,_ab.m3u", "playlist_mix,_ab.m3u")]
    [InlineData("playlist_m\u00C3\u00BCll_[x].json", "playlist_müll_[x].json")]
    [InlineData("playlist_m\u00FCll_[x].json", null)]
    [InlineData("playlist_\u00C3.json", null)]
    public async Task ThePlainFileNameOfAPlaylistExportIsReadAsync(string sent, string? expected)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => CreateDownload($"attachment; filename={sent}"));
        using HttpTestHost host = new(stubServer);

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Equal(expected, download.FileName);
    }

    [Fact]
    public async Task ADownloadThatFailsIsAnApiExceptionWithTheServersMessageAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, """{"code":404,"type":"NotFoundException","message":"File not found.","formatted_message":"File not found.","extra_data":[],"success":false}""");
        using HttpTestHost host = new(stubServer);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(host.DownloadAsync);

        Assert.Contains("File not found.", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DisposingTheDownloadReleasesTheStreamAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => CreateDownload("attachment; filename=a.mp3"));
        using HttpTestHost host = new(stubServer);

        Stream stream;
        await using (AzuraCastDownload download = await host.DownloadAsync())
        {
            stream = download.Stream;
        }

        await Assert.ThrowsAnyAsync<ObjectDisposedException>(async () => await stream.ReadExactlyAsync(new byte[1], TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task DisposingTheDownloadWithoutWaitingReleasesTheStreamAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => CreateDownload("attachment; filename=a.mp3"));
        using HttpTestHost host = new(stubServer);

        Stream stream;
#pragma warning disable CA1849, MA0042, RCS1261, S6966 // The synchronous Dispose is the path under test (2026-12-13).
        using (AzuraCastDownload download = await host.DownloadAsync())
        {
            stream = download.Stream;
        }
#pragma warning restore CA1849, MA0042, RCS1261, S6966

        await Assert.ThrowsAnyAsync<ObjectDisposedException>(async () => await stream.ReadExactlyAsync(new byte[1], TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task TheBodyTimeoutDoesNotLimitTheReadOfADownloadAsync()
    {
        FakeHttpTimerClock stubClock = new();
        TimeSpan delay = TimeSpan.FromMilliseconds(400);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ =>
        {
            HttpResponseMessage response = new(HttpStatusCode.OK) { Content = new StreamContent(new FakeHttpSlowStream(delay, Content, stubClock)) };
            response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(RecordedKit.AudioType);
            return response;
        });
        using HttpTestHost host = new(stubServer, bodyTimeout: TimeSpan.FromMilliseconds(100), timeProvider: stubClock);

        await using AzuraCastDownload download = await host.DownloadAsync();
        await using MemoryStream copy = new();
        Task<Exception?> reading = Record.ExceptionAsync(async () => await download.Stream.CopyToAsync(copy, TestContext.Current.CancellationToken)).AsTask();
        await stubClock.WaitForTimerAsync(delay);
        stubClock.Advance(delay);
        Assert.Null(await reading);

        Assert.Equal(Content, copy.ToArray());
    }

    private static HttpResponseMessage CreateDownload(string disposition)
    {
        HttpResponseMessage response = new(HttpStatusCode.OK) { Content = new ByteArrayContent(Content) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(RecordedKit.AudioType);
        response.Content.Headers.TryAddWithoutValidation("Content-Disposition", disposition);
        return response;
    }
}
