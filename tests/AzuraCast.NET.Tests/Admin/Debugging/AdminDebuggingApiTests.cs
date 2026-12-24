using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.Debugging;
using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.Debugging;

/// <summary>
/// The debugging tools, called through the public client against recorded answers.
/// </summary>
public sealed class AdminDebuggingApiTests
{
    private const string Station = "1";
    private const string ThrowawayStation = "9";
    private static readonly AzuraCastAdminDebugTelnetUpdateRequest Telnet = new() { Command = "uptime" };

    public static TheoryData<string, Func<IAzuraCastClient, string, Task>> PathCalls
        => new()
        {
            { "queue", static async (client, value) => await client.Admin.Debugging.ClearQueueAsync(value, TestContext.Current.CancellationToken) },
            { "task", static async (client, value) => await client.Admin.Debugging.RunSyncTaskAsync(value, TestContext.Current.CancellationToken) }
        };

    public static TheoryData<string, Func<IAzuraCastClient, Task>> NullCalls
        => new()
        {
            { "station", static async client => await client.Admin.Debugging.RunStationNowPlayingAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken) },
            { "station", static async client => await client.Admin.Debugging.RunStationNextSongAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken) },
            { "station", static async client => await client.Admin.Debugging.ClearStationQueueAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken) },
            { "station", static async client => await client.Admin.Debugging.ClearStationComputedAutoCueAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken) },
            { "station", static async client => await client.Admin.Debugging.RunStationMediaSyncAllowingEmptyStorageAsync(NullArgument.Of<AzuraCastStationRef>(), TestContext.Current.CancellationToken) },
            { "station", static async client => await client.Admin.Debugging.SendStationTelnetCommandAsync(NullArgument.Of<AzuraCastStationRef>(), Telnet, TestContext.Current.CancellationToken) },
            { "request", static async client => await client.Admin.Debugging.SendStationTelnetCommandAsync(Station, NullArgument.Of<AzuraCastAdminDebugTelnetUpdateRequest>(), TestContext.Current.CancellationToken) }
        };

    [Fact]
    public async Task ListQueuesReadsTheQueuesWithTheirMessageCountAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-queues");

        IReadOnlyList<AzuraCastAdminDebugQueue> queues = await recorded.Client.Admin.Debugging.ListQueuesAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/debug/queues");
        Assert.Equal(5, queues.Count);
        Assert.Equal(AzuraCastAdminDebugQueueName.HighPriority, queues[0].Name);
        Assert.Equal("/api/admin/debug/clear-queue/high_priority", queues[0].Url);
        Assert.All(queues, static queue => Assert.Equal(0, queue.Count));
    }

    [Fact]
    public async Task ClearCachePutsToTheClearCachePathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-clear-cache");

        await recorded.Client.Admin.Debugging.ClearCacheAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/clear-cache");
    }

    [Fact]
    public async Task ClearQueuePutsToTheClearPathOfTheQueueAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-clear-queue-low-priority");

        await recorded.Client.Admin.Debugging.ClearQueueAsync("low_priority", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/clear-queue/low_priority");
    }

    [Fact]
    public async Task ListSyncTasksReadsTheTasksWithTheirScheduleAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-sync-tasks");

        IReadOnlyList<AzuraCastAdminDebugSyncTask> tasks = await recorded.Client.Admin.Debugging.ListSyncTasksAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/debug/sync-tasks");
        Assert.Equal("CheckFolderPlaylistsTask", tasks[0].Task);
        Assert.Equal("*/5 * * * *", tasks[0].Pattern);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1798029645), tasks[0].Time);
        Assert.NotNull(tasks[0].NextRun);
        Assert.Equal(DateTimeOffset.UnixEpoch, Assert.Single(tasks, static task => string.Equals(task.Task, "CheckUpdatesTask", StringComparison.Ordinal)).Time);
    }

    [Fact]
    public async Task RunSyncTaskPutsToThePathOfTheTaskAndReadsTheLogAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-sync-cleanup-history");

        AzuraCastAdminDebugLogResult result = await recorded.Client.Admin.Debugging.RunSyncTaskAsync("CleanupHistoryTask", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/sync/CleanupHistoryTask");
        Assert.Equal("Starting sync task.", result.Logs[0].Message);
        Assert.Equal(AzuraCastAdminDebugLogEntryLevel.Info, result.Logs[0].Level);
        Assert.Equal("Sync task completed.", result.Logs[^1].Message);
    }

    [Fact]
    public async Task ListStationsReadsTheStationsWithTheirDebuggingLinksAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-stations");

        IReadOnlyList<AzuraCastAdminDebugStation> stations = await recorded.Client.Admin.Debugging.ListStationsAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/debug/stations");
        Assert.Equal(1, stations[0].Id);
        Assert.Equal("/api/admin/debug/station/1/clearqueue", stations[0].ClearQueueUrl);
    }

    [Fact]
    public async Task RunStationNowPlayingPutsToThePathOfTheStationAndReadsTheLogAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-station-1-nowplaying");

        AzuraCastAdminDebugLogResult result = await recorded.Client.Admin.Debugging.RunStationNowPlayingAsync(Station, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/station/1/nowplaying");
        Assert.NotEmpty(result.Logs);
        Assert.Equal(AzuraCastAdminDebugLogEntryLevel.Debug, result.Logs[0].Level);
    }

    [Fact]
    public async Task RunStationNextSongPutsToThePathOfTheStationAndReadsTheLogAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-station-1-nextsong");

        AzuraCastAdminDebugLogResult result = await recorded.Client.Admin.Debugging.RunStationNextSongAsync(1, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/station/1/nextsong");
        Assert.Equal(AzuraCastAdminDebugLogEntryLevel.Info, Assert.Single(result.Logs).Level);
    }

    [Fact]
    public async Task RunStationNextSongThrowsTheServerErrorWhenTheQueueIsEmptyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-station-9-nextsong-empty");

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(async () => await recorded.Client.Admin.Debugging.RunStationNextSongAsync(ThrowawayStation, TestContext.Current.CancellationToken));

        Assert.Equal("RuntimeException", exception.ErrorType);
    }

    [Fact]
    public async Task ClearStationQueuePutsToThePathOfTheStationAndReadsTheLogAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-station-1-clearqueue");

        AzuraCastAdminDebugLogResult result = await recorded.Client.Admin.Debugging.ClearStationQueueAsync(Station, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/station/1/clearqueue");
        Assert.Equal("Current queue cleared.", result.Logs[0].Message);
    }

    [Fact]
    public async Task ClearStationComputedAutoCuePutsToThePathOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-station-1-clear-computed-autocue");

        await recorded.Client.Admin.Debugging.ClearStationComputedAutoCueAsync(Station, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/station/1/clear-computed-autocue");
    }

    [Fact]
    public async Task RunStationMediaSyncAllowingEmptyStoragePutsToThePathOfTheStationAndReadsTheLogAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-station-1-sync-media-allow-empty-storage");

        AzuraCastAdminDebugLogResult result = await recorded.Client.Admin.Debugging.RunStationMediaSyncAllowingEmptyStorageAsync(Station, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/station/1/sync-media-allow-empty-storage");
        Assert.NotEmpty(result.Logs);
    }

    [Fact]
    public async Task SendStationTelnetCommandPutsTheCommandAndReadsTheLogAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-station-1-telnet");

        AzuraCastAdminDebugLogResult result = await recorded.Client.Admin.Debugging.SendStationTelnetCommandAsync(Station, Telnet, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/debug/station/1/telnet", """{"command":"uptime"}""");
        Assert.Contains(result.Logs, static entry => string.Equals(entry.Message, "Telnet Command Response", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AnUnknownQueueIsAServerExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-clear-queue-unknown");

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(async () => await recorded.Client.Admin.Debugging.ClearQueueAsync("unknown", TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/debug/clear-queue/unknown", exception.RequestPath);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-debug-clear-cache-denied");

        AzuraCastPermissionDeniedException exception = await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await recorded.Client.Admin.Debugging.ClearCacheAsync(TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/debug/clear-cache", exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(PathCalls))]
    public async Task APathValueThatCannotBeASegmentIsRejectedBeforeAnyRequestAsync(string paramName, Func<IAzuraCastClient, string, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsPathValueAsync(recorded, paramName, async value => await call(recorded.Client, value));
    }

    [Theory]
    [MemberData(nameof(NullCalls))]
    public async Task ANullStationOrRequestIsRejectedBeforeAnyRequestAsync(string paramName, Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, paramName, async () => await call(recorded.Client));
    }
}
