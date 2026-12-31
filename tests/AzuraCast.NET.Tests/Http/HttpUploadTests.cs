using System;
using System.IO;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// Uploads: a multipart file part that is streamed, never encoded, and leaves the caller's stream open, on a client without the short timeouts.
/// </summary>
public sealed class HttpUploadTests
{
    [Theory]
    [InlineData("""a"b.mp3""", """a\"b.mp3""")]
    [InlineData("""a\ü.mp3""", """a\\ü.mp3""")]
    [InlineData("a\r\nb.mp3", "a%0D%0Ab.mp3")]
    public async Task TheFileNameGoesOutInPlainUtf8WithItsQuotationMarksAndLineBreaksEscapedAsync(string fileName, string sent)
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer);
        await using MemoryStream file = new([1, 2, 3]);

        await UploadAsync(host, file, fileName);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        string body = Encoding.UTF8.GetString(request.Body);
        Assert.Contains($"Content-Disposition: form-data; name=file; filename=\"{sent}\"\r\n", body, StringComparison.Ordinal);
        Assert.DoesNotContain("filename*", body, StringComparison.Ordinal);
    }

    [Fact]
    public void AStreamThatCannotBeReadIsRejected()
    {
        MemoryStream closed = new();
        closed.Dispose();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => CreateContent(closed, contentType: null));

        Assert.Equal("stream", exception.ParamName);
        Assert.Throws<ArgumentNullException>(static () => CreateContent(NullArgument.Of<Stream>(), contentType: null));
    }

    [Theory]
    [InlineData("not a media type")]
    [InlineData("")]
    public void AMediaTypeThatIsNotValidIsRejected(string contentType)
    {
        using MemoryStream file = new([1]);

        ArgumentException exception = Assert.Throws<ArgumentException>(() => CreateContent(file, contentType));

        Assert.Equal("contentType", exception.ParamName);
    }

    [Fact]
    public void WithoutAMediaTypeTheFileIsOctetStreamAndItsLengthIsTheRestOfTheStream()
    {
        using MemoryStream file = new([1, 2, 3, 4]);
        file.Position = 1;
        using AzuraCastUploadContent content = new(file, contentType: null);

        Assert.Equal(MediaTypeNames.Application.Octet, content.Headers.ContentType?.MediaType);
        Assert.Equal(3, content.Headers.ContentLength);
    }

    [Fact]
    public void TheContentCanBeCopiedSynchronously()
    {
        byte[] bytes = [5, 6, 7];
        using MemoryStream file = new(bytes);
        using AzuraCastUploadContent content = new(file, RecordedKit.AudioType);
        using MemoryStream target = new();

        content.CopyTo(target, context: null, TestContext.Current.CancellationToken);

        Assert.Equal(bytes, target.ToArray());
        Assert.True(file.CanRead);
    }

    private static void CreateContent(Stream file, string? contentType)
    {
        using AzuraCastUploadContent content = new(file, contentType);
    }

    private static async Task UploadAsync(HttpTestHost host, Stream file, string fileName = "Rock & Roll.mp3")
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithFile("file", file, fileName, RecordedKit.AudioType);

        AzuraCastStatus status = await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.True(status.Success);
    }
}
