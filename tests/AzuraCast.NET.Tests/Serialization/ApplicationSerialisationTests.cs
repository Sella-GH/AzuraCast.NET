using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;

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
    public void TheOptionsReadThePhpEmptyArrayOfADictionary()
    {
        JsonNode station = JsonNode.Parse(FixtureFiles.Read("dashboard-stations").Body ?? string.Empty)?[0] ?? throw new InvalidOperationException("The fixture holds no station.");
        station["links"] = new JsonArray();

        AzuraCastNowPlayingWithLinks? read = JsonSerializer.Deserialize(station.ToJsonString(), AzuraCastJson.Options.GetTypeInfo<AzuraCastNowPlayingWithLinks>());

        Assert.NotNull(read);
        Assert.Empty(read.Links);
    }

    [Fact]
    public void AContextOfTheApplicationWritesARecordOfItsOwnThatHoldsAModel()
    {
        AzuraCastNowPlaying read = ReadNowPlaying(ApplicationContext.Default.AzuraCastNowPlaying);
        ApplicationCacheEntry entry = new() { StoredAt = DateTimeOffset.UnixEpoch, NowPlaying = read };

        ApplicationCacheEntry? again = JsonSerializer.Deserialize(JsonSerializer.Serialize(entry, ApplicationContext.Default.ApplicationCacheEntry), ApplicationContext.Default.ApplicationCacheEntry);

        Assert.Equal(read.NowPlaying?.PlayedAt, again?.NowPlaying.NowPlaying?.PlayedAt);
    }

    private static AzuraCastNowPlaying ReadNowPlaying(JsonTypeInfo<AzuraCastNowPlaying> info)
    {
        AzuraCastNowPlaying? read = JsonSerializer.Deserialize(FixtureFiles.Read("nowplaying-1").Body ?? string.Empty, info);
        Assert.NotNull(read);
        return read;
    }
}
