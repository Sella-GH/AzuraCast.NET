using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.PublicApi.Stations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Reports;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The request builder: escaping, date and truth value formats, stations by ID or short name, the check of an ID in the path, the base path and the connection in the options.
/// </summary>
public sealed class HttpRequestBuilderTests
{
    private static readonly AzuraCastConnection Connection = HttpTestHost.CreateConnection();

    [Fact]
    public void ADotSegmentAndASlashInAPathValueCannotChangeThePath()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationWaveform> builder = new(StationsMediaOperations.GetStationMediaWaveform);

        using HttpRequestMessage request = builder.With("station_id", 1).With("media_id", "../../../admin/users").Build(Connection);

        Assert.Equal("/api/station/1/waveform/..%2F..%2F..%2Fadmin%2Fusers", request.RequestUri?.AbsolutePath);
        Assert.Empty(request.RequestUri?.Query ?? string.Empty);
    }

    [Fact]
    public void AnAmpersandAHashAndASlashInAQueryValueAreEscaped()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(StationsMediaOperations.GetStationFileDownload);

        using HttpRequestMessage request = builder.With("station_id", 1).With("file", "Rock & Roll/Track #1.mp3").Build(Connection);

        Assert.Equal("?file=Rock%20%26%20Roll%2FTrack%20%231.mp3", request.RequestUri?.Query);
        Assert.Equal(string.Empty, request.RequestUri?.Fragment);
    }

    [Fact]
    public void AValueCannotInjectAnotherParameter()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> builder = new(PublicApiStationsOperations.GetSchedule);

        using HttpRequestMessage request = builder.With("station_id", "a&rows=1").Build(Connection);

        Assert.Equal("/api/station/a%26rows%3D1/schedule", request.RequestUri?.AbsolutePath);
    }

    [Fact]
    public void AQueryKeyIsEscapedToo()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylist>> builder = new(StationsPlaylistsOperations.GetPlaylists);

        using HttpRequestMessage request = builder.With("station_id", 1).With("filter[type]", "a b").Build(Connection);

        Assert.Equal("?filter%5Btype%5D=a%20b", request.RequestUri?.Query);
    }

    [Fact]
    public void ADateAndTimeIsWrittenInUtcWhateverItsOffset()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> builder = new(PublicApiStationsOperations.GetSchedule);
        DateTimeOffset local = new(2026, 12, 11, 12, 0, 0, TimeSpan.FromHours(1));

        using HttpRequestMessage request = builder.With("station_id", 1).With("now", local).Build(Connection);

        Assert.Equal("?now=2026-12-11T11%3A00%3A00.0000000Z", request.RequestUri?.Query);
    }

    [Fact]
    public void ACalendarDateIsWrittenAsYearMonthDay()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, string> builder = new(StationsReportsOperations.GetStationSoundExchangeReport);

        using HttpRequestMessage request = builder.With("station_id", 1).With("start_date", new DateOnly(2026, 1, 2)).With("end_date", new DateOnly(2026, 12, 31)).Build(Connection);

        Assert.Equal("?start_date=2026-01-02&end_date=2026-12-31", request.RequestUri?.Query);
    }

    [Fact]
    public void ATruthValueAndANumberAreWrittenInvariantly()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastFileList>> builder = new(StationsMediaOperations.GetStationFileList);

        using HttpRequestMessage request = builder.With("station_id", 1).With("currentDirectory", "a").With("flushCache", value: true).Build(Connection);

        Assert.Equal("?currentDirectory=a&flushCache=true", request.RequestUri?.Query);
    }

    [Theory]
    [InlineData("my_station")]
    [InlineData("1")]
    public void AStationIsAnIdOrAShortName(string reference)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> builder = new(StationsMediaOperations.GetStationFileDirectories);

        using HttpRequestMessage request = builder.With("station_id", reference).Build(Connection);

        Assert.Equal($"/api/station/{reference}/files/directories", request.RequestUri?.AbsolutePath);
    }

    [Fact]
    public void AnOptionalParameterThatIsNullIsLeftOut()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> builder = new(PublicApiStationsOperations.GetSchedule);

        long? none = null;

        using HttpRequestMessage request = builder.With("station_id", 1).With("rows", 5).With("rows", none).Build(Connection);

        Assert.Empty(request.RequestUri?.Query ?? string.Empty);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(long.MinValue)]
    public void AnIdOfZeroOrLessInThePathIsRefusedForTheArgumentAndNotKept(long mediaId)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationMedia> builder = new(StationsMediaOperations.GetFile);
        builder.With("station_id", 1);

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => builder.With("id", mediaId));

        Assert.Equal(nameof(mediaId), exception.ParamName);
        Assert.Equal(mediaId, exception.ActualValue);
        Assert.Throws<InvalidOperationException>(() => builder.Build(Connection));
    }

    [Fact]
    public void AnIdOfOneInThePathAndAWholeNumberOfZeroInTheQueryAreSent()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationMedia> file = new(StationsMediaOperations.GetFile);
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> schedule = new(PublicApiStationsOperations.GetSchedule);

        using HttpRequestMessage fileRequest = file.With("station_id", 1).With("id", 1).Build(Connection);
        using HttpRequestMessage scheduleRequest = schedule.With("station_id", 1).With("rows", 0).Build(Connection);

        Assert.Equal("/api/station/1/file/1", fileRequest.RequestUri?.AbsolutePath);
        Assert.Equal("?rows=0", scheduleRequest.RequestUri?.Query);
    }

    [Fact]
    public void AMissingRequiredParameterAndAnUnknownNameAreProgrammingErrors()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> builder = new(StationsMediaOperations.GetStationFileDirectories);
        const string? NoString = null;

        Assert.Throws<InvalidOperationException>(() => builder.Build(Connection));
        Assert.Throws<ArgumentException>(() => builder.With("nothing", "x"));
        Assert.Throws<ArgumentNullException>(() => builder.With("station_id", NoString));
    }

    [Fact]
    public void AnInstallBelowAPathKeepsItsPath()
    {
        AzuraCastConnection below = HttpTestHost.CreateConnection(path: "/azuracast");
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> builder = new(PublicApiOperations.GetStatus);

        using HttpRequestMessage request = builder.Build(below);

        Assert.Equal("https://azuracast.example/azuracast/api/status", request.RequestUri?.AbsoluteUri);
    }

    [Fact]
    public void TheRequestCarriesItsConnectionAndWhetherItSendsTheKey()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> anonymous = new(PublicApiOperations.GetStatus);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> keyed = new(StationsMediaOperations.GetStationFileDirectories);

        using HttpRequestMessage first = anonymous.Build(Connection);
        using HttpRequestMessage second = keyed.With("station_id", 1).Build(Connection);

        Assert.True(first.Options.TryGetValue(AzuraCastRequestOptions.Connection, out AzuraCastConnection? connection));
        Assert.Same(Connection, connection);
        Assert.True(first.Options.TryGetValue(AzuraCastRequestOptions.SendsApiKey, out bool firstSends));
        Assert.False(firstSends);
        Assert.True(second.Options.TryGetValue(AzuraCastRequestOptions.SendsApiKey, out bool secondSends));
        Assert.True(secondSends);
    }

    [Fact]
    public async Task AJsonBodyIsSentAsJsonAsync()
    {
        AzuraCastRequestBuilder<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> builder = new(StationsPlaylistsOperations.AddPlaylist);
        AzuraCastStationPlaylistCreateRequest body = new() { Name = "Morning" };

        using HttpRequestMessage request = builder.With("station_id", 1).WithBody(body).Build(Connection);

        Assert.Equal(MediaTypeNames.Application.Json, request.Content?.Headers.ContentType?.MediaType);
        Assert.Equal(RecordedKit.PlaylistBody, await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public void ABodyNeedsAJsonDescriptionAndAJsonDescriptionNeedsABody()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> none = new(PublicApiOperations.GetStatus);
        AzuraCastRequestBuilder<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> json = new(StationsPlaylistsOperations.AddPlaylist);

        Assert.Throws<InvalidOperationException>(() => none.WithBody(new AzuraCastNoContent()));
        Assert.Throws<InvalidOperationException>(() => json.With("station_id", 1).Build(Connection));
    }

    [Theory]
    [InlineData("song.mp3", null, RecordedKit.AudioType)]
    [InlineData("song.unknownextension", null, MediaTypeNames.Application.Octet)]
    [InlineData("song", null, MediaTypeNames.Application.Octet)]
    [InlineData("song.mp3", "audio/ogg", "audio/ogg")]
    public async Task AFilePartWithoutAMediaTypeGetsOneFromItsNameAsync(string fileName, string? contentType, string expected)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostUploadFile);
        await using MemoryStream file = new([1, 2, 3]);

        using HttpRequestMessage request = builder.With("station_id", 1).WithFile("file", file, fileName, contentType).Build(Connection);
        string text = await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Contains($"Content-Type: {expected}", text, StringComparison.Ordinal);
    }

    [Fact]
    public void APartThatTheDescriptionDoesNotHaveIsRejected()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostUploadFile);
        using MemoryStream file = new();

        Assert.Throws<ArgumentException>(() => builder.WithFile("other", file, "a.mp3"));
        Assert.Throws<ArgumentException>(() => builder.WithText("file", "a"));
    }

    [Fact]
    public void AFileThatCannotBeReadIsRejectedWithTheNameOfThePublicArgument()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostUploadFile);
        MemoryStream closed = new();
        closed.Dispose();

        ArgumentException exception = Assert.Throws<ArgumentException>(() => builder.WithFile("file", closed, "a.mp3"));

        Assert.Equal("content", exception.ParamName);
    }

    [Fact]
    public void ARequiredPartThatIsNotSetIsAProgrammingError()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostUploadFile);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => builder.With("station_id", 1).WithText("currentDirectory", "a").Build(Connection));

        Assert.Contains("postUploadFile", exception.Message, StringComparison.Ordinal);
        Assert.Contains("file", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ATextPartIsWrittenIntoTheFormAsync()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostUploadFile);
        await using MemoryStream file = new([1, 2, 3]);

        using HttpRequestMessage request = builder.With("station_id", 1).WithFile("file", file, "a.mp3").WithText("currentDirectory", "Jingles/2026").Build(Connection);
        string text = await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Contains("name=currentDirectory", text, StringComparison.Ordinal);
        Assert.Contains("Jingles/2026", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AFormWithOnlyAnOptionalTextPartIsBuiltAsync()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastPlaylistConfigurationImportResult> builder = new(StationsPlaylistsOperations.PostStationPlaylistsImportConfig);

        using HttpRequestMessage request = builder.With("station_id", 1).WithText("name_prefix", "Imported ").Build(Connection);
        string text = await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Contains("name=name_prefix", text, StringComparison.Ordinal);
        Assert.Contains("Imported ", text, StringComparison.Ordinal);
        Assert.DoesNotContain("config_file", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ATextPartThatIsSetToNullAgainIsLeftOutAsync()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastPlaylistConfigurationImportResult> builder = new(StationsPlaylistsOperations.PostStationPlaylistsImportConfig);

        using HttpRequestMessage request = builder.With("station_id", 1).WithText("name_prefix", "Imported ").WithText("name_prefix", value: null).Build(Connection);
        string text = await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.DoesNotContain("name_prefix", text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheUrlCanBeBuiltWithoutARequestAndHoldsNoKey()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> builder = new(StationsMediaOperations.GetStationFileDirectories);

        Uri address = builder.With("station_id", "my station").BuildUri(Connection);

        Assert.Equal("https://azuracast.example/api/station/my%20station/files/directories", address.AbsoluteUri);
        Assert.DoesNotContain(HttpTestHost.Key, address.AbsoluteUri, StringComparison.Ordinal);
    }

    [Fact]
    public void TheUrlNeedsEveryRequiredParameter()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> builder = new(StationsMediaOperations.GetStationFileDirectories);

        Assert.Throws<InvalidOperationException>(() => builder.BuildUri(Connection));
        Assert.Throws<ArgumentNullException>(() => builder.BuildUri(NullArgument.Of<AzuraCastConnection>()));
    }

    [Fact]
    public void ANullEmptyOrDotSegmentPathValueNamesTheParameterOfTheDescription()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationWaveform> builder = new(StationsMediaOperations.GetStationMediaWaveform);
        const string? NoString = null;

        ArgumentNullException none = Assert.Throws<ArgumentNullException>(() => builder.With("media_id", NoString));
        ArgumentException empty = Assert.Throws<ArgumentException>(() => builder.With("media_id", string.Empty));
        ArgumentException dot = Assert.Throws<ArgumentException>(() => builder.With("media_id", "."));
        ArgumentException dots = Assert.Throws<ArgumentException>(() => builder.With("media_id", ".."));

        Assert.Equal("media_id", none.ParamName);
        Assert.Equal("media_id", empty.ParamName);
        Assert.Equal("media_id", dot.ParamName);
        Assert.Equal("media_id", dots.ParamName);
    }

    [Theory]
    [InlineData(AzuraCastStationReportSongRequestType.Recent, "?type=recent")]
    [InlineData(AzuraCastStationReportSongRequestType.History, "?type=history")]
    [InlineData(null, "")]
    public void AnEnumIsWrittenAsTheApiSpellsItAndLeftOutWithoutAValue(AzuraCastStationReportSongRequestType? type, string query)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationReportSongRequest>> builder = new(StationsReportsOperations.GetStationRequestsReport);

        using HttpRequestMessage request = builder.With("station_id", 1).With("type", type).Build(Connection);

        Assert.Equal(query, request.RequestUri?.Query);
    }

    [Theory]
    [InlineData(AzuraCastSortOrder.Ascending, "?sort=name&sortOrder=asc")]
    [InlineData(AzuraCastSortOrder.Descending, "?sort=name&sortOrder=desc")]
    [InlineData(null, "")]
    public void TheDirectionOfAListWithOneSortFieldTakesTheFieldAlong(AzuraCastSortOrder? order, string query)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationPlaylist>> builder = new(StationsPlaylistsOperations.GetPlaylists);

        using HttpRequestMessage request = builder.With("station_id", 1).WithSortOrder("name", order).Build(Connection);

        Assert.Equal(query, request.RequestUri?.Query);
    }

    [Fact]
    public void AValueOfAnotherTypeThanTheDescriptionGivesIsAProgrammingError()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> schedule = new(PublicApiStationsOperations.GetSchedule);
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastFileList>> files = new(StationsMediaOperations.GetStationFileList);
        AzuraCastRequestBuilder<AzuraCastNoContent, string> report = new(StationsReportsOperations.GetStationSoundExchangeReport);

        InvalidOperationException integer = Assert.Throws<InvalidOperationException>(() => schedule.With("rows", "5"));
        InvalidOperationException truth = Assert.Throws<InvalidOperationException>(() => files.With("flushCache", 1));
        InvalidOperationException date = Assert.Throws<InvalidOperationException>(() => report.With("start_date", DateTimeOffset.UnixEpoch));

        Assert.Contains("getSchedule", integer.Message, StringComparison.Ordinal);
        Assert.Contains("rows", integer.Message, StringComparison.Ordinal);
        Assert.Contains("flushCache", truth.Message, StringComparison.Ordinal);
        Assert.Contains("start_date", date.Message, StringComparison.Ordinal);
        Assert.Throws<InvalidOperationException>(() => files.With("flushCache", "true"));
        Assert.Throws<InvalidOperationException>(() => schedule.With("rows", value: true));
    }
}
