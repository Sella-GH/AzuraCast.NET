using System;
using System.IO;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;

using Polly.Timeout;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The pipeline of uploads and downloads: a capped retry wait, a finite total time and no replay of an upload.
/// </summary>
public sealed class HttpTransferTests
{
    [Fact]
    public async Task ALargeRetryAfterOfADownloadIsCappedAsync()
    {
        FakeHttpTimerClock stubClock = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.CreateRetryLater(TimeSpan.FromHours(1)));
        using HttpTestHost host = new(mockServer, bodyTimeout: TimeSpan.FromDays(1), timeProvider: stubClock);

        Task<Exception?> failure = Record.ExceptionAsync(host.DownloadAsync).AsTask();
        TimeSpan longestWait = TimeSpan.FromSeconds(30);
        await PassWaitsAsync(stubClock, longestWait, 3);

        Assert.IsType<AzuraCastServerException>(await failure);
        Assert.Equal(4, mockServer.Seen.Count);
    }

    [Fact]
    public async Task ADownloadThatNeverGetsItsHeadersEndsAsATransportExceptionAfterTheTotalTimeoutAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.NeverAnswering();
        using HttpTestHost host = new(stubServer, transferTimeout: TimeSpan.FromMilliseconds(300));

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.DownloadAsync);

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
    }

    [Fact]
    public async Task AnUploadThatTheServerRejectsWithAServerErrorIsNotSentAgainAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.CreateUnavailable());
        using HttpTestHost host = new(mockServer);
        await using MemoryStream source = new([1, 2, 3]);
        await using FakeHttpForwardOnlyStream stubFile = new(source);
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithFile("file", stubFile, "a.mp3");

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken));

        Assert.Single(mockServer.Seen);
    }

    private static async Task PassWaitsAsync(FakeHttpTimerClock clock, TimeSpan wait, int count)
    {
        for (int passed = 0; passed < count; passed++)
        {
            await clock.WaitForTimerAsync(wait);
            clock.Advance(wait);
        }
    }
}
