using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

using AzuraCast.Api;
using AzuraCast.Api.Admin;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.Reports;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// Properties whose type the document gets wrong and a patch in <c language="text">openapi/patches.yml</c> corrects.
/// </summary>
public sealed class PatchedPropertyTypeTests
{
    [Fact]
    public void TheCustomFieldsOfASongAreKeyedByFieldName()
    {
        AzuraCastSong? song = JsonSerializer.Deserialize("""{"id":"a","custom_fields":{"mood":"calm","tempo":null}}""", AzuraCastJsonContext.Default.AzuraCastSong);

        Assert.NotNull(song);
        Assert.Equal("calm", song.CustomFields["mood"]);
        Assert.Null(song.CustomFields["tempo"]);
    }

    [Fact]
    public void ASongWithoutCustomFieldsReadsThePhpEmptyArray()
    {
        AzuraCastSong? song = JsonSerializer.Deserialize("""{"id":"a","custom_fields":[]}""", AzuraCastJsonContext.Default.AzuraCastSong);

        Assert.NotNull(song);
        Assert.Empty(song.CustomFields);
    }

    [Fact]
    public void TheLoadAveragesOfTheCpuAreFractions()
    {
        const string Section = """{"name":"total","usage":"1","idle":"99","io_wait":"0","steal":"0"}""";
        string json = $$"""{"total":{{Section}},"cores":[],"load":[0.42,1.5,2]}""";

        AzuraCastAdminServerStatsCpuStats? stats = JsonSerializer.Deserialize(json, AzuraCastJsonContext.Default.AzuraCastAdminServerStatsCpuStats);

        Assert.NotNull(stats);
        Assert.Equal([0.42, 1.5, 2.0], stats.Load);
    }

    [Fact]
    public void AStationWithoutAStreamHasNoListenAddress()
    {
        JsonNode nowPlaying = JsonNode.Parse(FixtureFiles.Read("nowplaying-1").Body ?? string.Empty)!;
        nowPlaying["station"]!["listen_url"] = null;

        AzuraCastNowPlaying? read = JsonSerializer.Deserialize(nowPlaying.ToJsonString(), AzuraCastJsonContext.Default.AzuraCastNowPlaying);

        Assert.NotNull(read);
        Assert.Null(read.Station.ListenUrl);
    }

    [Fact]
    public void AChartReadsTheNumberThatPhpMakesOfANameOfDigits()
    {
        const string Json = """{"labels":[0,"Main"],"datasets":[{"label":"Listeners","data":[5,3]}],"alt":[{"label":"Listeners","values":[{"label":0,"type":"string","value":"5 Listeners"},{"label":"Main","type":"string","value":"3 Listeners"}]}]}""";

        AzuraCastStationReportChart? chart = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationReportChart);

        Assert.NotNull(chart);
        Assert.Equal(["0", "Main"], chart.Labels);
        Assert.Equal(["0", "Main"], Assert.Single(chart.Alt).Values.Select(static value => value.Label), StringComparer.Ordinal);
    }

    [Fact]
    public void ACountryCodeWithoutANameHasNoCountry()
    {
        AzuraCastStationReportCountryRow? row = JsonSerializer.Deserialize("""{"country_code":"XK","country":null,"listeners":1,"connected_seconds":"60"}""", AzuraCastJsonContext.Default.AzuraCastStationReportCountryRow);

        Assert.NotNull(row);
        Assert.Null(row.Country);
    }

    [Fact]
    public void AMissingOptionalPropertyKeepsItsDefault()
    {
        AzuraCastSong? song = JsonSerializer.Deserialize("""{"id":"a"}""", AzuraCastJsonContext.Default.AzuraCastSong);

        Assert.NotNull(song);
        Assert.Empty(song.CustomFields);
        Assert.Equal(string.Empty, song.Art);
    }

    [Fact]
    public void TheNowPlayingUpdateSendsEveryAnnotationItIsGiven()
    {
        Dictionary<string, string> annotations = new(StringComparer.Ordinal) { ["title"] = "Song", ["artist"] = "Band", ["album"] = "Record" };

        string json = JsonSerializer.Serialize<IReadOnlyDictionary<string, string>>(annotations, StationsOperations.PostStationNowPlayingUpdate.BodyTypeInfo!);

        Assert.Equal("""{"title":"Song","artist":"Band","album":"Record"}""", json);
    }

    [Fact]
    public void ABulkMediaPreviewReadsTheNumberThatPhpMakesOfACustomFieldOfDigits()
    {
        const string Json = """{"field":2024,"current":null,"new":"calm"}""";

        AzuraCastStationBulkMediaChange? change = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationBulkMediaChange);

        Assert.NotNull(change);
        Assert.Equal("2024", change.Field);
    }

    [Fact]
    public void ABulkMediaPreviewReadsTheEmptyArrayOfARowWithoutChangesAsNull()
    {
        const string Json = """{"success":true,"message":"ok","formatted_message":"ok","totalChanges":0,"previewResults":[{"id":4,"title":"Song","artist":"Band","has_changes":false,"changes":[],"error":null}]}""";

        AzuraCastStationBulkMediaPreview? preview = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationBulkMediaPreview);

        AzuraCastStationBulkMediaPreviewRow row = Assert.Single(Assert.IsType<AzuraCastStationBulkMediaPreview>(preview).PreviewResults);
        Assert.False(row.HasChanges);
        Assert.Null(row.Changes);
    }

    [Fact]
    public void ABulkMediaReplyWithoutRowsIsReadAsAStatus()
    {
        const string Json = """{"success":true,"message":"ok","formatted_message":"ok"}""";

        AzuraCastStationBulkMediaPreview? preview = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationBulkMediaPreview);
        AzuraCastStationBulkMediaImport? import = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationBulkMediaImport);

        Assert.NotNull(preview);
        Assert.Empty(preview.PreviewResults);
        Assert.NotNull(import);
        Assert.Empty(import.ImportResults);
    }
}
