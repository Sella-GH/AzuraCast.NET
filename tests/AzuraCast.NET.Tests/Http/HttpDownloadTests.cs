using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// Downloads: a result that owns the response, so the stream is readable after the call returns.
/// </summary>
public sealed class HttpDownloadTests
{
    private static readonly byte[] Content = [1, 2, 3, 4, 5, 250];

    [Theory]
    [InlineData("attachment; filename=\"../../etc/passwd\"", "passwd")]
    [InlineData("attachment; filename=\"..\\..\\boot.ini\"", "boot.ini")]
    [InlineData("attachment; filename= a.mp3", "a.mp3")]
    [InlineData("attachment; filename=a.mp3; filename*=UTF-8''Caf%C3%A9.mp3", "Café.mp3")]
    [InlineData("attachment; filename=\"..\"", null)]
    [InlineData("attachment; filename=", null)]
    [InlineData("attachment; filename=\"dir/\"", null)]
    [InlineData("attachment; filename=\"a:b.mp3\"", null)]
    [InlineData("attachment; filename=\"a|b.mp3\"", null)]
    [InlineData("attachment; filename=\"a*b?.mp3\"", null)]
    [InlineData("attachment; filename*=UTF-8''a%00b.mp3", null)]
    [InlineData("attachment; filename*=UTF-8''a%0Ab.mp3", null)]
    [InlineData("attachment; filename*=UTF-8''a%7Fb.mp3", null)]
    public async Task TheFileNameHasNoDirectoryAsync(string disposition, string? expected)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => CreateDownload(disposition));
        using HttpTestHost host = new(stubServer);

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Equal(expected, download.FileName);
    }

    [Theory]
    [InlineData("playlist_hits_(2024).m3u", "playlist_hits_(2024).m3u")]
    [InlineData("playlist_m\u00C3\u00BCll_[x].json", "playlist_müll_[x].json")]
    [InlineData("playlist_m\u00FCll_[x].json", null)]
    public async Task ThePlainFileNameOfAPlaylistExportIsReadAsync(string sent, string? expected)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => CreateDownload($"attachment; filename={sent}"));
        using HttpTestHost host = new(stubServer);

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Equal(expected, download.FileName);
    }

    private static HttpResponseMessage CreateDownload(string disposition)
    {
        HttpResponseMessage response = new(HttpStatusCode.OK) { Content = new ByteArrayContent(Content) };
        response.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(RecordedKit.AudioType);
        response.Content.Headers.TryAddWithoutValidation("Content-Disposition", disposition);
        return response;
    }
}
