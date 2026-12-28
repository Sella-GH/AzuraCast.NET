using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules that choose the folder and the namespace of a model.
/// </summary>
public sealed class AreaRuleTests
{
    private const string Paths = """
        /station/things:
          get:
            operationId: getStationThings
            tags: ['Stations: Playlists']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/StationOnly'}
        /station/other:
          get:
            operationId: getStationOther
            tags: ['Stations: Media']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/TwoFolders'}
        /station/other2:
          get:
            operationId: getStationOther2
            tags: ['Stations: Playlists']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/TwoFolders'}
        /public/things:
          get:
            operationId: getPublicThings
            tags: ['Public: Miscellaneous']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/TwoAreas'}
        /admin/things:
          get:
            operationId: getAdminThings
            tags: ['Administration: Users']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/TwoAreas'}
        /station/np:
          get:
            operationId: getStationNowPlaying
            tags: ['Stations: Queue']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Api_NowPlaying_Thing'}
        /station/pod:
          get:
            operationId: getStationPodcast
            tags: ['Public: Stations']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Api_Podcast'}
        """;

    private const string Schemas = """
        StationOnly:
          type: object
          properties: {a: {type: string}}
        TwoFolders:
          type: object
          properties: {a: {type: string}}
        TwoAreas:
          type: object
          properties: {a: {type: string}}
        Api_NowPlaying_Thing:
          type: object
          properties: {a: {type: string}}
        Api_Podcast:
          type: object
          properties: {a: {type: string}}
        Unused:
          type: object
          properties: {a: {type: string}}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths);

    [Fact]
    public void AModelUsedByOneFolderLivesInThatFolderWithItsNamespace()
    {
        Assert.Equal("Stations/Playlists/AzuraCastStationOnly.g.cs", Generated.PathOf("AzuraCastStationOnly"));
        Assert.Contains("namespace AzuraCast.Api.Stations.Playlists;", Generated.Source("AzuraCastStationOnly"), StringComparison.Ordinal);
    }

    [Fact]
    public void AModelUsedByTwoFoldersOfOneAreaLivesInTheNearestCommonFolder()
        => Assert.Equal("Stations/AzuraCastTwoFolders.g.cs", Generated.PathOf("AzuraCastTwoFolders"));

    [Fact]
    public void AModelUsedByMoreThanOneAreaLivesInTheLibraryRoot()
    {
        Assert.Equal("AzuraCastTwoAreas.g.cs", Generated.PathOf("AzuraCastTwoAreas"));
        Assert.Contains("namespace AzuraCast.Api;", Generated.Source("AzuraCastTwoAreas"), StringComparison.Ordinal);
    }

    [Fact]
    public void AModelThatNoOperationUsesLivesInTheLibraryRoot()
        => Assert.Equal("AzuraCastUnused.g.cs", Generated.PathOf("AzuraCastUnused"));

    [Fact]
    public void TheNowPlayingFamilyIsPinnedToThePublicNowPlayingFolder()
        => Assert.Equal("PublicApi/NowPlaying/AzuraCastNowPlayingThing.g.cs", Generated.PathOf("AzuraCastNowPlayingThing"));

    [Fact]
    public void ThePodcastFamilyIsPinnedToTheStationPodcastFolder()
        => Assert.Equal("Stations/Podcasts/AzuraCastPodcast.g.cs", Generated.PathOf("AzuraCastPodcast"));

    [Fact]
    public void AnOperationWhoseTagHasNoFolderStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /x:
              get:
                operationId: x
                tags: ['Unknown']
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("TagFolders", exception.Message, StringComparison.Ordinal);
    }
}
