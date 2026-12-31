using System;
using System.Linq;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The form of every generated summary: one line, one sentence and a full stop, with the rest in the remarks.
/// </summary>
public sealed class SummaryRuleTests
{
    private const string Schemas = """
        Thing:
          type: object
          description: 'A thing of the station. It has a `song_id` and more text'
          properties:
            name: {type: string, description: 'The name of the thing'}
            id: {type: string, description: 'The song hash. It is built from the `class` of the track.'}
            plain: {type: string}
        Mode:
          type: string
          description: 'How the thing plays'
          enum: [fast, slow]
        """;

    private const string Paths = """
        /things/{id}:
          get:
            operationId: getThing
            summary: Reads a thing
            tags: ['Stations: Playlists']
            parameters:
              - {name: id, in: path, required: true, schema: {type: string}}
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Thing'}
        /things:
          get:
            operationId: listThings
            summary: Lists the things. It pages the answer
            tags: ['Public: Miscellaneous']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Mode'}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths, enumTexts: GeneratorHarness.Texts("AzuraCastMode.fast", "AzuraCastMode.slow"));

    [Fact]
    public void AResponseRemarkFollowsADescriptionWithoutAFullStopAsARemark()
    {
        const string RemarkSchemas = """
            Thing:
              type: object
              properties:
                config:
                  type: object
                  description: 'Detailed configuration (if applicable)'
                  x-responseRemark: 'The server sends an empty array when nothing is configured.'
            """;
        const string RemarkPaths = """
            /things:
              get:
                operationId: listThings
                tags: ['Public: Miscellaneous']
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        schema: {$ref: '#/components/schemas/Thing'}
            """;
        GeneratorHarness harness = GeneratorHarness.Run(RemarkSchemas, RemarkPaths);

        Assert.Contains("    /// <summary>\r\n    /// Detailed configuration (if applicable).\r\n    /// </summary>\r\n    /// <remarks>\r\n    /// The server sends an empty array when nothing is configured.\r\n    /// </remarks>\r\n", harness.Source("AzuraCastThing"), StringComparison.Ordinal);
    }

    [Fact]
    public void OnlyTheFirstSentenceIsTheSummaryAndTheOthersGoToTheRemarks()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("/// A thing of the station.\r\n/// </summary>\r\n/// <remarks>\r\n/// It has a <c language=\"text\">song_id</c> and more text.\r\n/// </remarks>\r\n", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AnOperationNamesItsMethodAndItsPathInTheRemarksAndNotInTheSummary()
    {
        string source = Generated.Source("StationsPlaylistsOperations");

        Assert.Contains("    /// Reads a thing.\r\n    /// </summary>\r\n    /// <remarks>\r\n    /// The request is <c language=\"text\">GET /things/{id}</c>.\r\n    /// </remarks>\r\n", source, StringComparison.Ordinal);
    }

    [Fact]
    public void TheClassOfAnAreaIsDescribedByOneSentenceAndItsRemarks()
    {
        string source = Generated.Source("StationsPlaylistsOperations");

        Assert.Contains("/// The request descriptions of the operations of the <c language=\"text\">Stations/Playlists</c> area.\r\n/// </summary>\r\n/// <remarks>\r\n/// Each is data for the HTTP core and builds no request.\r\n/// </remarks>\r\n", source, StringComparison.Ordinal);
    }

    [Fact]
    public async Task NoCommentOfTheGeneratedCodeHoldsAMarkdownBacktickAsync()
    {
        (_, GenerationResult result) = await PatchedDocument.LoadAsync();

        string[] breaches = [.. result.Files.SelectMany(static file => GeneratedComments.LinesOf(file.Content).Where(static line => line.Contains('`', StringComparison.Ordinal)).Select(line => $"{file.RelativePath}: {line}"))];

        Assert.True(breaches.Length is 0, "Comments with a backtick:" + Environment.NewLine + string.Join(Environment.NewLine, breaches));
    }
}
