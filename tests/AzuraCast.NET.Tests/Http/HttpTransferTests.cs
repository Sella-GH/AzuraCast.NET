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
        HttpTimerClock clock = new();
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.CreateRetryLater(TimeSpan.FromHours(1)));
        using HttpTestHost host = new(server, bodyTimeout: TimeSpan.FromDays(1), timeProvider: clock);

        Task<Exception?> failure = Record.ExceptionAsync(host.DownloadAsync).AsTask();
        TimeSpan longestWait = TimeSpan.FromSeconds(30);
        for (int retry = 0; retry is < 3; retry++)
        {
            await clock.WaitForTimerAsync(longestWait);
            clock.Advance(longestWait);
        }

        Assert.IsType<AzuraCastServerException>(await failure);
        Assert.Equal(4, server.Seen.Count);
    }

    [Fact]
    public async Task ADownloadThatNeverGetsItsHeadersEndsAsATransportExceptionAfterTheTotalTimeoutAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.NeverAnswering();
        using HttpTestHost host = new(server, transferTimeout: TimeSpan.FromMilliseconds(300));

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(host.DownloadAsync);

        Assert.IsType<TimeoutRejectedException>(exception.InnerException);
        Assert.Contains("timed out", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnUploadThatTheServerRejectsWithAServerErrorIsNotSentAgainAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.CreateUnavailable());
        using HttpTestHost host = new(server);
        await using MemoryStream source = new([1, 2, 3]);
        await using HttpForwardOnlyStream file = new(source);
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> request = new(StationsMediaOperations.PostUploadFile);
        request.With("station_id", 1).WithFile("file", file, "a.mp3");

        await Assert.ThrowsAsync<AzuraCastServerException>(async () => await host.Sender.SendStatusAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken));

        Assert.Single(server.Seen);
    }
}
