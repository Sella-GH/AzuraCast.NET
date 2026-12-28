using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Stations;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations;

/// <summary>
/// The general operations of a station scope send the documented requests and read the recorded answers.
/// </summary>
public sealed class StationGeneralApiTests
{
    [Fact]
    public async Task GetProfileReadsTheProfileOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-profile");

        AzuraCastStationProfile profile = await recorded.Client.Station(1).GetProfileAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/profile");
        Assert.Equal(1, profile.Station.Id);
        Assert.True(profile.Services.BackendRunning);
    }

    [Fact]
    public async Task GetEditableProfileReadsTheStationAsTheFormEditsItAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-profile-edit");

        AzuraCastStation station = await recorded.Client.Station(1).GetEditableProfileAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/profile/edit");
        Assert.True(station.IsEnabled);
        Assert.Equal(AzuraCastFrontendAdapter.Icecast, station.FrontendType);
    }

    [Fact]
    public async Task UpdateProfileSendsTheBodyWithPutAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-profile-update");
        AzuraCastStationUpdateRequest body = new() { Name = "rw88-station", Description = "Recorded by the library tests." };

        await recorded.Client.Station(1).UpdateProfileAsync(body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/profile/edit");
        Assert.Equal("""{"name":"rw88-station","description":"Recorded by the library tests."}""", sent.Body);
    }

    [Fact]
    public async Task GetQuotaReadsTheUsageOfTheMediaStorageAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-quota");

        AzuraCastStationQuota quota = await recorded.Client.Station(1).GetQuotaAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/quota");
        Assert.InRange(quota.UsedPercent, 0, 100);
        Assert.False(quota.IsFull);
    }

    [Fact]
    public async Task GetQuotaOfTypePutsTheTypeInThePathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-quota-station-media");

        AzuraCastStationQuota quota = await recorded.Client.Station(1).GetQuotaOfTypeAsync("station_media", TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/quota/station_media");
        Assert.InRange(quota.UsedPercent, 0, 100);
    }

    [Fact]
    public async Task GetCustomAssetReadsWhetherTheAssetWasUploadedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-custom-asset-background");

        AzuraCastUploadedRecordStatus asset = await recorded.Client.Station(1).GetCustomAssetAsync("background", TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/custom_assets/background");
        Assert.False(asset.HasRecord);
        Assert.NotNull(asset.Url);
    }

    [Fact]
    public async Task UploadCustomAssetSendsTheFileAsMultipartAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-custom-asset-album-art-upload");
        await using MemoryStream content = new(Encoding.UTF8.GetBytes("IMAGE-BYTES"));

        await recorded.Client.Station(1).UploadCustomAssetAsync("album_art", content, "cover.png", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/custom_assets/album_art");
        CallAssert.AssertMultipartFile(sent, "cover.png", "IMAGE-BYTES");
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task DeleteCustomAssetSendsDeleteAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-custom-asset-delete");

        await recorded.Client.Station(1).DeleteCustomAssetAsync("background", TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/custom_assets/background");
    }

    [Fact]
    public async Task GetFallbackReadsWhetherTheStationHasAFallbackTrackAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-fallback");

        AzuraCastUploadedRecordStatus fallback = await recorded.Client.Station(1).GetFallbackAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/fallback");
        Assert.False(fallback.HasRecord);
        Assert.Null(fallback.Url);
    }

    [Fact]
    public async Task UploadFallbackSendsTheFileAsMultipartAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-fallback-upload");
        await using MemoryStream content = new(Encoding.UTF8.GetBytes("AUDIO-BYTES"));

        await recorded.Client.Station(1).UploadFallbackAsync(content, "fallback.mp3", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/fallback");
        CallAssert.AssertMultipartFile(sent, "fallback.mp3", "AUDIO-BYTES");
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task DeleteFallbackSendsDeleteAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-fallback-delete");

        await recorded.Client.Station(1).DeleteFallbackAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/fallback");
    }

    [Fact]
    public async Task ListLogsReadsTheLogsOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-logs");

        IReadOnlyList<AzuraCastLogType> logs = await recorded.Client.Station(1).ListLogsAsync(TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/logs");
        Assert.Equal(6, logs.Count);
        Assert.Equal("liquidsoap_log", logs[0].Key);
    }

    [Fact]
    public async Task GetLogReadsOneLogAsOneObjectAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-log-icecast-error");

        AzuraCastLogContents log = await recorded.Client.Station(1).GetLogAsync("icecast_error_log", cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/log/icecast_error_log");
        Assert.NotEmpty(log.Contents);
        Assert.True(log.Position > 0);
    }

    [Fact]
    public async Task UpdateNowPlayingPostsTheMetadataAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-nowplaying-update");
        Dictionary<string, string> metadata = new(StringComparer.Ordinal) { ["title"] = "Recorded title", ["artist"] = "Recorded artist" };

        await recorded.Client.Station(1).UpdateNowPlayingAsync(metadata, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/nowplaying/update");
        Assert.Equal("""{"title":"Recorded title","artist":"Recorded artist"}""", sent.Body);
    }

    [Fact]
    public async Task GetLogOfAnInvalidLogIsAServerExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-log-invalid");

        AzuraCastServerException exception = await Assert.ThrowsAsync<AzuraCastServerException>(async () => await recorded.Client.Station(1).GetLogAsync("missing_log", cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("Exception", exception.ErrorType);
    }

    [Fact]
    public async Task GetQuotaOfAnUnknownTypeIsAnsweredLikeAnyQuotaAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-quota-unknown");

        AzuraCastStationQuota quota = await recorded.Client.Station(1).GetQuotaOfTypeAsync("unknown", TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/quota/unknown");
        Assert.False(quota.IsFull);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-profile-denied", static async client => await client.Station(1).GetProfileAsync(TestContext.Current.CancellationToken));

    [Fact]
    public async Task APathValueThatIsNullEmptyOrADotSegmentIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStation station = recorded.Client.Station(1);
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsPathValueAsync(recorded, "type", async type => await station.GetQuotaOfTypeAsync(type, token));
        await CallAssert.RejectsPathValueAsync(recorded, "type", async type => await station.GetCustomAssetAsync(type, token));
        await CallAssert.RejectsPathValueAsync(recorded, "type", async type => await station.UploadCustomAssetAsync(type, content, "cover.png", cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "type", async type => await station.DeleteCustomAssetAsync(type, token));
        await CallAssert.RejectsPathValueAsync(recorded, "logKey", async logKey => await station.GetLogAsync(logKey, cancellationToken: token));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task AFileNameThatIsNullEmptyOrWhiteSpaceIsRejectedWithoutSendingAsync(string? value)
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStation station = recorded.Client.Station(1);
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await station.UploadCustomAssetAsync("album_art", content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await station.UploadFallbackAsync(content, fileName, cancellationToken: token));
    }

    [Fact]
    public async Task ABodyOrStreamThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStation station = recorded.Client.Station(1);
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await station.UpdateProfileAsync(NullArgument.Of<AzuraCastStationUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await station.UploadCustomAssetAsync("album_art", NullArgument.Of<Stream>(), "cover.png", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await station.UploadFallbackAsync(NullArgument.Of<Stream>(), "fallback.mp3", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "metadata", async () => await station.UpdateNowPlayingAsync(NullArgument.Of<IReadOnlyDictionary<string, string>>(), token));
    }
}
