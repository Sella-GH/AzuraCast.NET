using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Stations.Media;

/// <summary>
/// The media area of a station, called through the public client against recorded answers: the request that it sends and the value that it reads.
/// </summary>
public sealed class StationMediaApiTests
{
    [Fact]
    public async Task ListReadsEveryFileOfTheStationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-files");

        IReadOnlyList<AzuraCastStationMedia> files = await recorded.Client.Station(1).Media.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains(files, static file => string.Equals(file.Path, "golden-hour.mp3", StringComparison.Ordinal));
        Assert.Equal(8, files.Count);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/files");
    }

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
    public async Task UpdateSendsOnlyTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-update");
        AzuraCastStationMediaUpdateRequest request = new() { Title = "rw88 tone a", Genre = "rw88" };

        await recorded.Client.Station(1).Media.UpdateAsync(18, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/file/18");
        Assert.Equal("""{"title":"rw88 tone a","genre":"rw88"}""", sent.Body);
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
    public async Task DeleteCallsTheFileAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-delete");

        await recorded.Client.Station(1).Media.DeleteAsync(22, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, "/api/station/1/file/22");
    }

    [Fact]
    public async Task DownloadStreamsTheFileOfAnIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", "/api/station/1/file/3/play", RecordedKit.AudioType, "ID3-rw70", "attachment; filename=\"rw70-a.mp3\"");

        await using AzuraCastDownload download = await recorded.Client.Station(1).Media.DownloadAsync(3, TestContext.Current.CancellationToken);

        Assert.Equal(RecordedKit.AudioType, download.ContentType);
        Assert.Equal("rw70-a.mp3", download.FileName);
        Assert.Equal("ID3-rw70", await StreamText.ReadAsync(download.Stream));
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/file/3/play");
    }

    [Fact]
    public async Task DownloadByUniqueIdCallsThePlayRouteWithTheUniqueIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", $"/api/station/1/file/{RecordedKit.UniqueId}/play", RecordedKit.AudioType, "ID3-rw70");

        await using AzuraCastDownload download = await recorded.Client.Station(1).Media.DownloadByUniqueIdAsync(RecordedKit.UniqueId, TestContext.Current.CancellationToken);

        Assert.Equal("ID3-rw70", await StreamText.ReadAsync(download.Stream));
        CallAssert.Sent(recorded, HttpMethod.Get, $"/api/station/1/file/{RecordedKit.UniqueId}/play");
    }

    [Fact]
    public async Task DownloadByPathCallsTheDownloadRouteWithTheEscapedPathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", "/api/station/1/files/download?file=rw70-dir%2Frw70%20d.mp3", RecordedKit.AudioType, "ID3-rw70");

        await using AzuraCastDownload download = await recorded.Client.Station(1).Media.DownloadByPathAsync("rw70-dir/rw70 d.mp3", TestContext.Current.CancellationToken);

        Assert.Equal(RecordedKit.AudioType, download.ContentType);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/files/download?file=rw70-dir%2Frw70%20d.mp3");
    }

    [Fact]
    public async Task ListEntriesSendsTheDirectoryAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-entries");
        AzuraCastStationMediaListEntriesQuery query = new() { CurrentDirectory = "rw88-dir" };

        IReadOnlyList<AzuraCastFileList> entries = await recorded.Client.Station(1).Media.ListEntriesAsync(query, TestContext.Current.CancellationToken);

        AzuraCastFileList entry = Assert.Single(entries);
        Assert.Equal(AzuraCastFileType.Media, entry.Type);
        Assert.Equal("rw88-dir/rw88-d.mp3", entry.Path);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/files/list?currentDirectory=rw88-dir");
    }

    [Fact]
    public async Task ListEntriesSendsTheSearchPhraseAndTheCacheFlagInTheOrderOfTheDocumentAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-list-search");
        AzuraCastStationMediaListEntriesQuery query = new() { CurrentDirectory = string.Empty, SearchPhrase = "rw88", FlushCache = true };

        IReadOnlyList<AzuraCastFileList> entries = await recorded.Client.Station(1).Media.ListEntriesAsync(query, TestContext.Current.CancellationToken);

        Assert.Equal("rw88-a.mp3", Assert.Single(entries).Path);
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/files/list?currentDirectory=&searchPhrase=rw88&flushCache=true");
    }

    [Fact]
    public async Task ListDirectoriesReadsTheRowsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-directories");

        AzuraCastStationFileDirectories directories = await recorded.Client.Station(1).Media.ListDirectoriesAsync(cancellationToken: TestContext.Current.CancellationToken);

        Assert.Contains(directories.Rows, static row => string.Equals(row.Path, "archive", StringComparison.Ordinal));
        Assert.Contains(directories.Rows, static row => string.Equals(row.Path, "jingles", StringComparison.Ordinal));
        CallAssert.Sent(recorded, HttpMethod.Get, "/api/station/1/files/directories");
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
    public async Task RunBatchIsAPutAndReadsTheResultAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-batch-playlist");
        AzuraCastStationFileBatchUpdateRequest request = new() { Do = AzuraCastStationFileBatchAction.Playlist, Files = ["rw88-c.mp3"], Dirs = [], Playlists = ["8"] };

        AzuraCastMediaBatchResult result = await recorded.Client.Station(1).Media.RunBatchAsync(request, TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        Assert.Equal(["rw88-c.mp3"], result.Files);
        Assert.Null(result.Record);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/files/batch");
        Assert.Equal("""{"do":"playlist","files":["rw88-c.mp3"],"dirs":[],"playlists":["8"]}""", sent.Body);
    }

    [Fact]
    public async Task RunBatchReadsThePlaylistThatTheActionCreatedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-batch-playlist-new");
        AzuraCastStationFileBatchUpdateRequest request = new() { Do = AzuraCastStationFileBatchAction.Playlist, Files = ["rw70-a.mp3"], Dirs = [], Playlists = ["new"], NewPlaylistName = "rw70-new" };

        AzuraCastMediaBatchResult result = await recorded.Client.Station(1).Media.RunBatchAsync(request, TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        Assert.Equal(["rw70-a.mp3"], result.Files);
        AzuraCastMediaBatchResultRecord record = Assert.IsType<AzuraCastMediaBatchResultRecord>(result.Record);
        Assert.Equal(37, record.Id);
        Assert.Equal("rw70-new", record.Name);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, "/api/station/1/files/batch");
        Assert.Equal("""{"do":"playlist","files":["rw70-a.mp3"],"dirs":[],"playlists":["new"],"new_playlist_name":"rw70-new"}""", sent.Body);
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
        Assert.Contains("success set to false", exception.Message, StringComparison.Ordinal);
        Assert.Contains("rw88-missing", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(ResponseAnonymiser.Host, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UploadStreamsTheFileAsMultipartAndLeavesTheStreamOpenAsync()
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
    public async Task UploadWithoutADirectorySendsNoDirectoryPartAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-upload");
        await using MemoryStream content = new([1, 2, 3]);

        await recorded.Client.Station(1).Media.UploadAsync(content, "rw70-a.mp3", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/files/upload");
        CallAssert.AssertMultipartFile(sent, "rw70-a.mp3");
        Assert.DoesNotContain("currentDirectory", sent.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UploadArtSendsTheImageToTheArtOfTheUniqueIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-art-upload");
        await using MemoryStream content = new(Encoding.ASCII.GetBytes("JPEG-rw70"));

        await recorded.Client.Station(1).Media.UploadArtAsync(RecordedKit.UniqueId, content, "rw70-art.jpg", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, $"/api/station/1/art/{RecordedKit.UniqueId}");
        CallAssert.AssertMultipartFile(sent, "rw70-art.jpg", "JPEG-rw70");
        Assert.True(content.CanRead);
    }

    [Fact]
    public async Task DeleteArtCallsTheArtOfTheUniqueIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-art-delete");

        await recorded.Client.Station(1).Media.DeleteArtAsync(RecordedKit.UniqueId, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Delete, $"/api/station/1/art/{RecordedKit.UniqueId}");
    }

    [Fact]
    public async Task GetWaveformReadsThePeaksOfTheUniqueIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-waveform");

        AzuraCastStationWaveform waveform = await recorded.Client.Station(1).Media.GetWaveformAsync(RecordedKit.UniqueId, TestContext.Current.CancellationToken);

        Assert.Equal(3, waveform.Data.Count);
        Assert.Equal("rw88", waveform.Source);
        CallAssert.Sent(recorded, HttpMethod.Get, $"/api/station/1/waveform/{RecordedKit.UniqueId}");
    }

    [Fact]
    public async Task CreateWaveformSendsThePeaksAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-waveform-create");
        AzuraCastStationWaveformCreateRequest request = new() { Data = [], Source = "rw88", Channels = 1 };

        await recorded.Client.Station(1).Media.CreateWaveformAsync(RecordedKit.UniqueId, request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, $"/api/station/1/waveform/{RecordedKit.UniqueId}");
        Assert.Equal("""{"data":[],"source":"rw88","channels":1}""", sent.Body);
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
    public async Task PreviewBulkImportUploadsTheCsvAndReadsTheChangesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-bulk-preview");
        await using MemoryStream content = new(Encoding.ASCII.GetBytes("id,path\r\n4,rw70-b.mp3\r\n"));

        AzuraCastStationBulkMediaPreview preview = await recorded.Client.Station(1).Media.PreviewBulkImportAsync(content, "rw70-bulk.csv", cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(preview.Success);
        Assert.Equal(1, preview.TotalChanges);
        Assert.Equal("rw88 tone", Assert.Single(preview.PreviewResults).Title);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/files/bulk/preview");
        CallAssert.AssertMultipartFile(sent, "rw70-bulk.csv");
    }

    [Fact]
    public async Task ImportBulkUploadsTheCsvAndReadsTheResultsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("station-1-media-bulk-import");
        await using MemoryStream content = new(Encoding.ASCII.GetBytes("id,path\r\n4,rw70-b.mp3\r\n"));

        AzuraCastStationBulkMediaImport result = await recorded.Client.Station(1).Media.ImportBulkAsync(content, "rw70-bulk.csv", cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        Assert.True(Assert.Single(result.ImportResults).Success);
        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, "/api/station/1/files/bulk");
        CallAssert.AssertMultipartFile(sent, "rw70-bulk.csv");
    }

    [Fact]
    public async Task AMissingFileIsANotFoundExceptionAsync()
        => await CallAssert.RejectsMissingAsync("station-1-media-not-found", static async client => await client.Station(1).Media.GetAsync(99999, TestContext.Current.CancellationToken));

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
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
        => await CallAssert.RejectsDeniedAsync("station-1-files-denied", static async client => await client.Station(1).Media.ListAsync(cancellationToken: TestContext.Current.CancellationToken));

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

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task AFileNameOrPathThatIsNullEmptyOrWhiteSpaceIsRejectedWithoutSendingAsync(string? value)
    {
        using RecordedAzuraCastClient recorded = new([]);
        IAzuraCastStationMediaApi media = recorded.Client.Station(1).Media;
        CancellationToken token = TestContext.Current.CancellationToken;
        await using MemoryStream content = new();

        await CallAssert.RejectsStringAsync(recorded, "path", value, async path => await media.DownloadByPathAsync(path, token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await media.UploadAsync(content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await media.UploadArtAsync("media-id", content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await media.PreviewBulkImportAsync(content, fileName, cancellationToken: token));
        await CallAssert.RejectsStringAsync(recorded, "fileName", value, async fileName => await media.ImportBulkAsync(content, fileName, cancellationToken: token));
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
