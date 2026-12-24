using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Stations.Queue;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Queue;

/// <summary>
/// The queue area of a station scope sends the documented requests and reads the detailed queue items.
/// </summary>
public sealed class StationQueueApiTests
{
    [Fact]
    public async Task ListReadsTheDetailedQueueItemsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-queue");

        IReadOnlyList<AzuraCastStationQueueItem> queue = await recorded.Client.Station(1).Queue.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/queue");
        Assert.Equal(4, queue.Count);
        Assert.True(queue[0].SentToAutodj);
        Assert.False(queue[3].SentToAutodj);
        Assert.False(queue[3].IsPlayed);
        Assert.EndsWith("/queue/669", queue[3].Links["self"], StringComparison.Ordinal);
        Assert.All(queue, static item =>
        {
            Assert.False(string.IsNullOrEmpty(item.Song.Id));
            Assert.False(string.IsNullOrEmpty(item.Song.Text));
            Assert.False(string.IsNullOrEmpty(item.Playlist));
            Assert.True(item.Duration is > 0);
            Assert.False(item.IsRequest);
            Assert.NotNull(item.PlayedAt);
            Assert.True(item.PlayedAt >= item.CuedAt);
        });
    }

    [Fact]
    public async Task DeleteRemovesOneQueueItemAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-queue-delete");

        await recorded.Client.Station(1).Queue.DeleteAsync(513, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/queue/513");
    }

    [Fact]
    public async Task DeleteOfAnUnknownItemThrowsNotFoundAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-queue-item-not-found");

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await recorded.Client.Station(1).Queue.DeleteAsync(999999, TestContext.Current.CancellationToken));

        Assert.Equal("/api/station/1/queue/999999", exception.RequestPath);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-queue-denied", static async client => await client.Station(1).Queue.ListAsync(cancellationToken: TestContext.Current.CancellationToken));
}
