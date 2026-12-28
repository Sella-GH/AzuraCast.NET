using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Playlists;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// How an application serialises a model of the library: with <see cref="AzuraCastJson.Options"/> or with a context of its own.
/// </summary>
public sealed class ApplicationSerialisationTests
{
    [Fact]
    public void TheOptionsAreReadOnly()
    {
        JsonSerializerOptions options = AzuraCastJson.Options;

        Assert.True(options.IsReadOnly);
        Assert.Throws<InvalidOperationException>(() => options.Converters.Add(new JsonStringEnumConverter()));
    }

    [Fact]
    public void TheOptionsWriteANowPlayingObjectAsTheLibraryDoes()
    {
        JsonTypeInfo<AzuraCastNowPlaying> info = AzuraCastJson.Options.GetTypeInfo<AzuraCastNowPlaying>();
        AzuraCastNowPlaying read = ReadNowPlaying(info);

        string written = JsonSerializer.Serialize(read, info);

        Assert.Equal(JsonSerializer.Serialize(read, AzuraCastJsonContext.Default.AzuraCastNowPlaying), written);
        Assert.Equal(written, JsonSerializer.Serialize(JsonSerializer.Deserialize(written, info)!, info));
    }

    [Fact]
    public void TheOptionsWriteADateAsUnixSeconds()
    {
        JsonTypeInfo<AzuraCastNowPlaying> info = AzuraCastJson.Options.GetTypeInfo<AzuraCastNowPlaying>();
        AzuraCastNowPlaying read = ReadNowPlaying(info);

        JsonNode? written = JsonNode.Parse(JsonSerializer.Serialize(read, info));

        Assert.Equal(read.NowPlaying?.PlayedAt.ToUnixTimeSeconds(), written?["now_playing"]?["played_at"]?.GetValue<long>());
    }

    [Fact]
    public void TheOptionsReadThePhpEmptyArrayOfADictionary()
    {
        AzuraCastNowPlayingWithLinks? station = JsonSerializer.Deserialize(StationWithoutLinks(), AzuraCastJson.Options.GetTypeInfo<AzuraCastNowPlayingWithLinks>());

        Assert.NotNull(station);
        Assert.Empty(station.Links);
    }

    [Fact]
    public void TheOptionsWriteOnlyThePropertiesOfARequestThatWereSet()
    {
        AzuraCastStationPlaylistCreateRequest request = new() { Name = "Morning" };

        Assert.Equal(RecordedKit.PlaylistBody, JsonSerializer.Serialize(request, AzuraCastJson.Options.GetTypeInfo<AzuraCastStationPlaylistCreateRequest>()));
    }

    [Fact]
    public void TheOptionsKnowNoTypeOfTheApplication()
        => Assert.Throws<NotSupportedException>(static () => AzuraCastJson.Options.GetTypeInfo<ApplicationCacheEntry>());

    [Fact]
    public void AContextOfTheApplicationReadsAndWritesANowPlayingObject()
    {
        AzuraCastNowPlaying read = ReadNowPlaying(ApplicationContext.Default.AzuraCastNowPlaying);

        string written = JsonSerializer.Serialize(read, ApplicationContext.Default.AzuraCastNowPlaying);

        Assert.Equal(JsonSerializer.Serialize(read, AzuraCastJsonContext.Default.AzuraCastNowPlaying), written);
    }

    [Fact]
    public void AContextOfTheApplicationReadsAndWritesThePhpEmptyArrayOfADictionary()
    {
        AzuraCastNowPlayingWithLinks? station = JsonSerializer.Deserialize(StationWithoutLinks(), ApplicationContext.Default.AzuraCastNowPlayingWithLinks);

        Assert.NotNull(station);
        Assert.Empty(station.Links);
        Assert.Equal("{}", JsonNode.Parse(JsonSerializer.Serialize(station, ApplicationContext.Default.AzuraCastNowPlayingWithLinks))?["links"]?.ToJsonString());
    }

    [Fact]
    public void AContextOfTheApplicationWritesARecordOfItsOwnThatHoldsAModel()
    {
        AzuraCastNowPlaying read = ReadNowPlaying(ApplicationContext.Default.AzuraCastNowPlaying);
        ApplicationCacheEntry entry = new() { StoredAt = DateTimeOffset.UnixEpoch, NowPlaying = read };

        ApplicationCacheEntry? again = JsonSerializer.Deserialize(JsonSerializer.Serialize(entry, ApplicationContext.Default.ApplicationCacheEntry), ApplicationContext.Default.ApplicationCacheEntry);

        Assert.Equal(read.NowPlaying?.PlayedAt, again?.NowPlaying.NowPlaying?.PlayedAt);
    }

    [Theory]
    [InlineData(typeof(AzuraCastUnixSecondsConverter))]
    [InlineData(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<>))]
    [InlineData(typeof(AzuraCastPhpEmptyArrayObjectConverter<>))]
    [InlineData(typeof(AzuraCastLenientEnumConverter<>))]
    [InlineData(typeof(AzuraCastLenientEnumListConverter<>))]
    [InlineData(typeof(AzuraCastLenientStringConverter))]
    [InlineData(typeof(AzuraCastLenientStringListConverter))]
    [InlineData(typeof(AzuraCastLenientBooleanConverter))]
    public void AConverterThatTheModelsNameIsPublic(Type converter)
    {
        ArgumentNullException.ThrowIfNull(converter);

        Assert.True(converter.IsPublic);
    }

    private static AzuraCastNowPlaying ReadNowPlaying(JsonTypeInfo<AzuraCastNowPlaying> info)
    {
        AzuraCastNowPlaying? read = JsonSerializer.Deserialize(FixtureFiles.Read("nowplaying-1").Body ?? string.Empty, info);
        Assert.NotNull(read);
        return read;
    }

    private static string StationWithoutLinks()
    {
        JsonNode? stations = JsonNode.Parse(FixtureFiles.Read("dashboard-stations").Body ?? string.Empty);
        JsonNode station = stations?[0] ?? throw new InvalidOperationException("The fixture holds no station.");
        station["links"] = new JsonArray();
        return station.ToJsonString();
    }
}
