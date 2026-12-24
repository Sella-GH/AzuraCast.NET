using System;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// Every call that reads a log sends the position that the caller gives.
/// </summary>
public sealed class LogPositionTests
{
    public static TheoryData<string, Func<IAzuraCastClient, Task<AzuraCastLogContents>>> Logs
        => new()
        {
            { "/api/admin/log/azuracast_sync_log?position=580", static async client => await client.Admin.GetLogAsync("azuracast_sync_log", 580, TestContext.Current.CancellationToken) },
            { "/api/admin/acme-log/acme.log?position=580", static async client => await client.Admin.GetAcmeLogAsync("acme.log", 580, TestContext.Current.CancellationToken) },
            { "/api/admin/backups/log/backup.log?position=580", static async client => await client.Admin.Backups.GetLogAsync("backup.log", 580, TestContext.Current.CancellationToken) },
            { "/api/station/1/log/icecast_error_log?position=580", static async client => await client.Station(1).GetLogAsync("icecast_error_log", 580, TestContext.Current.CancellationToken) },
            { "/api/station/1/webhook/2/test-log/test.log?position=580", static async client => await client.Station(1).Webhooks.GetTestLogAsync(2, "test.log", 580, TestContext.Current.CancellationToken) }
        };

    [Theory]
    [MemberData(nameof(Logs))]
    public async Task ALogIsReadFromThePositionAsync(string path, Func<IAzuraCastClient, Task<AzuraCastLogContents>> call)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(call);

        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", path, MediaTypeNames.Application.Json, """{"contents":"[OK] Done","eof":false,"position":600}""");

        AzuraCastLogContents log = await call(recorded.Client);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, path));
        Assert.Equal("[OK] Done", log.Contents);
        Assert.Equal(600, log.Position);
    }
}
