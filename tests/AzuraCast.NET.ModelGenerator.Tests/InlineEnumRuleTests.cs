using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rules of the enums that a property lists inline.
/// </summary>
public sealed class InlineEnumRuleTests
{
    [Fact]
    public void AnInlineIntegerEnumTakesItsMemberNamesFromTheListedRule()
    {
        const string Schemas = """
            AuditLog:
              type: object
              properties:
                operation: {type: integer, enum: [0, 1, 2]}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts("AzuraCastAuditLogOperation", "AzuraCastAuditLogOperation.0", "AzuraCastAuditLogOperation.1", "AzuraCastAuditLogOperation.2"));

        string source = harness.Source("AzuraCastAuditLogOperation");

        Assert.Contains("Insert = 0,", source, StringComparison.Ordinal);
        Assert.Contains("Update = 1,", source, StringComparison.Ordinal);
        Assert.Contains("Delete = 2", source, StringComparison.Ordinal);
        Assert.Contains("[JsonConverter(typeof(JsonNumberEnumConverter<AzuraCastAuditLogOperation>))]", source, StringComparison.Ordinal);
        Assert.Contains("AuditLog.operation -> AzuraCastAuditLogOperation", harness.Result.Report.Render(), StringComparison.Ordinal);
    }

    [Fact]
    public void AnInlineIntegerEnumWithoutListedNamesStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                level: {type: integer, enum: [1, 2]}
            """));

        Assert.Contains("Thing.level", exception.Message, StringComparison.Ordinal);
        Assert.Contains("GeneratorRules.IntegerEnumMemberNames", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnInlineIntegerEnumWhoseListedNamesDoNotFitItsValuesStopsTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            AuditLog:
              type: object
              properties:
                operation: {type: integer, enum: [0, 1]}
            """));

        Assert.Contains("AuditLog.operation", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnInlineStringEnumIsNamedAfterItsOwnerAndPropertyAndKeepsTheWireNames()
    {
        const string Schemas = """
            Thing:
              type: object
              properties:
                mode: {type: string, enum: [fast, slow-down]}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts("AzuraCastThingMode", "AzuraCastThingMode.fast", "AzuraCastThingMode.slow-down"));

        string source = harness.Source("AzuraCastThingMode");

        Assert.Contains("[JsonStringEnumMemberName(\"slow-down\")]\r\n    SlowDown", source, StringComparison.Ordinal);
    }

    [Fact]
    public void TwoValuesThatGiveOneMemberNameStopTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                mode: {type: string, enum: [slow-down, slow_down]}
            """));

        Assert.Contains("AzuraCastThingMode", exception.Message, StringComparison.Ordinal);
        Assert.Contains("SlowDown", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TwoEnumsWithOneNameAndOtherValuesStopTheGenerator()
    {
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run("""
            Thing:
              type: object
              properties:
                backend:
                  type: object
                  properties:
                    type: {type: string, enum: [liquidsoap, none]}
                frontend:
                  type: object
                  properties:
                    type: {type: string, enum: [icecast, shoutcast]}
            """));

        Assert.Contains("AzuraCastThingType", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Thing.frontend.type", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TwoEnumsWithOneNameAndTheSameValuesShareTheType()
    {
        const string Schemas = """
            Thing:
              type: object
              properties:
                backend:
                  type: object
                  properties:
                    type: {type: string, enum: [on, off]}
                frontend:
                  type: object
                  properties:
                    type: {type: string, enum: [on, off]}
            """;

        GeneratorHarness harness = GeneratorHarness.Run(Schemas, enumTexts: GeneratorHarness.Texts("AzuraCastThingType", "AzuraCastThingType.on", "AzuraCastThingType.off"));

        Assert.True(harness.HasType("AzuraCastThingType"));
    }

    [Fact]
    public void ANullAmongTheValuesMakesTheTypeNullableAndIsNoMember()
    {
        const string Schemas = """
            Mode: {type: string, nullable: true, enum: [fast, slow, null]}
            Thing:
              type: object
              required: [inline, shared]
              properties:
                inline: {type: string, nullable: true, enum: [a, b, null]}
                shared: {$ref: '#/components/schemas/Mode'}
            """;

        GeneratorHarness harness = GeneratorHarness.Run
        (
            Schemas,
            enumTexts: GeneratorHarness.Texts("AzuraCastThingInline", "AzuraCastThingInline.a", "AzuraCastThingInline.b", "AzuraCastMode", "AzuraCastMode.fast", "AzuraCastMode.slow")
        );

        string source = harness.Source("AzuraCastThing");

        Assert.Contains("public AzuraCastThingInline? Inline", source, StringComparison.Ordinal);
        Assert.Contains("public AzuraCastMode? Shared", source, StringComparison.Ordinal);
    }
}
