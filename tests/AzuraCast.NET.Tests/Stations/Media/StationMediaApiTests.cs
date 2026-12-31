using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Media;

/// <summary>
/// The media area of a station, called through the public client against recorded answers: the request that it sends and the value that it reads.
/// </summary>
public sealed class StationMediaApiTests
{
    [Fact]
    public async Task GetReadsOneFileByItsIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-file");

        AzuraCastStationMedia file = await recorded.Client.Station(1).Media.GetAsync(18, TestContext.Current.CancellationToken);

        Assert.Equal(18, file.Id);
        Assert.Equal(RecordedKit.UniqueId, file.UniqueId);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/file/18");
    }

    [Fact]
    public async Task CreateSendsThePathAndTheBase64ContentAndReadsTheCreatedFileAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-create");
        AzuraCastStationMediaCreateRequest request = new() { Path = "rw88-json.mp3", File = "SUQz" };

        AzuraCastStationMedia file = await recorded.Client.Station(1).Media.CreateAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal("rw88-json.mp3", file.Path);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/files");
        Assert.Equal("""{"path":"rw88-json.mp3","file":"SUQz"}""", sent.Body);
    }

    [Fact]
    public async Task UpdateSendsTheWeightOfAPlaylistOnlyWhenItIsSetAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-update");
        AzuraCastStationMediaPlaylistRequest weighted = new() { Id = 3, Weight = 2 };
        AzuraCastStationMediaPlaylistRequest unweighted = new() { Id = 4 };
        AzuraCastStationMediaUpdateRequest request = new() { Playlists = [weighted, unweighted] };

        await recorded.Client.Station(1).Media.UpdateAsync(18, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/file/18");
        Assert.Equal("""{"playlists":[{"id":3,"weight":2},{"id":4}]}""", sent.Body);
    }

    [Fact]
    public async Task ListDirectoriesSendsTheDirectoryAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", "/api/station/1/files/directories?currentDirectory=music%2Frock", MediaTypeNames.Application.Json, """{"rows":[{"name":"live","path":"music/rock/live"}]}""");

        AzuraCastStationFileDirectories directories = await recorded.Client.Station(1).Media.ListDirectoriesAsync("music/rock", TestContext.Current.CancellationToken);

        Assert.Equal("music/rock/live", Assert.Single(directories.Rows).Path);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/files/directories?currentDirectory=music%2Frock");
    }

    [Fact]
    public async Task CreateDirectorySendsTheNameAndTheParentAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-mkdir");
        AzuraCastStationFileDirectoryCreateRequest request = new() { CurrentDirectory = string.Empty, Name = "rw88-dir2" };

        await recorded.Client.Station(1).Media.CreateDirectoryAsync(request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/files/mkdir");
        Assert.Equal("""{"currentDirectory":"","name":"rw88-dir2"}""", sent.Body);
    }

    [Fact]
    public async Task RenameIsAPutWithTheOldAndTheNewPathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-rename");
        AzuraCastStationFileUpdateRequest request = new() { File = "rw88-dir2", NewPath = "rw88-dir3" };

        await recorded.Client.Station(1).Media.RenameAsync(request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/files/rename");
        Assert.Equal("""{"file":"rw88-dir2","newPath":"rw88-dir3"}""", sent.Body);
    }

    [Fact]
    public async Task ABatchThatAnswers200WithSuccessFalseThrowsWithTheReasonsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-batch-failure");
        AzuraCastStationFileBatchUpdateRequest request = new() { Do = AzuraCastStationFileBatchAction.Move, Dirs = ["rw88-missing"], Directory = "rw88-dir" };

        AzuraCastApiException exception = await Assert.ThrowsAsync<AzuraCastApiException>(async () => await recorded.Client.Station(1).Media.RunBatchAsync(request, TestContext.Current.CancellationToken));

        Assert.Equal(HttpMethod.Put, exception.Method);
        Assert.Equal("/api/station/1/files/batch", exception.RequestPath);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Contains("rw88-missing", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(ResponseAnonymiser.Host, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheNormalCaseWorksAndTheUploadStreamsTheFileAndLeavesTheStreamOpenAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-upload");
        await using MemoryStream content = new(Encoding.ASCII.GetBytes("ID3-rw70"));

        await recorded.Client.Station(1).Media.UploadAsync(content, "rw70-a.mp3", "rw70-dir", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/files/upload");
        CallAssert.AssertMultipartFile(sent, "rw70-a.mp3", "ID3-rw70");
        Assert.Contains("name=currentDirectory", sent.Body, StringComparison.Ordinal);
        Assert.Contains("rw70-dir", sent.Body, StringComparison.Ordinal);
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task ExportBulkReadsTheCsvTextAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-bulk-export");

        string text = await recorded.Client.Station(1).Media.ExportBulkAsync(TestContext.Current.CancellationToken);

        Assert.StartsWith("id,unique_id,song_id,path,title", text, StringComparison.Ordinal);
        Assert.Contains("rw88-a.mp3", text, StringComparison.Ordinal);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/files/bulk");
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionOfEveryMethodThatNamesAFileAsync()
    {
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();
        AzuraCastStationWaveformCreateRequest waveform = new() { Data = [] };

        await CallAssert.RejectsMissingAsync("station-1-file-99999-put-not-found", async client => await client.Station(1).Media.UpdateAsync(99999, new AzuraCastStationMediaUpdateRequest(), token));
        await CallAssert.RejectsMissingAsync("station-1-file-99999-delete-not-found", async client => await client.Station(1).Media.DeleteAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-file-99999-play-get-not-found", async client => await client.Station(1).Media.DownloadAsync(99999, token));
        await CallAssert.RejectsMissingAsync("station-1-file-missing-id-play-get-not-found", async client => await client.Station(1).Media.DownloadByUniqueIdAsync("missing-id", token));
        await CallAssert.RejectsMissingAsync("station-1-files-download-file-missing-mp3-get-not-found", async client => await client.Station(1).Media.DownloadByPathAsync("missing.mp3", token));
        await CallAssert.RejectsMissingAsync("station-1-art-rw88unknown-post-not-found", async client => await client.Station(1).Media.UploadArtAsync("rw88unknown", content, "cover.png", cancellationToken: token));
        await CallAssert.RejectsMissingAsync("station-1-art-rw88unknown-delete-not-found", async client => await client.Station(1).Media.DeleteArtAsync("rw88unknown", token));
        await CallAssert.RejectsMissingAsync("station-1-waveform-missing-id-get-not-found", async client => await client.Station(1).Media.GetWaveformAsync("missing-id", token));
        await CallAssert.RejectsMissingAsync("station-1-waveform-missing-id-post-not-found", async client => await client.Station(1).Media.CreateWaveformAsync("missing-id", waveform, token));
    }

    [Fact]
    public async Task AUniqueIdThatIsNullEmptyOrADotSegmentIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationMediaApi media = recorded.Client.Station(1).Media;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();
        AzuraCastStationWaveformCreateRequest waveform = new() { Data = [] };

        await CallAssert.RejectsPathValueAsync(recorded, "mediaUniqueId", async mediaUniqueId => await media.DownloadByUniqueIdAsync(mediaUniqueId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "mediaUniqueId", async mediaUniqueId => await media.UploadArtAsync(mediaUniqueId, content, "cover.png", cancellationToken: token));
        await CallAssert.RejectsPathValueAsync(recorded, "mediaUniqueId", async mediaUniqueId => await media.DeleteArtAsync(mediaUniqueId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "mediaUniqueId", async mediaUniqueId => await media.GetWaveformAsync(mediaUniqueId, token));
        await CallAssert.RejectsPathValueAsync(recorded, "mediaUniqueId", async mediaUniqueId => await media.CreateWaveformAsync(mediaUniqueId, waveform, token));
    }

    [Fact]
    public async Task AFileNameOrPathThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationMediaApi media = recorded.Client.Station(1).Media;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsStringAsync(recorded, "path", value: null, async path => await media.DownloadByPathAsync(path, token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value: null, async fileName => await media.UploadAsync(content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value: null, async fileName => await media.UploadArtAsync("media-id", content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value: null, async fileName => await media.PreviewBulkImportAsync(content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value: null, async fileName => await media.ImportBulkAsync(content, fileName, cancellationToken: token));
    }

    [Fact]
    public async Task ABodyQueryOrStreamThatIsNullIsRejectedWithoutSendingAsync()
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationMediaApi media = recorded.Client.Station(1).Media;
        CancellationToken token = TestContext.Current.CancellationToken;

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await media.CreateAsync(NullArgument.Of<AzuraCastStationMediaCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await media.UpdateAsync(3, NullArgument.Of<AzuraCastStationMediaUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "query", async () => await media.ListEntriesAsync(NullArgument.Of<AzuraCastStationMediaListEntriesQuery>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await media.CreateDirectoryAsync(NullArgument.Of<AzuraCastStationFileDirectoryCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await media.RenameAsync(NullArgument.Of<AzuraCastStationFileUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await media.RunBatchAsync(NullArgument.Of<AzuraCastStationFileBatchUpdateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await media.UploadAsync(NullArgument.Of<Stream>(), "song.mp3", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await media.UploadArtAsync("media-id", NullArgument.Of<Stream>(), "cover.png", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "request", async () => await media.CreateWaveformAsync("media-id", NullArgument.Of<AzuraCastStationWaveformCreateRequest>(), token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await media.PreviewBulkImportAsync(NullArgument.Of<Stream>(), "bulk.csv", cancellationToken: token));
        await CallAssert.RejectsNullAsync(recorded, "content", async () => await media.ImportBulkAsync(NullArgument.Of<Stream>(), "bulk.csv", cancellationToken: token));
    }
}
