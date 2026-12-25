using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Media;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The properties that allow several kinds of value, which both frameworks read as a C# 15 union by the kind of the JSON token.
/// </summary>
public sealed class UnionPropertyTests
{
    private const string WaveformJson = """{"data":[0.5,[1,2.5],3]}""";
    private const string MediaFixture = "station-1-media-file";

    [Fact]
    public void ThePeaksOfAWaveformAreReadByTheKindOfTheirJsonToken()
    {
        AzuraCastStationWaveform? waveform = JsonSerializer.Deserialize(WaveformJson, AzuraCastJsonContext.Default.AzuraCastStationWaveform);

        Assert.NotNull(waveform);
        Assert.Equal(3, waveform.Data.Count);
        Assert.Equal(0.5, Assert.IsType<double>(waveform.Data[0].Value));
        Assert.Equal([1.0, 2.5], Assert.IsType<IReadOnlyList<double>>(waveform.Data[1].Value, exactMatch: false));
        Assert.Equal(3.0, Assert.IsType<double>(waveform.Data[2].Value));
    }

    [Fact]
    public void AUnionIsMatchedByItsCaseTypeWithoutADefaultArm()
    {
        AzuraCastStationWaveform? waveform = JsonSerializer.Deserialize(WaveformJson, AzuraCastJsonContext.Default.AzuraCastStationWaveform);

        Assert.NotNull(waveform);
        Assert.Equal(["single 0.5", "channel 2", "single 3"], [.. Describe(waveform.Data)]);
    }

    [SuppressMessage("Style", "IDE0072:Populate switch", Justification = "The switch names every case of the union and takes no discard arm, so a new case is reported where it is missing (2026-12-25).")]
    private static List<string> Describe(IReadOnlyList<AzuraCastDoubleOrDoubleList> peaks)
    {
        List<string> descriptions = [];
        foreach (AzuraCastDoubleOrDoubleList peak in peaks)
        {
            descriptions.Add(peak switch
            {
                double single => $"single {single.ToString(CultureInfo.InvariantCulture)}",
                IReadOnlyList<double> channel => $"channel {channel.Count.ToString(CultureInfo.InvariantCulture)}"
            });
        }

        return descriptions;
    }

    [Fact]
    public void ANullItemOfAListOfUnionsIsAnEmptyUnion()
    {
        AzuraCastStationWaveform? waveform = JsonSerializer.Deserialize("""{"data":[null,1]}""", AzuraCastJsonContext.Default.AzuraCastStationWaveform);

        Assert.NotNull(waveform);
        Assert.Null(waveform.Data[0].Value);
        Assert.Equal(1.0, Assert.IsType<double>(waveform.Data[1].Value));
    }

    [Fact]
    public void ThePlaylistsOfARecordedMediaFileAreReadByTheKindOfTheirJsonToken()
    {
        JsonNode body = JsonNode.Parse(ReadMediaBody())!;
        body["playlists"] = JsonNode.Parse("""[{"id":7,"name":"morning","short_name":"morning","count":2},9]""");

        AzuraCastStationMedia? media = JsonSerializer.Deserialize(body.ToJsonString(), AzuraCastJsonContext.Default.AzuraCastStationMedia);

        Assert.NotNull(media);
        Assert.Equal(2, media.Playlists.Count);
        AzuraCastStationMediaPlaylist playlist = Assert.IsType<AzuraCastStationMediaPlaylist>(media.Playlists[0].Value);
        Assert.Equal(7, playlist.Id);
        Assert.Equal("morning", playlist.Name);
        Assert.Equal(9, Assert.IsType<long>(media.Playlists[1].Value));
    }

    [Fact]
    public void ThePlaylistObjectOfARecordedMediaFileIsTheObjectCase()
    {
        AzuraCastStationMedia? media = JsonSerializer.Deserialize(ReadMediaBody(), AzuraCastJsonContext.Default.AzuraCastStationMedia);

        Assert.NotNull(media);
        Assert.NotEmpty(media.Playlists);
        Assert.IsType<AzuraCastStationMediaPlaylist>(media.Playlists[0].Value);
    }

    [Fact]
    public void AWaveformRequestReadsBackTheCasesThatItWrote()
    {
        IReadOnlyList<double> channel = [1, 2.5];
        AzuraCastStationWaveformCreateRequest request = new() { Data = [0.25, channel], Channels = 2 };
        string json = JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationWaveformCreateRequest);

        AzuraCastStationWaveformCreateRequest? read = JsonSerializer.Deserialize(json, AzuraCastJsonContext.Default.AzuraCastStationWaveformCreateRequestUntracked);

        Assert.Equal("""{"data":[0.25,[1,2.5]],"channels":2}""", json);
        Assert.NotNull(read);
        Assert.Equal(2, read.Data.Count);
        Assert.Equal(0.25, Assert.IsType<double>(read.Data[0].Value));
        Assert.Equal([1.0, 2.5], Assert.IsType<IReadOnlyList<double>>(read.Data[1].Value, exactMatch: false));
    }

    [Fact]
    public void AMediaRequestWritesItsPlaylistsAsObjectsAndNumbers()
    {
        AzuraCastStationMediaPlaylistRequest named = new() { Id = 3, Weight = 2 };
        AzuraCastStationMediaUpdateRequest request = new() { Playlists = [named, 9] };

        Assert.Equal("""{"playlists":[{"id":3,"weight":2},9]}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationMediaUpdateRequest));
    }

    [Fact]
    public void AMediaRequestLeavesTheUnionListOutUntilItIsSet()
    {
        AzuraCastStationMediaUpdateRequest request = new() { Title = "Song" };
        AzuraCastStationMediaUpdateRequest empty = new() { Playlists = [] };
        AzuraCastStationMediaUpdateRequest cleared = new() { Playlists = null };

        Assert.Equal("""{"title":"Song"}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationMediaUpdateRequest));
        Assert.Equal("""{"playlists":[]}""", JsonSerializer.Serialize(empty, AzuraCastJsonContext.AzuraCastStationMediaUpdateRequest));
        Assert.Equal("""{"playlists":null}""", JsonSerializer.Serialize(cleared, AzuraCastJsonContext.AzuraCastStationMediaUpdateRequest));
    }

    [Fact]
    public void AMediaRequestReadsBackTheCasesThatItWrote()
    {
        const string Json = """{"title":"Song","playlists":[{"id":3},9]}""";

        AzuraCastStationMediaUpdateRequest? read = JsonSerializer.Deserialize(Json, AzuraCastJsonContext.Default.AzuraCastStationMediaUpdateRequestUntracked);

        Assert.NotNull(read);
        Assert.NotNull(read.Playlists);
        Assert.Equal(2, read.Playlists.Count);
        Assert.Equal(3, Assert.IsType<AzuraCastStationMediaPlaylistRequest>(read.Playlists[0].Value).Id);
        Assert.Equal(9, Assert.IsType<long>(read.Playlists[1].Value));
    }

    /// <summary>
    /// A synchronous serialisation writes a request record inside a union whole, without the contract modifier of <see cref="AzuraCastJsonContext"/>.
    /// The body that a call sends is written asynchronously and holds only the properties that were set.
    /// AzuraCast reads a weight of null like a missing one, so a request that an application serialises itself changes nothing by it.
    /// The test fails when a later System.Text.Json applies the modifier, so the reference of the generated unions can drop this limit.
    /// </summary>
    [Fact]
    public void ARequestRecordThatIsAUnionCaseIsWrittenWholeBecauseTheTrackingModifierDoesNotReachIt()
    {
        AzuraCastStationMediaPlaylistRequest unnamed = new();
        AzuraCastStationMediaUpdateRequest request = new() { Playlists = [unnamed] };

        Assert.Equal("""{"playlists":[{"id":null,"weight":null}]}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationMediaUpdateRequest));
        Assert.Equal("{}", JsonSerializer.Serialize(unnamed, AzuraCastJsonContext.AzuraCastStationMediaPlaylistRequest));
    }

    private static string ReadMediaBody()
        => FixtureFiles.Read(MediaFixture).Body!;
}
