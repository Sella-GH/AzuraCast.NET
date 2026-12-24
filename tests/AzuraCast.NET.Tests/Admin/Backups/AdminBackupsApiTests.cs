using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.Backups;
using AzuraCast.Api.Http;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.Backups;

/// <summary>
/// The backups area of the administration sends the right request for each operation and reads the recorded answer.
/// </summary>
public sealed class AdminBackupsApiTests
{
    private const string PathEncoded = "MjR8c2VlZC1iYWNrdXAuemlw";

    public static TheoryData<string, Func<IAzuraCastClient, string, Task>> PathCalls
        => new()
        {
            { "logFile", static async (client, value) => await client.Admin.Backups.GetLogAsync(value, cancellationToken: TestContext.Current.CancellationToken) },
            { "pathEncoded", static async (client, value) => await client.Admin.Backups.DownloadAsync(value, TestContext.Current.CancellationToken) },
            { "pathEncoded", static async (client, value) => await client.Admin.Backups.DeleteAsync(value, TestContext.Current.CancellationToken) }
        };

    [Fact]
    public async Task TheBackupsAreListedWithTheirEncodedPathsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-backups");

        IReadOnlyList<AzuraCastAdminBackup> backups = await recorded.Client.Admin.Backups.ListAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/backups");
        AzuraCastAdminBackup backup = Assert.Single(backups);
        Assert.Equal("seed-backup.zip", backup.Basename);
        Assert.Equal(PathEncoded, backup.PathEncoded);
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1797621049), backup.Timestamp);
        Assert.Equal(20530, backup.Size);
        Assert.Equal(24, backup.StorageLocationId);
    }

    [Fact]
    public async Task ABackupRunSendsItsSettingsAndGivesTheLogUrlAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-backups-run");
        AzuraCastAdminBackupRunCreateRequest body = new() { StorageLocation = 24, Path = "rw88-backup.zip", ExcludeMedia = true };

        AzuraCastTaskWithLog task = await recorded.Client.Admin.Backups.RunAsync(body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/backups/run", """{"storage_location":24,"path":"rw88-backup.zip","exclude_media":true}""");
        Assert.Equal("/api/admin/backups/log/backup_d0fb450f.log", task.LogUrl);
    }

    [Fact]
    public async Task TheLogOfABackupRunIsReadAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-backups-log");

        AzuraCastLogContents log = await recorded.Client.Admin.Backups.GetLogAsync("backup_d0fb450f.log", cancellationToken: TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/backups/log/backup_d0fb450f.log");
        Assert.Contains("[OK] Backup complete", log.Contents, StringComparison.Ordinal);
        Assert.False(log.Eof);
        Assert.Equal(580, log.Position);
    }

    [Fact]
    public async Task ABackupIsDownloadedAsAFileAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", "/api/admin/backups/download/" + PathEncoded, MediaTypeNames.Application.Zip, "PK-seed", "attachment; filename=\"seed-backup.zip\"");

        await using AzuraCastDownload download = await recorded.Client.Admin.Backups.DownloadAsync(PathEncoded, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/backups/download/" + PathEncoded);
        Assert.Equal(MediaTypeNames.Application.Zip, download.ContentType);
        Assert.Equal("seed-backup.zip", download.FileName);
        Assert.Equal("PK-seed", await StreamText.ReadAsync(download.Stream));
    }

    [Fact]
    public async Task ABackupIsDeletedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-backups-delete");

        await recorded.Client.Admin.Backups.DeleteAsync("MjR8cnc4OC1iYWNrdXAuemlw", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/backups/delete/MjR8cnc4OC1iYWNrdXAuemlw");
    }

    [Theory]
    [MemberData(nameof(PathCalls))]
    public async Task APathValueThatCannotBeASegmentIsRejectedBeforeAnyRequestAsync(string paramName, Func<IAzuraCastClient, string, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsPathValueAsync(recorded, paramName, async value => await call(recorded.Client, value));
    }

    [Fact]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await recorded.Client.Admin.Backups.RunAsync(NullArgument.Of<AzuraCastAdminBackupRunCreateRequest>(), TestContext.Current.CancellationToken));
    }
}
