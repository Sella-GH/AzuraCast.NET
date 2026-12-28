using System;
using System.IO;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Broadcasting;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Broadcasting;

/// <summary>
/// The broadcasting area of a station scope sends the documented requests and reads the recorded answers.
/// </summary>
public sealed class StationBroadcastingApiTests
{
    [Fact]
    public async Task GetServiceStatusReadsTheStateOfTheServicesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-status");

        AzuraCastStationServiceStatus status = await recorded.Client.Station(1).Broadcasting.GetServiceStatusAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/status");
        Assert.True(status.BackendRunning);
        Assert.True(status.FrontendRunning);
    }

    [Fact]
    public async Task RestartServicesPostsToTheRestartPathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-restart-services");

        await recorded.Client.Station(1).Broadcasting.RestartServicesAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/restart");
    }

    [Fact]
    public async Task StartBackendPostsTheStartActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-backend-start");

        await recorded.Client.Station(1).Broadcasting.StartBackendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/backend/start");
    }

    [Fact]
    public async Task StopBackendPostsTheStopActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-backend-stop");

        await recorded.Client.Station(1).Broadcasting.StopBackendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/backend/stop");
    }

    [Fact]
    public async Task RestartBackendPostsTheRestartActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-backend-restart");

        await recorded.Client.Station(1).Broadcasting.RestartBackendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/backend/restart");
    }

    [Fact]
    public async Task ReloadBackendPostsTheReloadActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-backend-reload");

        await recorded.Client.Station(1).Broadcasting.ReloadBackendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/backend/reload");
    }

    [Fact]
    public async Task SkipSongPostsTheSkipActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-backend-skip");

        await recorded.Client.Station(1).Broadcasting.SkipSongAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/backend/skip");
    }

    [Fact]
    public async Task DisconnectStreamerPostsTheDisconnectActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-backend-disconnect");

        await recorded.Client.Station(1).Broadcasting.DisconnectStreamerAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/backend/disconnect");
    }

    [Fact]
    public async Task StartFrontendPostsTheStartActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-frontend-start");

        await recorded.Client.Station(1).Broadcasting.StartFrontendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/frontend/start");
    }

    [Fact]
    public async Task StopFrontendPostsTheStopActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-frontend-stop");

        await recorded.Client.Station(1).Broadcasting.StopFrontendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/frontend/stop");
    }

    [Fact]
    public async Task RestartFrontendPostsTheRestartActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-frontend-restart");

        await recorded.Client.Station(1).Broadcasting.RestartFrontendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/frontend/restart");
    }

    [Fact]
    public async Task ReloadFrontendPostsTheReloadActionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-frontend-reload");

        await recorded.Client.Station(1).Broadcasting.ReloadFrontendAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/frontend/reload");
    }

    [Fact]
    public async Task GetLiquidsoapConfigReadsTheCustomConfigurationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-liquidsoap-config");

        AzuraCastStationLiquidsoapConfig config = await recorded.Client.Station(1).Broadcasting.GetLiquidsoapConfigAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/liquidsoap-config");
        Assert.Equal("# Custom top section of the test station", config.Contents.CustomConfigTop);
        Assert.Equal(11, config.Config.Count);
        Assert.True(config.Config[0].IsField);
    }

    [Fact]
    public async Task UpdateLiquidsoapConfigSendsTheBodyWithPutAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-liquidsoap-config-update");
        AzuraCastStationLiquidsoapConfigUpdateRequest body = new() { CustomConfigTop = string.Empty };

        await recorded.Client.Station(1).Broadcasting.UpdateLiquidsoapConfigAsync(body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/liquidsoap-config");
        Assert.Equal("""{"custom_config_top":""}""", sent.Body);
    }

    [Fact]
    public async Task ExportLiquidsoapConfigReturnsTheFileAsADownloadAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-liquidsoap-config-export");

        await using AzuraCastDownload download = await recorded.Client.Station(1).Broadcasting.ExportLiquidsoapConfigAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/liquidsoap-config/export");
        string text = await StreamText.ReadAsync(download.Stream);
        Assert.StartsWith("# Liquidsoap Configuration Export", text, StringComparison.Ordinal);
        Assert.Equal(MediaTypeNames.Application.Octet, download.ContentType);
    }

    [Fact]
    public async Task ImportLiquidsoapConfigSendsTheFileAsMultipartAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-liquidsoap-config-import");
        await using MemoryStream content = new(Encoding.UTF8.GetBytes("# Exported configuration"));

        await recorded.Client.Station(1).Broadcasting.ImportLiquidsoapConfigAsync(content, "config.liq", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/liquidsoap-config/import");
        CallAssert.AssertMultipartFile(sent, "config.liq", "# Exported configuration");
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task GetStereoToolConfigUsesThePathThatTheServerRoutesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-broadcasting-stereo-tool-config");

        AzuraCastUploadedRecordStatus configuration = await recorded.Client.Station(1).Broadcasting.GetStereoToolConfigAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/stereo_tool_config");
        Assert.False(configuration.HasRecord);
    }

    [Fact]
    public async Task UploadStereoToolConfigSendsTheFileAsMultipartAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-stereo-tool-config-upload");
        await using MemoryStream content = new(Encoding.UTF8.GetBytes("STEREO-TOOL-SETTINGS"));

        await recorded.Client.Station(1).Broadcasting.UploadStereoToolConfigAsync(content, "settings.sts", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/stereo_tool_config");
        CallAssert.AssertMultipartFile(sent, "settings.sts", "STEREO-TOOL-SETTINGS");
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task DeleteStereoToolConfigSendsDeleteAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-stereo-tool-config-delete");

        await recorded.Client.Station(1).Broadcasting.DeleteStereoToolConfigAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/stereo_tool_config");
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-restart-denied", static async client => await client.Station(1).Broadcasting.RestartServicesAsync(TestContext.Current.CancellationToken));

    [Fact]
    public async Task AKeyWithoutThePermissionCannotReadTheServiceStatusAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-status-denied", static async client => await client.Station(1).Broadcasting.GetServiceStatusAsync(TestContext.Current.CancellationToken));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task AFileNameThatIsNullEmptyOrWhiteSpaceIsRejectedWithoutSendingAsync(string? value)
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationBroadcastingApi broadcasting = recorded.Client.Station(1).Broadcasting;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await broadcasting.ImportLiquidsoapConfigAsync(content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await broadcasting.UploadStereoToolConfigAsync(content, fileName, cancellationToken: token));
    }

    [Fact]
    public async Task ABodyOrStreamThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationBroadcastingApi broadcasting = recorded.Client.Station(1).Broadcasting;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await broadcasting.UpdateLiquidsoapConfigAsync(NullArgument.Of<AzuraCastStationLiquidsoapConfigUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await broadcasting.ImportLiquidsoapConfigAsync(NullArgument.Of<Stream>(), "config.liq", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await broadcasting.UploadStereoToolConfigAsync(NullArgument.Of<Stream>(), "settings.sts", cancellationToken: token));
    }
}
