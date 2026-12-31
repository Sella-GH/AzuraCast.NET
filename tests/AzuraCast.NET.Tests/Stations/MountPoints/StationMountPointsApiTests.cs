using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.MountPoints;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.MountPoints;

/// <summary>
/// The mount point area sends the requests of its operations and reads the recorded answers.
/// </summary>
public sealed class StationMountPointsApiTests
{
    private const string IntroPath = "/api/station/1/mount/16/intro";

    [Fact]
    public async Task GetReadsOneMountPointAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-mount-1");

        AzuraCastStationMount mount = await recorded.Client.Station(1).MountPoints.GetAsync(1, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/mount/1");
        Assert.Equal(1, mount.Id);
        Assert.Equal(128, mount.AutodjBitrate);
    }

    [Fact]
    public async Task CreateSendsTheMountPointAndReturnsTheCreatedOneAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-mounts-create");
        AzuraCastStationMountCreateRequest body = new() { Name = "/rw88-mount2", DisplayName = "rw88-mount2", AutodjFormat = AzuraCastStreamFormat.Mp3, AutodjBitrate = 96 };

        AzuraCastStationMount created = await recorded.Client.Station(1).MountPoints.CreateAsync(body, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/mounts");
        Assert.Equal("""{"name":"/rw88-mount2","display_name":"rw88-mount2","autodj_format":"mp3","autodj_bitrate":96}""", sent.Body);
        Assert.Equal(5, created.Id);
        Assert.Equal("/rw88-mount2", created.Name);
    }

    [Fact]
    public async Task DownloadIntroReturnsTheTrackAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", IntroPath, RecordedKit.AudioType, "ID3-intro", "attachment; filename=\"mount_16_intro.mp3\"");

        await using AzuraCastDownload intro = await recorded.Client.Station(1).MountPoints.DownloadIntroAsync(16, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, IntroPath);
        Assert.Equal(RecordedKit.AudioType, intro.ContentType);
        Assert.Equal("mount_16_intro.mp3", intro.FileName);
        Assert.Equal("ID3-intro", await StreamText.ReadAsync(intro.Stream));
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsMissingAsync("station-1-mount-99999-put-not-found", async client => await client.Station(1).MountPoints.UpdateAsync(99999, new AzuraCastStationMountUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-mount-99999-delete-not-found", async client => await client.Station(1).MountPoints.DeleteAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-mount-99999-intro-post-not-found", async client => await client.Station(1).MountPoints.UploadIntroAsync(99999, content, "intro.mp3", cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-mount-99999-intro-delete-not-found", async client => await client.Station(1).MountPoints.DeleteIntroAsync(99999, token));
    }

    [Fact]
    public async Task ABodyOrStreamThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationMountPointsApi mountPoints = recorded.Client.Station(1).MountPoints;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await mountPoints.CreateAsync(NullArgument.Of<AzuraCastStationMountCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await mountPoints.UpdateAsync(5, NullArgument.Of<AzuraCastStationMountUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await mountPoints.UploadIntroAsync(5, NullArgument.Of<Stream>(), "intro.mp3", cancellationToken: token));
    }
}
