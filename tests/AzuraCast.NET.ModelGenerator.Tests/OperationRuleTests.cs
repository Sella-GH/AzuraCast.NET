using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules of the request descriptions: what each operation of a document becomes.
/// </summary>
public sealed class OperationRuleTests
{
    private const string Schemas = """
        Api_Status:
          type: object
          required: [success, message, formatted_message]
          properties:
            success: {type: boolean}
            message: {type: string}
            formatted_message: {type: string}
        Thing:
          type: object
          required: [name]
          properties:
            name: {type: string}
        """;

    private const string Paths = """
        /station/{station_id}/things/{id}:
          parameters:
            - {name: station_id, in: path, required: true, schema: {type: string}}
          get:
            operationId: getStationThing
            summary: Reads a thing.
            tags: ['Stations: Playlists']
            parameters:
              - {name: id, in: path, required: true, schema: {type: integer, format: int64}}
              - {name: since, in: query, schema: {type: string, format: date-time}}
              - {name: day, in: query, schema: {type: string, format: date}}
              - {name: flag, in: query, required: true, schema: {type: boolean}}
              - {name: ratio, in: query, schema: {type: number}}
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Thing'}
          put:
            operationId: putStationThing
            tags: ['Stations: Playlists']
            parameters:
              - {name: id, in: path, required: true, schema: {type: integer, format: int64}}
              - {name: station_id, in: path, required: true, schema: {type: integer}}
            requestBody:
              content:
                application/json:
                  schema: {$ref: '#/components/schemas/Thing'}
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Api_Status'}
        /things:
          get:
            operationId: listThings
            tags: ['Public: Miscellaneous']
            security: []
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema:
                      type: array
                      items: {$ref: '#/components/schemas/Thing'}
        /things/names:
          get:
            operationId: getThingNames
            tags: ['Administration: Users']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema:
                      type: object
                      additionalProperties: {type: string}
        /things/export:
          get:
            operationId: exportThings
            tags: ['Stations: Media']
            responses:
              '200':
                description: ok
                content:
                  text/csv:
                    schema: {type: string, format: binary}
        /things/download:
          get:
            operationId: downloadThings
            tags: ['My Account']
            responses:
              '200':
                description: ok
                content:
                  application/octet-stream:
                    schema: {type: string, format: binary}
        /things/clear:
          delete:
            operationId: clearThings
            tags: ['Administration: Users']
            responses:
              '200': {description: ok}
        /things/upload:
          post:
            operationId: uploadThing
            tags: ['Stations: Media']
            requestBody:
              content:
                multipart/form-data:
                  schema:
                    type: object
                    required: [file]
                    properties:
                      file: {type: string, format: binary}
                      note: {type: string}
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Api_Status'}
        /things/annotate:
          post:
            operationId: annotateThing
            tags: ['Stations: Media']
            requestBody:
              content:
                application/json:
                  schema:
                    type: object
                    additionalProperties: {type: string}
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Api_Status'}
        /things/dashboard:
          get:
            operationId: getDashboardStations
            tags: ['Miscellaneous']
            responses:
              '200':
                description: ok
                content:
                  application/json:
                    schema: {$ref: '#/components/schemas/Thing'}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, Paths, "security:\n  - ApiKey: []");

    [Fact]
    public void AnOperationIsDescribedByItsMethodItsPathTemplateAndItsSummary()
    {
        OperationNode operation = Generated.Operation("getStationThing");

        Assert.Equal("GET", operation.Method);
        Assert.Equal("/station/{station_id}/things/{id}", operation.PathTemplate);
        Assert.Equal("GetStationThing", operation.MemberName);
        Assert.Equal("Reads a thing.", operation.Summary);
    }

    [Fact]
    public void PathParametersComeFirstInTheOrderOfTheTemplateThenTheQueryParametersAndEachHasItsKind()
    {
        string parameters = string.Join(' ', Generated.Operation("getStationThing").Parameters.Select(static parameter => $"{parameter.Name}:{parameter.Location}:{parameter.IsRequired}:{parameter.Type}"));

        Assert.Equal("station_id:Path:True:String id:Path:True:Integer since:Query:False:DateTime day:Query:False:Date flag:Query:True:Boolean ratio:Query:False:Number", parameters);
    }

    [Fact]
    public void AParameterOfTheOperationReplacesTheParameterOfThePathItemWithTheSameName()
    {
        ParameterNode station = Generated.Operation("putStationThing").Parameters.Single(static parameter => string.Equals(parameter.Name, "station_id", StringComparison.Ordinal));

        Assert.Equal(ParameterType.Integer, station.Type);
    }

    [Fact]
    public void ADescriptionIsWrittenIntoOneStaticClassPerAreaFolderNamedAfterTheFolder()
    {
        Assert.Contains("internal static class StationsPlaylistsOperations", Generated.Source("StationsPlaylistsOperations"), StringComparison.Ordinal);
        Assert.Equal("Stations/Playlists/StationsPlaylistsOperations.g.cs", Generated.PathOf("StationsPlaylistsOperations"));
        Assert.Equal("Admin/Users/AdminUsersOperations.g.cs", Generated.PathOf("AdminUsersOperations"));
        Assert.Equal("RootOperations.g.cs", Generated.PathOf("RootOperations"));
    }

    [Fact]
    public void ADescriptionIsAMemberNamedAfterTheOperationIdThatHoldsOnlyData()
    {
        string source = Generated.Source("StationsPlaylistsOperations");

        Assert.Contains("public static AzuraCastTypedRequestDescription<AzuraCastNoContent, AzuraCastThing> GetStationThing { get; } = new\r\n    (\r\n", source, StringComparison.Ordinal);
        Assert.Contains("operationId: \"getStationThing\",\r\n        method: HttpMethod.Get,\r\n        pathTemplate: \"/station/{station_id}/things/{id}\",", source, StringComparison.Ordinal);
        Assert.Contains("scope: AzuraCastOperationScope.Station,\r\n        sendsApiKey: true,", source, StringComparison.Ordinal);
        Assert.Contains("""new(name: "since", location: AzuraCastParameterLocation.Query, isRequired: false, type: AzuraCastParameterType.DateTime)""", source, StringComparison.Ordinal);
        Assert.DoesNotContain("HttpClient", source, StringComparison.Ordinal);
        Assert.DoesNotContain("typeof(", source, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("getStationThing", "Station")]
    [InlineData("listThings", "Public")]
    [InlineData("getThingNames", "Admin")]
    [InlineData("downloadThings", "Account")]
    [InlineData("getDashboardStations", "Account")]
    public void TheScopeIsTheScopeOfTheTagOrOfTheListedOperation(string operationId, string expected)
        => Assert.Equal(Enum.Parse<OperationScope>(expected), Generated.Operation(operationId).Scope);

    [Fact]
    public void AnOperationWithAnEmptySecurityListSendsNoKeyAndAnotherInheritsTheSecurityOfTheDocument()
    {
        Assert.False(Generated.Operation("listThings").SendsApiKey);
        Assert.True(Generated.Operation("getStationThing").SendsApiKey);
    }

    [Fact]
    public void WithoutSecurityInTheDocumentNoOperationSendsTheKey()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, Paths);

        Assert.DoesNotContain(harness.Result.Operations, static operation => operation.SendsApiKey);
    }

    [Fact]
    public void ABodyIsNoneJsonWithItsRequestTypeOrMultipartWithItsParts()
    {
        OperationNode json = Generated.Operation("putStationThing");
        OperationNode multipart = Generated.Operation("uploadThing");

        Assert.Equal(BodyKind.None, Generated.Operation("getStationThing").BodyKind);
        Assert.Equal(BodyKind.Json, json.BodyKind);
        Assert.Equal("AzuraCastThingUpdateRequest", json.BodyTypeName);
        Assert.Equal(BodyKind.Multipart, multipart.BodyKind);
        FormPartNode file = new() { Name = "file", IsFile = true, IsRequired = true };
        FormPartNode note = new() { Name = "note", IsFile = false, IsRequired = false };
        Assert.Equal([file, note], multipart.FormParts);
    }

    [Fact]
    public void ABodyOfFreeKeysWithoutANamedPropertyIsSentAsADictionary()
    {
        OperationNode annotate = Generated.Operation("annotateThing");

        Assert.Equal(BodyKind.Json, annotate.BodyKind);
        Assert.Equal("IReadOnlyDictionary<string, string>", annotate.BodyTypeName);
        Assert.Contains("bodyKind: AzuraCastBodyKind.Json,\r\n        formParts: [],\r\n        bodyTypeInfo: AzuraCastJsonContext.Default.IReadOnlyDictionaryStringString,", Generated.Source("StationsMediaOperations"), StringComparison.Ordinal);
    }

    [Fact]
    public void AJsonBodyUsesTheTrackedTypeInfoOfTheRequestType()
    {
        Assert.Contains("bodyKind: AzuraCastBodyKind.Json,\r\n        formParts: [],\r\n        bodyTypeInfo: AzuraCastJsonContext.AzuraCastThingUpdateRequest,", Generated.Source("StationsPlaylistsOperations"), StringComparison.Ordinal);
        Assert.Contains("public static JsonTypeInfo<AzuraCastThingUpdateRequest> AzuraCastThingUpdateRequest\r\n        => GetTrackedTypeInfo<AzuraCastThingUpdateRequest>();", Generated.Context, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("getStationThing", "Json", "AzuraCastThing")]
    [InlineData("putStationThing", "Status", "AzuraCastStatus")]
    [InlineData("listThings", "Json", "IReadOnlyList<AzuraCastThing>")]
    [InlineData("getThingNames", "Json", "IReadOnlyDictionary<string, string>")]
    [InlineData("exportThings", "Text", null)]
    [InlineData("downloadThings", "Binary", null)]
    [InlineData("clearThings", "None", null)]
    public void TheAnswerIsNoneStatusJsonTextOrBinaryAndAJsonAnswerNamesItsType(string operationId, string expected, string? typeName)
    {
        OperationNode operation = Generated.Operation(operationId);

        Assert.Equal(Enum.Parse<ResponseKind>(expected), operation.ResponseKind);
        Assert.Equal(typeName, operation.ResponseTypeName);
    }

    [Fact]
    public void ACollectionAnswerIsRegisteredInTheContextUnderANameThatTheDescriptionUses()
    {
        Assert.Contains("""[JsonSerializable(typeof(IReadOnlyList<AzuraCastThing>), TypeInfoPropertyName = "IReadOnlyListAzuraCastThing")]""", Generated.Context, StringComparison.Ordinal);
        Assert.Contains("AzuraCastJsonContext.Default.IReadOnlyListAzuraCastThing", Generated.Source("PublicApiOperations"), StringComparison.Ordinal);
        Assert.Contains("TypeInfoPropertyName = \"IReadOnlyDictionaryStringString\"", Generated.Context, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("AzuraCastStation", "AzuraCastStation")]
    [InlineData("IReadOnlyList<AzuraCastStation>", "IReadOnlyListAzuraCastStation")]
    [InlineData("IReadOnlyDictionary<string, JsonElement>", "IReadOnlyDictionaryStringJsonElement")]
    [InlineData("IReadOnlyDictionary<string, long>", "IReadOnlyDictionaryStringInt64")]
    [InlineData("IReadOnlyDictionary<string, long?>", "IReadOnlyDictionaryStringNullableInt64")]
    [InlineData("IReadOnlyList<IReadOnlyList<bool>>", "IReadOnlyListIReadOnlyListBoolean")]
    public void TheTypeInfoNameOfATypeJoinsItsWordsAndMarksANullableOne(string typeName, string expected)
        => Assert.Equal(expected, ContextEmitter.TypeInfoName(typeName));

    [Fact]
    public void EveryOperationIsDescribedExactlyOnceAndATaglessOneStopsTheGenerator()
    {
        Assert.Equal(["annotateThing", "clearThings", "downloadThings", "exportThings", "getDashboardStations", "getStationThing", "getThingNames", "listThings", "putStationThing", "uploadThing"], [.. Generated.Result.Operations.Select(static operation => operation.OperationId).Order(StringComparer.Ordinal)]);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /a:
              get:
                operationId: getA
                responses:
                  '200': {description: ok}
            """));
        Assert.Contains("GET /a", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnOperationIdThatTwoOperationsShareStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /a:
              get:
                operationId: getA
                tags: ['Stations: Media']
                responses:
                  '200': {description: ok}
            /b:
              get:
                operationId: getA
                tags: ['Stations: Media']
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("getA", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ATagWithoutAScopeStopsTheGeneratorAndTheMiscellaneousTagNeedsAListedOperation()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /a:
              get:
                operationId: getUnlistedMiscellaneous
                tags: ['Miscellaneous']
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("Miscellaneous", exception.Message, StringComparison.Ordinal);
        Assert.Contains("getUnlistedMiscellaneous", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ACorrectlyTypedDocumentHasNoDefect()
        => Assert.Empty(Generated.Result.Defects);

    [Fact]
    public void AGetThatIsTypedOnlyAsTheStatusIsADefect()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /a:
              get:
                operationId: getA
                tags: ['Stations: Media']
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        schema: {$ref: '#/components/schemas/Api_Status'}
            """);

        Assert.Single(harness.Result.Defects, static defect => defect.StartsWith("getA (GET /a): a GET is typed only as Api_Status", StringComparison.Ordinal));
        Assert.Contains("Operations that a request description cannot type correctly (must be empty)", harness.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void AWriteWithoutABodyIsADefectUnlessTheRulesListItWithEvidence()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /a:
              put:
                operationId: putUnlisted
                tags: ['Stations: Media']
                responses:
                  '200': {description: ok}
            /b:
              put:
                operationId: putTogglePlaylist
                tags: ['Stations: Playlists']
                responses:
                  '200': {description: ok}
            """);

        Assert.Single(harness.Result.Defects, static defect => defect.StartsWith("putUnlisted (PUT /a): a write without a body", StringComparison.Ordinal));
        Assert.DoesNotContain(harness.Result.Defects, static defect => defect.Contains("putTogglePlaylist", StringComparison.Ordinal));
    }

    [Fact]
    public void AnEntryOfTheListOfWritesWithoutABodyThatNoLongerFitsIsADefect()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /a:
              get:
                operationId: putTogglePlaylist
                tags: ['Stations: Playlists']
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        schema: {$ref: '#/components/schemas/Thing'}
            """);

        Assert.Single(harness.Result.Defects, static defect => defect.Contains("Remove the entry", StringComparison.Ordinal));
    }

    [Fact]
    public void ASegmentOfThePathWithoutAPathParameterStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /a/{id}:
              get:
                operationId: getA
                tags: ['Stations: Media']
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("/a/{id}", exception.Message, StringComparison.Ordinal);
        Assert.Contains("segment {id}", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void APathParameterThatIsNotInTheTemplateStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /a:
              get:
                operationId: getA
                tags: ['Stations: Media']
                parameters:
                  - {name: id, in: path, required: true, schema: {type: string}}
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("/a ", exception.Message, StringComparison.Ordinal);
        Assert.Contains("parameter id", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ABodyOfAMethodWithoutARequestTypeIsADefect()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /a:
              delete:
                operationId: deleteWithBody
                tags: ['Stations: Media']
                requestBody:
                  content:
                    application/json:
                      schema: {$ref: '#/components/schemas/Thing'}
                responses:
                  '200': {description: ok}
            """);

        Assert.Single(harness.Result.Defects, static defect => defect.Contains("DELETE has no request type", StringComparison.Ordinal));
    }

    [Fact]
    public void ARunWritesTheSameDescriptionsTwice()
    {
        GeneratorHarness again = GeneratorHarness.Run(Schemas, Paths, "security:\n  - ApiKey: []");

        Assert.Equal(Generated.Source("StationsPlaylistsOperations"), again.Source("StationsPlaylistsOperations"));
        Assert.Contains("\r\n", Generated.Source("StationsPlaylistsOperations"), StringComparison.Ordinal);
    }

    [Fact]
    public void EveryParameterNameBecomesOneConstantInOrderOfTheName()
    {
        string source = Generated.Source("AzuraCastParameterNames");

        Assert.Contains("internal static class AzuraCastParameterNames", source, StringComparison.Ordinal);
        Assert.Contains("""internal const string StationId = "station_id";""", source, StringComparison.Ordinal);
        Assert.Contains("""internal const string File = "file";""", source, StringComparison.Ordinal);
        Assert.Equal(1, source.Split("internal const string Id = ", StringSplitOptions.None).Length - 1);
        Assert.True(source.IndexOf("string Day =", StringComparison.Ordinal) < source.IndexOf("string Flag =", StringComparison.Ordinal));
        Assert.True(source.IndexOf("string Flag =", StringComparison.Ordinal) < source.IndexOf("string StationId =", StringComparison.Ordinal));
    }

    private const string RedirectPaths = """
        /things/{id}/art:
          get:
            operationId: getThingArt
            tags: ['Public: Miscellaneous']
            parameters:
              - {name: id, in: path, required: true, schema: {type: string}}
            responses:
              '302': {description: redirect}
              '404': {description: not found}
        """;

    private static Dictionary<string, string> RedirectsOf(params string[] operationIds)
    {
        Dictionary<string, string> redirects = [with(StringComparer.Ordinal)];
        foreach (string operationId in operationIds)
        {
            redirects[operationId] = "Action.php:1 redirects";
        }

        return redirects;
    }

    [Fact]
    public void AMultipartBodyWhosePartsStandInAnAllOfIsADefect()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /a:
              post:
                operationId: uploadA
                tags: ['Stations: Media']
                requestBody:
                  content:
                    multipart/form-data:
                      schema:
                        allOf:
                          - type: object
                            properties:
                              file: {type: string, format: binary}
                responses:
                  '200': {description: ok}
            """);

        Assert.Single(harness.Result.Defects, static defect => defect.Contains("the parts of the multipart/form-data body stand in an allOf", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("{type: array, items: {type: integer, nullable: true}}", "IReadOnlyList<long?>", "IReadOnlyList<long?>", "IReadOnlyListNullableInt64")]
    [InlineData("{type: object, additionalProperties: {type: string, nullable: true}}", "IReadOnlyDictionary<string, string?>", "IReadOnlyDictionary<string, string>", "IReadOnlyDictionaryStringString")]
    [InlineData("{type: array, items: {type: array, nullable: true, items: {type: integer}}}", "IReadOnlyList<IReadOnlyList<long>?>", "IReadOnlyList<IReadOnlyList<long>>", "IReadOnlyListIReadOnlyListInt64")]
    public void AnAnswerThatIsACollectionKeepsTheItemsThatCanBeNullAndIsRegisteredWithoutTheMarkOfAReferenceType(string schema, string expected, string registered, string property)
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, $$"""
            /a:
              get:
                operationId: getA
                tags: ['Stations: Media']
                responses:
                  '200':
                    description: ok
                    content:
                      application/json:
                        schema: {{schema}}
            """);

        Assert.Equal(expected, harness.Operation("getA").ResponseTypeName);
        Assert.Contains($"""typeof({registered}), TypeInfoPropertyName = "{property}")""", harness.Context, StringComparison.Ordinal);
        Assert.Contains($"responseTypeInfo: AzuraCastJsonContext.Default.{property}\r\n", harness.Source("StationsMediaOperations"), StringComparison.Ordinal);
    }

    [Fact]
    public void AListedRedirectIsDescribedAsABinaryAnswerAndLeavesTheDefects()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, RedirectPaths, redirectsToBinary: RedirectsOf("getThingArt"));

        Assert.Equal(ResponseKind.Binary, harness.Operation("getThingArt").ResponseKind);
        Assert.Empty(harness.Result.Defects);
        Assert.Contains("getThingArt: Action.php:1 redirects", harness.Result.Report.Render(), StringComparison.Ordinal);
        Assert.Contains("responseKind: AzuraCastResponseKind.Binary", harness.Source("PublicApiOperations"), StringComparison.Ordinal);
    }

    [Fact]
    public void AnUnlistedRedirectWithoutA2xxAnswerIsADefect()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, RedirectPaths);

        Assert.Single(harness.Result.Defects, static defect => defect.StartsWith("getThingArt (GET /things/{id}/art): the operation documents no 2xx answer", StringComparison.Ordinal));
    }

    [Fact]
    public void ARedirectEntryForAnOperationThatDoesNotExistStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, RedirectPaths, redirectsToBinary: RedirectsOf("getThingArt", "getGone")));

        Assert.Contains("getGone", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("getThingArt", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ARedirectEntryForAnOperationThatDocumentsA2xxAnswerStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, Paths, "security:\n  - ApiKey: []", RedirectsOf("listThings")));

        Assert.Contains("listThings", exception.Message, StringComparison.Ordinal);
        Assert.Contains("GeneratorRules.RedirectsToBinary", exception.Message, StringComparison.Ordinal);
        Assert.Contains("200", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TwoOperationsOfOneAreaThatGiveOneMemberNameStopTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("{}", """
            /a:
              get:
                operationId: getThing
                tags: ['Stations: General']
                responses:
                  '200': {description: ok}
            /b:
              get:
                operationId: GetThing
                tags: ['Stations: General']
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("GetThing", exception.Message, StringComparison.Ordinal);
        Assert.Contains("getThing", exception.Message, StringComparison.Ordinal);
    }

    private static GeneratorHarness RunGet(string schema = "{type: string}", string pathParameters = "[]", string answer = "{}")
    {
        return GeneratorHarness.Run(Schemas, $$"""
            /a:
              parameters: {{pathParameters}}
              get:
                operationId: getA
                tags: ['Stations: Media']
                parameters: [{name: q, in: query, schema: {{schema}}}]
                responses:
                  '200':
                    description: ok
                    content: {{answer}}
            """);
    }

    [Theory]
    [InlineData("[]", "[{name: q, in: query, schema: {type: string}}, {name: q, in: query, schema: {type: integer}}]")]
    [InlineData("[{name: q, in: query, schema: {type: string}}, {name: q, in: query, schema: {type: integer}}]", "[]")]
    public void AParameterThatOneListDeclaresTwiceStopsTheGenerator(string pathParameters, string operationParameters)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(Schemas, $$"""
            /a:
              parameters: {{pathParameters}}
              get:
                operationId: getA
                tags: ['Stations: Media']
                parameters: {{operationParameters}}
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("getA (GET /a)", exception.Message, StringComparison.Ordinal);
        Assert.Contains("parameter q in Query", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{type: array, items: {type: string}}")]
    [InlineData("{type: object, properties: {a: {type: string}}}")]
    [InlineData("{$ref: '#/components/schemas/Thing'}")]
    [InlineData("{items: {type: string}}")]
    [InlineData("{oneOf: [{type: array, items: {type: integer}}, {type: string}]}")]
    public void AParameterThatIsAnArrayOrAnObjectStopsTheGenerator(string schema)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => RunGet(schema));

        Assert.Contains("getA (GET /a)", exception.Message, StringComparison.Ordinal);
        Assert.Contains("parameter q", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("{type: string, nullable: true}", "String")]
    [InlineData("{type: integer, nullable: true}", "Integer")]
    [InlineData("{anyOf: [{type: integer}, {type: string}]}", "String")]
    [InlineData("{oneOf: [{type: boolean}, {type: string}]}", "String")]
    [InlineData("{allOf: [{type: integer, minimum: 1}]}", "Integer")]
    public void AParameterTakesTheKindOfItsSchemaAndIsATextWhenATextIsOneOfSeveral(string schema, string expected)
        => Assert.Equal(Enum.Parse<ParameterType>(expected), RunGet(schema).Operation("getA").Parameters.Single().Type);

    [Fact]
    public void AParameterOfSeveralKindsWithoutATextStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => RunGet("{oneOf: [{type: integer}, {type: boolean}]}"));

        Assert.Contains("getA (GET /a)", exception.Message, StringComparison.Ordinal);
        Assert.Contains("parameter q", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AMultipartPartThatIsAListOfFilesStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /a:
              post:
                operationId: uploadA
                tags: ['Stations: Media']
                requestBody:
                  content:
                    multipart/form-data:
                      schema:
                        type: object
                        properties:
                          files: {type: array, items: {type: string, format: binary}}
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("uploadA (POST /a)", exception.Message, StringComparison.Ordinal);
        Assert.Contains("part files", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AJsonAnswerWithoutASchemaIsADefect()
    {
        GeneratorHarness harness = RunGet(answer: "{application/json: {}}");

        Assert.Single(harness.Result.Defects, static defect => defect.StartsWith("getA (GET /a): the answer 200 is application/json without a schema", StringComparison.Ordinal));
        Assert.Equal(ResponseKind.None, harness.Operation("getA").ResponseKind);
    }

    [Theory]
    [InlineData("{type: object, properties: {name: {type: string}}}")]
    [InlineData("{type: array, items: {type: object, properties: {name: {type: string}}}}")]
    [InlineData("{type: array, items: {type: string, enum: [fast, slow]}}")]
    [InlineData("{type: object, additionalProperties: {type: object, properties: {name: {type: string}}}}")]
    public void AnAnswerThatHoldsAnInlineObjectOrEnumStopsTheGenerator(string schema)
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => RunGet(answer: $"{{application/json: {{schema: {schema}}}}}"));

        Assert.Contains("getA", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnInlineObjectInTheAnswerOfAnErrorNeedsNoName()
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, """
            /a:
              get:
                operationId: getA
                tags: ['Stations: Media']
                responses:
                  '200': {description: ok}
                  '404':
                    description: missing
                    content:
                      application/json:
                        schema: {type: object, properties: {code: {type: integer}}}
            """);

        Assert.Equal(ResponseKind.None, harness.Operation("getA").ResponseKind);
    }

    [Theory]
    [InlineData("{application/json: {}}", "the body is application/json without a schema")]
    [InlineData("{multipart/form-data: {}}", "the body is multipart/form-data without a schema")]
    [InlineData("{text/csv: {}}", "the body is text/csv, which a description does not hold")]
    public void ABodyThatADescriptionCannotHoldIsADefect(string content, string expected)
    {
        GeneratorHarness harness = GeneratorHarness.Run(Schemas, $$"""
            /a:
              post:
                operationId: postA
                tags: ['Stations: Media']
                requestBody:
                  content: {{content}}
                responses:
                  '200': {description: ok}
            """);

        Assert.Single(harness.Result.Defects, defect => defect.Contains(expected, StringComparison.Ordinal));
    }

    [Fact]
    public void ARequestMapOfInlineObjectsStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Schemas, """
            /a:
              post:
                operationId: postA
                tags: ['Stations: Media']
                requestBody:
                  content:
                    application/json:
                      schema: {type: object, additionalProperties: {type: object, properties: {name: {type: string}}}}
                responses:
                  '200': {description: ok}
            """));

        Assert.Contains("postA", exception.Message, StringComparison.Ordinal);
    }
}
