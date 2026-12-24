using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin;
using AzuraCast.Api.Errors;
using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Admin;

/// <summary>
/// The operations of the general administration, called through the public client against recorded answers.
/// </summary>
public sealed class AdminApiTests
{
    private static readonly string?[] BlankFileNames = [null, string.Empty, " "];

    public static TheoryData<string, Func<IAzuraCastClient, string, Task>> PathCalls
        => new()
        {
            { "apiKeyId", static async (client, value) => await client.Admin.DeleteApiKeyAsync(value, TestContext.Current.CancellationToken) },
            { "logKey", static async (client, value) => await client.Admin.GetLogAsync(value, cancellationToken: TestContext.Current.CancellationToken) },
            { "service", static async (client, value) => await client.Admin.RestartServiceAsync(value, TestContext.Current.CancellationToken) },
            { "logFile", static async (client, value) => await client.Admin.GetAcmeLogAsync(value, cancellationToken: TestContext.Current.CancellationToken) },
            { "assetType", static async (client, value) => await client.Admin.GetCustomAssetAsync(value, TestContext.Current.CancellationToken) },
            { "assetType", static async (client, value) => await client.Admin.UploadCustomAssetAsync(value, Stream.Null, "image.png", cancellationToken: TestContext.Current.CancellationToken) },
            { "assetType", static async (client, value) => await client.Admin.DeleteCustomAssetAsync(value, TestContext.Current.CancellationToken) }
        };

    public static TheoryData<string, Func<IAzuraCastClient, Task>> BodyCalls
        => new()
        {
            { "request", static async client => await client.Admin.CreateApiKeyAsync(NullArgument.Of<AzuraCastAdminApiKeyCreateRequest>(), TestContext.Current.CancellationToken) },
            { "request", static async client => await client.Admin.SendTestEmailAsync(NullArgument.Of<AzuraCastAdminTestMessageCreateRequest>(), TestContext.Current.CancellationToken) },
            { "request", static async client => await client.Admin.UpdateGeoLiteAsync(NullArgument.Of<AzuraCastGeoLiteUpdateRequest>(), TestContext.Current.CancellationToken) },
            { "content", static async client => await client.Admin.UploadShoutcastAsync(NullArgument.Of<Stream>(), "sc_serv.tar.gz", cancellationToken: TestContext.Current.CancellationToken) },
            { "content", static async client => await client.Admin.UploadRsasAsync(NullArgument.Of<Stream>(), "rsas.tar.gz", cancellationToken: TestContext.Current.CancellationToken) },
            { "content", static async client => await client.Admin.UploadRsasLicenseAsync(NullArgument.Of<Stream>(), "license.key", cancellationToken: TestContext.Current.CancellationToken) },
            { "content", static async client => await client.Admin.UploadStereoToolAsync(NullArgument.Of<Stream>(), "libStereoTool.so", cancellationToken: TestContext.Current.CancellationToken) },
            { "content", static async client => await client.Admin.UploadCustomAssetAsync("background", NullArgument.Of<Stream>(), "background.png", cancellationToken: TestContext.Current.CancellationToken) }
        };

    public static TheoryData<Func<IAzuraCastClient, string?, Task>> FileNameCalls
        => new()
        {
            static async (client, fileName) => await client.Admin.UploadShoutcastAsync(Stream.Null, fileName!, cancellationToken: TestContext.Current.CancellationToken),
            static async (client, fileName) => await client.Admin.UploadRsasAsync(Stream.Null, fileName!, cancellationToken: TestContext.Current.CancellationToken),
            static async (client, fileName) => await client.Admin.UploadRsasLicenseAsync(Stream.Null, fileName!, cancellationToken: TestContext.Current.CancellationToken),
            static async (client, fileName) => await client.Admin.UploadStereoToolAsync(Stream.Null, fileName!, cancellationToken: TestContext.Current.CancellationToken),
            static async (client, fileName) => await client.Admin.UploadCustomAssetAsync("background", Stream.Null, fileName!, cancellationToken: TestContext.Current.CancellationToken)
        };

    [Fact]
    public async Task ListApiKeysReadsTheKeysOfAllUsersAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-api-keys");

        IReadOnlyList<AzuraCastApiKey> keys = await recorded.Client.Admin.ListApiKeysAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/api-keys");
        AzuraCastApiKey key = Assert.Single(keys, static key => string.Equals(key.Comment, "Probe admin key", StringComparison.Ordinal));
        Assert.Equal("a29bedd20471cbc6", key.Id);
    }

    [Fact]
    public async Task CreateApiKeySendsTheUserAndTheCommentAndReadsTheNewKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-api-key-create");
        AzuraCastAdminApiKeyCreateRequest request = new() { User = "2", Comment = "rw88-key" };

        AzuraCastAccountNewApiKey created = await recorded.Client.Admin.CreateApiKeyAsync(request, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/api-keys", """{"user":"2","comment":"rw88-key"}""");
        Assert.Equal("8f99ccc1ec730fca", created.Id);
        Assert.Equal("rw88-key", created.Comment);
    }

    [Fact]
    public async Task DeleteApiKeyDeletesTheKeyWithTheGivenIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-api-key-delete");

        await recorded.Client.Admin.DeleteApiKeyAsync("8f99ccc1ec730fca", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/api-key/8f99ccc1ec730fca");
    }

    [Fact]
    public async Task ListLogsReadsTheGlobalLogsAndTheLogsOfEachStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-logs");

        AzuraCastAdminLogList logs = await recorded.Client.Admin.ListLogsAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/logs");
        Assert.Equal("azuracast_log", logs.GlobalLogs[0].Key);
        Assert.True(logs.GlobalLogs[0].Tail);
        Assert.Equal(1, logs.StationLogs[0].Id);
        Assert.Contains(logs.StationLogs[0].Logs, static log => string.Equals(log.Key, "liquidsoap_log", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetLogReadsTheContentsOfTheLogWithTheGivenKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-log-azuracast-sync-log");

        AzuraCastLogContents log = await recorded.Client.Admin.GetLogAsync("azuracast_sync_log", cancellationToken: TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/log/azuracast_sync_log");
        Assert.NotEmpty(log.Contents);
        Assert.False(log.Eof);
        Assert.True(log.Position > 0);
    }

    [Fact]
    public async Task ListAuditLogReadsTheRecordedActionsWithTheirChangesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-auditlog");

        IReadOnlyList<AzuraCastAuditLog> entries = await recorded.Client.Admin.ListAuditLogAsync(cancellationToken: TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/auditlog");
        Assert.NotEmpty(entries);
        Assert.All(entries, static entry => Assert.NotEmpty(entry.Class));
        Assert.Contains(entries, static entry => entry.Operation is AzuraCastAuditLogOperation.Insert && string.Equals(entry.Class, "ApiKey", StringComparison.Ordinal));
        Assert.Contains(entries, static entry => entry.Changes.Any(static change => string.Equals(change.Field, "comment", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task ListServicesReadsTheStatusOfTheServicesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-services");

        IReadOnlyList<AzuraCastAdminServiceData> services = await recorded.Client.Admin.ListServicesAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/services");
        Assert.Equal("cron", services[0].Name);
        Assert.True(services[0].Running);
    }

    [Fact]
    public async Task RestartServicePostsToTheRestartPathOfTheServiceAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-service-restart-cron");

        await recorded.Client.Admin.RestartServiceAsync("cron", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/services/restart/cron");
    }

    [Fact]
    public async Task GetServerStatsReadsTheLoadOfTheServerAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-server-stats");

        AzuraCastAdminServerStats stats = await recorded.Client.Admin.GetServerStatsAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/server/stats");
        Assert.Equal("total", stats.Cpu.Total.Name);
        Assert.NotEmpty(stats.Cpu.Cores);
        Assert.NotEmpty(stats.Network);
    }

    [Fact]
    public async Task GetUpdateStatusReadsTheCurrentAndTheLatestReleaseAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-updates");

        AzuraCastAdminUpdateDetails details = await recorded.Client.Admin.GetUpdateStatusAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/updates");
        Assert.Equal("0.24.3", details.CurrentRelease);
        Assert.Equal("0.24.3", details.LatestRelease);
        Assert.False(details.NeedsRollingUpdate);
    }

    [Fact]
    public async Task StartWebUpdatePutsToTheUpdatePathAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedKit.Status("PUT", "/api/admin/updates")]);

        await recorded.Client.Admin.StartWebUpdateAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/updates");
    }

    [Fact]
    public async Task ListRelaysReadsTheAzuraRelayInstancesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-relays");

        IReadOnlyList<AzuraCastRelay> relays = await recorded.Client.Admin.ListRelaysAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/relays/list");
        AzuraCastRelay relay = Assert.Single(relays);
        Assert.Equal("probe-relay", relay.Name);
        Assert.Equal("http://azuracast.example", relay.BaseUrl);
        Assert.False(relay.IsVisibleOnPublicPages);
        Assert.NotEqual(default, relay.CreatedAt);
        Assert.Equal(TimeSpan.Zero, relay.CreatedAt.Offset);
        Assert.True(relay.UpdatedAt >= relay.CreatedAt);
    }

    [Fact]
    public async Task ListRelayStationsReadsTheStationsWithTheirMountPointsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-internal-relays");

        IReadOnlyList<AzuraCastAdminRelay> stations = await recorded.Client.Admin.ListRelayStationsAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/internal/relays");
        AzuraCastAdminRelay station = Assert.Single(stations, static candidate => string.Equals(candidate.Shortcode, "station_1", StringComparison.Ordinal));
        Assert.Equal(2, station.Mounts.Count);
        Assert.Equal(8000, station.Port);
    }

    [Fact]
    public async Task SendTestEmailPostsTheAddressAndReturnsWhenTheMessageWasSentAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedKit.Status("POST", "/api/admin/send-test-message")]);
        AzuraCastAdminTestMessageCreateRequest request = new() { Email = "rw60@example.com" };

        await recorded.Client.Admin.SendTestEmailAsync(request, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/send-test-message", """{"email":"rw60@example.com"}""");
    }

    [Fact]
    public async Task SendTestEmailThrowsTheServerErrorWhenTheMailIsNotConfiguredAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-send-test-message");
        AzuraCastAdminTestMessageCreateRequest request = new() { Email = "rw60@example.com" };

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(async () => await recorded.Client.Admin.SendTestEmailAsync(request, TestContext.Current.CancellationToken));

        Assert.Equal("RfcComplianceException", exception.ErrorType);
    }

    [Fact]
    public async Task GenerateAcmeCertificatePutsToTheAcmePathAndReadsTheLogAddressAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-acme");

        AzuraCastTaskWithLog task = await recorded.Client.Admin.GenerateAcmeCertificateAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/acme");
        Assert.Equal("/api/admin/acme-log/acme_test_9899f70c.log", task.LogUrl);
    }

    [Fact]
    public async Task GetAcmeLogOfAMissingFileIsANotFoundExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-acme-log-not-found");

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await recorded.Client.Admin.GetAcmeLogAsync("missing.log", cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/acme-log/missing.log", exception.RequestPath);
    }

    [Fact]
    public async Task GetGeoLiteReadsTheVersionAndTheKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-geolite");

        AzuraCastAdminGeoLiteStatus status = await recorded.Client.Admin.GetGeoLiteAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/geolite");
        Assert.Null(status.Version);
        Assert.Null(status.Key);
    }

    [Fact]
    public async Task UpdateGeoLitePostsTheKeyAndReadsTheStatusAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-geolite-update");
        AzuraCastGeoLiteUpdateRequest request = new() { Key = null };

        AzuraCastAdminGeoLiteStatus status = await recorded.Client.Admin.UpdateGeoLiteAsync(request, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/geolite", """{"key":null}""");
        Assert.Null(status.Key);
    }

    [Fact]
    public async Task GetShoutcastReadsTheInstalledVersionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-shoutcast");

        AzuraCastAdminShoutcastStatus status = await recorded.Client.Admin.GetShoutcastAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/shoutcast");
        Assert.Null(status.Version);
    }

    [Fact]
    public async Task UploadShoutcastPostsTheArchiveAsAMultipartFileAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedKit.Status("POST", "/api/admin/shoutcast")]);
        await using MemoryStream archive = new(Encoding.ASCII.GetBytes("ARCHIVE-BYTES"));

        await recorded.Client.Admin.UploadShoutcastAsync(archive, "sc_serv.tar.gz", cancellationToken: TestContext.Current.CancellationToken);

        AssertUpload(recorded, "/api/admin/shoutcast", "sc_serv.tar.gz", "ARCHIVE-BYTES");
        Assert.True(archive.CanRead);
    }

    [Fact]
    public async Task DeleteShoutcastDeletesTheInstalledBinaryAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-shoutcast-delete");

        await recorded.Client.Admin.DeleteShoutcastAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/shoutcast");
    }

    [Fact]
    public async Task GetRsasReadsTheVersionAndTheLicenceStateAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-rsas");

        AzuraCastAdminRsasStatus status = await recorded.Client.Admin.GetRsasAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/rsas");
        Assert.Null(status.Version);
        Assert.False(status.HasLicense);
    }

    [Fact]
    public async Task UploadRsasPostsTheArchiveAsAMultipartFileAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedKit.Status("POST", "/api/admin/rsas")]);
        await using MemoryStream archive = new(Encoding.ASCII.GetBytes("ARCHIVE-BYTES"));

        await recorded.Client.Admin.UploadRsasAsync(archive, "rsas.tar.gz", cancellationToken: TestContext.Current.CancellationToken);

        AssertUpload(recorded, "/api/admin/rsas", "rsas.tar.gz", "ARCHIVE-BYTES");
        Assert.True(archive.CanRead);
    }

    [Fact]
    public async Task DeleteRsasDeletesTheInstallationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-rsas-delete");

        await recorded.Client.Admin.DeleteRsasAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/rsas");
    }

    [Fact]
    public async Task UploadRsasLicensePostsTheLicenceFileAsAMultipartFileAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedKit.Status("POST", "/api/admin/rsas/license")]);
        await using MemoryStream license = new(Encoding.ASCII.GetBytes("LICENCE-BYTES"));

        await recorded.Client.Admin.UploadRsasLicenseAsync(license, "license.key", cancellationToken: TestContext.Current.CancellationToken);

        AssertUpload(recorded, "/api/admin/rsas/license", "license.key", "LICENCE-BYTES");
        Assert.True(license.CanRead);
    }

    [Fact]
    public async Task DeleteRsasLicenseDeletesTheLicenceAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-rsas-license-delete");

        await recorded.Client.Admin.DeleteRsasLicenseAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/rsas/license");
    }

    [Fact]
    public async Task GetStereoToolReadsTheInstalledVersionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stereo-tool");

        AzuraCastAdminStereoToolStatus status = await recorded.Client.Admin.GetStereoToolAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/stereo_tool");
        Assert.Null(status.Version);
    }

    [Fact]
    public async Task UploadStereoToolPostsTheFileAsAMultipartFileAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedKit.Status("POST", "/api/admin/stereo_tool")]);
        await using MemoryStream library = new(Encoding.ASCII.GetBytes("LIBRARY-BYTES"));

        await recorded.Client.Admin.UploadStereoToolAsync(library, "libStereoTool.so", cancellationToken: TestContext.Current.CancellationToken);

        AssertUpload(recorded, "/api/admin/stereo_tool", "libStereoTool.so", "LIBRARY-BYTES");
        Assert.True(library.CanRead);
    }

    [Fact]
    public async Task DeleteStereoToolDeletesTheInstalledFilesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-stereo-tool-delete");

        await recorded.Client.Admin.DeleteStereoToolAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/stereo_tool");
    }

    [Fact]
    public async Task GetCustomAssetReadsWhetherTheAssetIsSetAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-asset-background");

        AzuraCastUploadedRecordStatus asset = await recorded.Client.Admin.GetCustomAssetAsync("background", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/custom_assets/background");
        Assert.False(asset.HasRecord);
        Assert.StartsWith("/static/", asset.Url, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UploadCustomAssetPostsTheImageToThePathOfTheTypeAsync()
    {
        using RecordedAzuraCastClient recorded = new([RecordedKit.Status("POST", "/api/admin/custom_assets/background")]);
        await using MemoryStream image = new(Encoding.ASCII.GetBytes("IMAGE-BYTES"));

        await recorded.Client.Admin.UploadCustomAssetAsync("background", image, "background.png", cancellationToken: TestContext.Current.CancellationToken);

        AssertUpload(recorded, "/api/admin/custom_assets/background", "background.png", "IMAGE-BYTES");
        Assert.True(image.CanRead);
    }

    [Fact]
    public async Task DeleteCustomAssetDeletesTheAssetOfTheTypeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-asset-background-delete");

        await recorded.Client.Admin.DeleteCustomAssetAsync("background", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/custom_assets/background");
    }

    [Fact]
    public async Task AnInvalidLogIsAServerExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-log-invalid");

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(async () => await recorded.Client.Admin.GetLogAsync("missing_log", cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/log/missing_log", exception.RequestPath);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-api-keys-denied");

        AzuraCastPermissionDeniedException exception = await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await recorded.Client.Admin.ListApiKeysAsync(TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/api-keys", exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(PathCalls))]
    public async Task APathValueThatCannotBeASegmentIsRejectedBeforeAnyRequestAsync(string paramName, Func<IAzuraCastClient, string, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsPathValueAsync(recorded, paramName, async value => await call(recorded.Client, value));
    }

    [Theory]
    [MemberData(nameof(BodyCalls))]
    public async Task ANullBodyOrStreamIsRejectedBeforeAnyRequestAsync(string paramName, Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, paramName, async () => await call(recorded.Client));
    }

    [Theory]
    [MemberData(nameof(FileNameCalls))]
    public async Task ABlankFileNameIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, string?, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        foreach (string? fileName in BlankFileNames)
        {
            await CallAssert.RejectsStringAsync(recorded, "fileName", fileName, async value => await call(recorded.Client, value));
        }
    }

    private static void AssertUpload(RecordedAzuraCastClient recorded, string path, string fileName, string content)
    {
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, path);
        CallAssert.AssertSentKey(sent);
        CallAssert.AssertMultipartFile(sent, fileName, content);
    }
}
