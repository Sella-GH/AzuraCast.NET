using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules that give a property a converter for the quirks of PHP: an empty object written as an array, a list that <c language="text">explode</c> builds, a value or a setting stored as a client sent it, and a text that is the key of an array.
/// </summary>
public sealed class ConverterRuleTests
{
    private const string Schemas = """
        Mode:
          type: string
          enum: [fast, slow]
        Settings:
          type: object
          properties:
            volume: {type: integer}
        Holder:
          type: object
          properties:
            config: {$ref: '#/components/schemas/Settings'}
            backend_options:
              type: array
              items: {$ref: '#/components/schemas/Mode'}
        ModeList:
          type: object
          properties:
            backend_options:
              type: array
              items: {$ref: '#/components/schemas/Mode'}
        TriggerList:
          type: object
          properties:
            triggers:
              type: array
              items: {$ref: '#/components/schemas/Mode'}
        Plain:
          type: object
          properties:
            created_at: {type: string, format: date-time}
            config: {type: string}
            backend_options:
              type: array
              items: {type: string}
            other:
              type: array
              items: {$ref: '#/components/schemas/Mode'}
        StationWebhookConfig_Chat:
          type: object
          properties:
            chat_id: {type: string, nullable: true}
            silent: {type: boolean, nullable: true}
            rate_limit: {nullable: true}
        Api_Station_Report_Chart:
          type: object
          required: [labels, names]
          properties:
            labels:
              type: array
              items: {type: string}
            names:
              type: array
              items: {type: string}
        Api_Station_Report_AltValue:
          type: object
          required: [label, value]
          properties:
            label: {type: string}
            value: {type: string}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts("AzuraCastMode", "AzuraCastMode.fast", "AzuraCastMode.slow"));

    [Fact]
    public void ARecordPropertyNamedConfigReadsAnEmptyArrayAsNull()
    {
        string source = Generated.Source("AzuraCastHolder");

        Assert.Contains("[JsonConverter(typeof(AzuraCastPhpEmptyArrayObjectConverter<AzuraCastSettings>))]\r\n    public AzuraCastSettings? Config { get; init; }", source, StringComparison.Ordinal);
    }

    [Fact]
    public void AListOfEnumValuesNamedBackendOptionsSkipsUnknownEntries()
    {
        string source = Generated.Source("AzuraCastHolder");

        Assert.Contains("[JsonConverter(typeof(AzuraCastLenientEnumListConverter<AzuraCastMode>))]", source, StringComparison.Ordinal);
        Assert.Contains("using AzuraCast.Api.Serialization;", source, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("AzuraCastModeList")]
    [InlineData("AzuraCastTriggerList")]
    public void AFileWhoseOnlyConverterIsTheLenientListImportsItsNamespace(string typeName)
    {
        string source = Generated.Source(typeName);

        Assert.Contains("[JsonConverter(typeof(AzuraCastLenientEnumListConverter<AzuraCastMode>))]", source, StringComparison.Ordinal);
        Assert.Contains("using AzuraCast.Api.Serialization;", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ATextAndASwitchOfAWebhookConfigurationReadTheFormInWhichTheyWereSaved()
    {
        string source = Generated.Source("AzuraCastStationWebhookConfigChat");

        Assert.Contains("[JsonConverter(typeof(AzuraCastLenientStringConverter))]\r\n    public string? ChatId { get; init; }", source, StringComparison.Ordinal);
        Assert.Contains("[JsonConverter(typeof(AzuraCastLenientBooleanConverter))]\r\n    public bool? Silent { get; init; }", source, StringComparison.Ordinal);
        Assert.Contains("    /// </summary>\r\n    public JsonElement? RateLimit { get; init; }", source, StringComparison.Ordinal);
        Assert.Contains("using AzuraCast.Api.Serialization;", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ATextThatIsTheKeyOfAPhpArrayAlsoReadsANumber()
    {
        string value = Generated.Source("AzuraCastStationReportAltValue");

        Assert.Contains("[JsonConverter(typeof(AzuraCastLenientStringConverter))]\r\n    public required string Label { get; init; }", value, StringComparison.Ordinal);
        Assert.Contains("    /// </summary>\r\n    public required string Value { get; init; }", value, StringComparison.Ordinal);
    }

    [Fact]
    public void AListOfTheKeysOfAPhpArrayAlsoReadsNumbers()
    {
        string chart = Generated.Source("AzuraCastStationReportChart");

        Assert.Contains("[JsonConverter(typeof(AzuraCastLenientStringListConverter))]\r\n    public required IReadOnlyList<string> Labels { get; init; }", chart, StringComparison.Ordinal);
        Assert.Contains("    /// </summary>\r\n    public required IReadOnlyList<string> Names { get; init; }", chart, StringComparison.Ordinal);
        Assert.Contains("using AzuraCast.Api.Serialization;", chart, StringComparison.Ordinal);
    }

    [Fact]
    public void ASettingThatTheServerStoresWithoutACheckReadsAnUnknownValueInAnAnswerOnly()
    {
        GeneratorHarness harness = GeneratorHarness.Run
        (
            """
                Mode: {type: string, enum: [fast, slow]}
                StationBackendConfiguration:
                  type: object
                  properties:
                    crossfade_type: {allOf: [{$ref: '#/components/schemas/Mode'}]}
                    performance_mode: {$ref: '#/components/schemas/Mode'}
            """,
            """
                /settings:
                  put:
                    operationId: putSettings
                    tags: ['Stations: General']
                    requestBody:
                      content:
                        application/json:
                          schema: {$ref: '#/components/schemas/StationBackendConfiguration'}
                    responses:
                      '200':
                        description: ok
                        content:
                          application/json:
                            schema: {$ref: '#/components/schemas/StationBackendConfiguration'}
            """,
            enumTexts: GeneratorHarness.Texts("AzuraCastMode", "AzuraCastMode.fast", "AzuraCastMode.slow")
        );

        string answer = harness.Source("AzuraCastStationBackendConfiguration");
        Assert.Contains("[JsonConverter(typeof(AzuraCastLenientEnumConverter<AzuraCastMode>))]\r\n    public AzuraCastMode CrossfadeType { get; init; }", answer, StringComparison.Ordinal);
        Assert.Contains("    /// </summary>\r\n    public AzuraCastMode PerformanceMode { get; init; }", answer, StringComparison.Ordinal);
        Assert.Contains("using AzuraCast.Api.Serialization;", answer, StringComparison.Ordinal);
        Assert.DoesNotContain("JsonConverter", harness.Source("AzuraCastStationBackendConfigurationUpdateRequest"), StringComparison.Ordinal);
    }

    [Fact]
    public void ThePropertiesOfOtherTypesOrNamesGetNoConverter()
    {
        string source = Generated.Source("AzuraCastPlain");

        Assert.DoesNotContain("JsonConverter", source, StringComparison.Ordinal);
    }
}
