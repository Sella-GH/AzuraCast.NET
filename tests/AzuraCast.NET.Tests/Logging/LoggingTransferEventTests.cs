using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// The Debug events of downloads and uploads, 2400 to 2403: what they carry, when they are raised, that the transferred bytes do not change at any level, and that nothing is wrapped or built while Debug is off.
/// </summary>
public sealed class LoggingTransferEventTests
{
    [Fact]
    public async Task ADownloadLogsItsTypeAndAnnouncedLengthWhenItIsHandedOverAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await using AzuraCastDownload download = await host.DownloadAsync();

        FakeLogRecord opened = Assert.Single(LoggingTestKit.WithId(host.Logs, 2400));
        FakeLogRecord starting = Assert.Single(LoggingTestKit.WithId(host.Logs, 2000));
        Assert.Equal("DownloadOpened", opened.Id.Name);
        Assert.Equal(LogLevel.Debug, opened.Level);
        Assert.Equal("AzuraCast.Api.Http.AzuraCastHttpSender", opened.Category);
        Assert.Equal("GET", LoggingTestKit.State(opened, "Method"));
        Assert.Equal(LoggingTestKit.State(starting, "RequestPath"), LoggingTestKit.State(opened, "RequestPath"));
        Assert.Equal(RecordedKit.AudioType, LoggingTestKit.State(opened, "ContentType"));
        Assert.Equal("10 bytes", LoggingTestKit.State(opened, "ContentLength"));
        Assert.Equal($"GET {LoggingTestKit.State(starting, "RequestPath")} opened a download of audio/mpeg, 10 bytes announced", opened.Message);
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2401));
    }

    [Fact]
    public async Task ADownloadWithoutAnAnnouncedLengthOrTypeSaysSoAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => CreateStreamed());
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await using AzuraCastDownload download = await host.DownloadAsync();

        FakeLogRecord opened = Assert.Single(LoggingTestKit.WithId(host.Logs, 2400));
        Assert.Equal("no content type", LoggingTestKit.State(opened, "ContentType"));
        Assert.Equal("no length", LoggingTestKit.State(opened, "ContentLength"));
        Assert.Null(download.ContentLength);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ADownloadLogsTheBytesTheCallerReadAndTheTimeSinceItOpenedOnceWhenItIsDisposedAsync(bool disposeAsynchronously)
    {
        FakeTimeProvider stubClock = new(DateTimeOffset.UnixEpoch);
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, timeProvider: stubClock, minimumLevel: LogLevel.Debug);
        AzuraCastDownload download = await host.DownloadAsync();
        byte[] buffer = new byte[4];
        await download.Stream.ReadExactlyAsync(buffer, TestContext.Current.CancellationToken);
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2401));
        stubClock.Advance(TimeSpan.FromSeconds(5));

        await CloseAsync(download, disposeAsynchronously);
        stubClock.Advance(TimeSpan.FromSeconds(5));
        await CloseAsync(download, !disposeAsynchronously);

        FakeLogRecord closed = Assert.Single(LoggingTestKit.WithId(host.Logs, 2401));
        Assert.Equal("DownloadClosed", closed.Id.Name);
        Assert.Equal(LogLevel.Debug, closed.Level);
        Assert.Equal("4", LoggingTestKit.State(closed, "Bytes"));
        Assert.Equal(TimeSpan.FromSeconds(5), TimeSpan.Parse(LoggingTestKit.State(closed, "Duration"), CultureInfo.InvariantCulture));
        Assert.Equal($"The download of GET {LoggingTestKit.State(closed, "RequestPath")} closed after 4 bytes in 00:00:05", closed.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ADownloadIsReleasedWhenTheProviderThrowsOnItsRecordAsync(bool disposeAsynchronously)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, configureBuilders: static builders => AddThrowingProvider(builders), minimumLevel: LogLevel.Debug);
        AzuraCastDownload download = await host.DownloadAsync();

        Exception? failure = await Record.ExceptionAsync(async () => await CloseAsync(download, disposeAsynchronously));

        Assert.Null(failure);
        Assert.False(download.Stream.CanRead);
    }

    [Fact]
    public async Task ADownloadThatWasReadToTheEndCountsEveryByteAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await using (AzuraCastDownload download = await host.DownloadAsync())
        {
            Assert.Equal(LoggingTestKit.AudioText, await StreamText.ReadLeavingOpenAsync(download.Stream));
        }

        Assert.Equal("10", LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(host.Logs, 2401)), "Bytes"));
    }

    [Theory]
    [InlineData("array")]
    [InlineData("span")]
    [InlineData("byte")]
    public async Task ADownloadCountsTheBytesOfEverySynchronousReadAsync(string overload)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Debug);

        await using (AzuraCastDownload download = await host.DownloadAsync())
        {
            Assert.Equal(LoggingTestKit.AudioText, ReadAllSynchronously(download.Stream, overload));
        }

        Assert.Equal("10", LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(host.Logs, 2401)), "Bytes"));
    }

    [Theory]
    [InlineData(LogLevel.Trace, true)]
    [InlineData(LogLevel.Debug, true)]
    [InlineData(LogLevel.Information, false)]
    public async Task TheStreamOfADownloadGivesTheSameBytesAndTheSameCancellationAtEveryLevelAsync(LogLevel level, bool isCounted)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, minimumLevel: level);

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Equal(isCounted, download.Stream is AzuraCastCountingStream);
        Assert.True(download.Stream.CanRead);
        Assert.False(download.Stream.CanWrite);
        Assert.Equal(10, download.ContentLength);
        using CancellationTokenSource cancelled = new();
        await cancelled.CancelAsync();
        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await download.Stream.ReadExactlyAsync(new byte[1], cancelled.Token));
        Assert.Equal(LoggingTestKit.AudioText, await StreamText.ReadLeavingOpenAsync(download.Stream));
        _ = await Assert.ThrowsAsync<NotSupportedException>(async () => await download.Stream.WriteAsync(new byte[1], TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task AtInformationADownloadLogsNothingAndItsStreamIsNotWrappedAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText);
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Information);

        await using (AzuraCastDownload download = await host.DownloadAsync())
        {
            Assert.IsNotType<AzuraCastCountingStream>(download.Stream);
            Assert.Equal(LoggingTestKit.AudioText, await StreamText.ReadLeavingOpenAsync(download.Stream));
        }

        Assert.Empty(LoggingTestKit.OfLibrary(host.Logs));
    }

    [Fact]
    public async Task TheEventStreamIsNeitherLoggedNorWrappedAsADownloadAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Text.EventStream, "data: first\n\n");
        using HttpTestHost host = new(stubServer, minimumLevel: LogLevel.Trace);

        await using (AzuraCastDownload stream = await LoggingTestKit.OpenEventStreamAsync(host))
        {
            Assert.IsNotType<AzuraCastCountingStream>(stream.Stream);
            Assert.Equal("data: first\n\n", await StreamText.ReadLeavingOpenAsync(stream.Stream));
        }

        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2400));
        Assert.Empty(LoggingTestKit.WithId(host.Logs, 2401));
    }

    [Fact]
    public async Task AnUploadLogsItsTypeAndAnnouncedLengthAndTheBytesItSentAsync()
    {
        byte[] bytes = Encoding.ASCII.GetBytes(LoggingTestKit.UploadText);
        FakeTimeProvider stubClock = new(DateTimeOffset.UnixEpoch);
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer, timeProvider: stubClock, minimumLevel: LogLevel.Debug);
        await using MemoryStream file = new(bytes);

        await UploadAsync(host, file);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        FakeLogRecord started = Assert.Single(LoggingTestKit.WithId(host.Logs, 2402));
        FakeLogRecord sent = Assert.Single(LoggingTestKit.WithId(host.Logs, 2403));
        Assert.Equal("UploadStarted", started.Id.Name);
        Assert.Equal("UploadSent", sent.Id.Name);
        Assert.Equal(LogLevel.Debug, started.Level);
        Assert.Equal(LogLevel.Debug, sent.Level);
        Assert.Equal("POST", LoggingTestKit.State(started, "Method"));
        Assert.Equal(MediaTypeNames.Multipart.FormData, LoggingTestKit.State(started, "ContentType"));
        Assert.Equal($"{request.Header("Content-Length")} bytes", LoggingTestKit.State(started, "ContentLength"));
        Assert.Equal(LoggingTestKit.State(started, "RequestPath"), LoggingTestKit.State(sent, "RequestPath"));
        Assert.Equal($"POST {LoggingTestKit.State(started, "RequestPath")} sent {bytes.Length} bytes of its upload in {LoggingTestKit.State(sent, "Duration")}", sent.Message);
        Assert.Equal(TimeSpan.Zero, TimeSpan.Parse(LoggingTestKit.State(sent, "Duration"), CultureInfo.InvariantCulture));
        Assert.True(file.CanRead);
        Assert.Equal(bytes.Length, file.Position);
    }

    [Fact]
    public async Task AnUploadStandsWhenTheProviderThrowsOnItsRecordAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer, configureBuilders: static builders => AddThrowingProvider(builders), minimumLevel: LogLevel.Debug);
        await using MemoryStream file = new(Encoding.ASCII.GetBytes(LoggingTestKit.UploadText));

        await UploadAsync(host, file);

        Assert.Single(mockServer.Seen);
    }

    [Fact]
    public async Task AnUploadFromAStreamWithoutALengthIsReadExactlyOnceAndCountedAsync()
    {
        byte[] bytes = new byte[200 * 1024];
        RandomNumberGenerator.Fill(bytes);
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer, minimumLevel: LogLevel.Debug);
        await using MemoryStream source = new(bytes);
        await using FakeHttpForwardOnlyStream stubFile = new(source);

        await UploadAsync(host, stubFile);

        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        Assert.Equal("no length", LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(host.Logs, 2402)), "ContentLength"));
        Assert.Equal(bytes.Length.ToString(CultureInfo.InvariantCulture), LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(host.Logs, 2403)), "Bytes"));
        Assert.Equal(bytes.Length, source.Position);
        Assert.InRange(request.Body.Length, bytes.Length, bytes.Length + 1024);
    }

    [Fact]
    public async Task AtInformationAnUploadLogsNothingAndSendsTheSameBytesAsync()
    {
        byte[] bytes = Encoding.ASCII.GetBytes(LoggingTestKit.UploadText);
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using HttpTestHost host = new(mockServer, minimumLevel: LogLevel.Information);
        await using MemoryStream file = new(bytes);

        await UploadAsync(host, file);

        Assert.Contains(LoggingTestKit.UploadText, Encoding.ASCII.GetString(Assert.Single(mockServer.Seen).Body), StringComparison.Ordinal);
        Assert.Empty(LoggingTestKit.OfLibrary(host.Logs));
    }

    [Fact]
    public async Task NoTransferRecordAtDebugOrAboveCarriesAKeyAHostAQueryAHeaderOrABodyAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static request => (request.Method == HttpMethod.Post)
            ? FakeHttpHandler.Json(RecordedKit.StatusBody)
            : FakeHttpHandler.Respond(HttpStatusCode.OK, RecordedKit.AudioType, LoggingTestKit.AudioText));

        using HttpTestHost host = new(stubServer, logSensitiveData: true, minimumLevel: LogLevel.Trace);
        await using MemoryStream file = new(Encoding.ASCII.GetBytes(LoggingTestKit.UploadText));

        await UploadAsync(host, file);
        await using (AzuraCastDownload download = await host.DownloadAsync())
        {
            Assert.Equal(LoggingTestKit.AudioText, await StreamText.ReadLeavingOpenAsync(download.Stream));
        }

        int checkedRecords = LoggingTestKit.AssertRecords(host.Logs, static record => record.Id.Id is >= 2400 and <= 2403, AssertNoSensitiveData);

        Assert.Equal(4, checkedRecords);
    }

    private static async Task CloseAsync(AzuraCastDownload download, bool asynchronously)
    {
        if (asynchronously)
        {
            await download.DisposeAsync();
            return;
        }

#pragma warning disable CA1849, MA0042, S6966 // The synchronous Dispose is what this test calls (2026-12-16).
        download.Dispose();
#pragma warning restore CA1849, MA0042, S6966
    }

    private static void AddThrowingProvider(AzuraCastHttpClientBuilders builders)
        => builders.Client.Services.AddSingleton<ILoggerProvider>(static _ => new FakeLoggingThrowingProvider(2401, 2403));

#pragma warning disable MA0045 // The synchronous reads are what this test checks (2026-12-16).
    private static string ReadAllSynchronously(Stream stream, string overload)
    {
        using MemoryStream copy = new();
        byte[] buffer = new byte[3];
        while (true)
        {
            int read = overload switch
            {
                "array" => stream.Read(buffer, 0, buffer.Length),
                "span" => stream.Read(buffer.AsSpan()),
                _ => ReadOneByte(stream, buffer)
            };
            if (read is 0)
                break;

            copy.Write(buffer, 0, read);
        }

        return Encoding.ASCII.GetString(copy.ToArray());
    }

    private static int ReadOneByte(Stream stream, byte[] buffer)
    {
        int value = stream.ReadByte();
        if (value is < 0)
            return 0;

        buffer[0] = Convert.ToByte(value, CultureInfo.InvariantCulture);
        return 1;
    }
#pragma warning restore MA0045

    private static async Task UploadAsync(HttpTestHost host, Stream file)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithFile("file", file, "a.mp3", RecordedKit.AudioType);

        AzuraCastStatus status = await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.True(status.Success);
    }

#pragma warning disable CA2000 // The response owns its content, and the client that receives it disposes both (2026-12-16).
    private static HttpResponseMessage CreateStreamed()
        => new(HttpStatusCode.OK) { Content = new StreamContent(new FakeHttpForwardOnlyStream(new MemoryStream(Encoding.ASCII.GetBytes(LoggingTestKit.AudioText)))) };
#pragma warning restore CA2000

    private static void AssertNoSensitiveData(string? text)
    {
        if (text is null)
            return;

        Assert.DoesNotContain(HttpTestHost.Key, text, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.Host, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(LoggingTestKit.AudioText, text, StringComparison.Ordinal);
        Assert.DoesNotContain(LoggingTestKit.UploadText, text, StringComparison.Ordinal);
        Assert.DoesNotContain(RecordedAzuraCastClient.KeyHeader, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("filename", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("?", text, StringComparison.Ordinal);
    }
}
