using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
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
    public void AnOptionalParameterThatIsNullIsLeftOut()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationScheduleEntry>> builder = new(PublicApiStationsOperations.GetSchedule);

        long? none = null;

        using HttpRequestMessage request = builder.With("station_id", 1).With("rows", 5).With("rows", none).Build(Connection);

        Assert.Empty(request.RequestUri?.Query ?? string.Empty);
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
    public void ABodyNeedsAJsonDescriptionAndAJsonDescriptionNeedsABody()
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> none = new(PublicApiOperations.GetStatus);
        AzuraCastRequestBuilder<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> json = new(StationsPlaylistsOperations.AddPlaylist);

        Assert.Throws<InvalidOperationException>(() => none.WithBody(new AzuraCastNoContent()));
        Assert.Throws<InvalidOperationException>(() => json.With("station_id", 1).Build(Connection));
    }

    [Fact]
    public async Task AFilePartWithoutAMediaTypeGetsOneFromItsNameAsync()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(StationsMediaOperations.PostUploadFile);
        await using MemoryStream file = new([1, 2, 3]);

        using HttpRequestMessage request = builder.With("station_id", 1).WithFile("file", file, "song.mp3", mediaType: null).Build(Connection);
        string text = await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Contains($"Content-Type: {RecordedKit.AudioType}", text, StringComparison.Ordinal);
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
    public async Task ATextPartThatIsSetToNullAgainIsLeftOutAsync()
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastPlaylistConfigurationImportResult> builder = new(StationsPlaylistsOperations.PostStationPlaylistsImportConfig);

        using HttpRequestMessage request = builder.With("station_id", 1).WithText("name_prefix", "Imported ").WithText("name_prefix", value: null).Build(Connection);
        string text = await request.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.DoesNotContain("name_prefix", text, StringComparison.Ordinal);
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
