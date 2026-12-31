using System;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;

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

    private static async Task PassWaitsAsync(FakeHttpTimerClock clock, TimeSpan wait, int count)
    {
        for (int passed = 0; passed < count; passed++)
        {
            await clock.WaitForTimerAsync(wait);
            clock.Advance(wait);
        }
    }
}
