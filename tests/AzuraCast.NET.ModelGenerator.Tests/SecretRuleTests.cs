using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rule that the text of a record leaves out passwords, keys and tokens, and that every property which looks like one is decided.
/// </summary>
public sealed class SecretRuleTests
{
    private const string Schemas = """
        Thing:
          type: object
          properties:
            password: {type: string}
            author: {type: string}
            name: {type: string}
            phrase: {type: string, format: password}
        Login:
          type: object
          properties:
            password: {type: string}
            token: {type: string}
        Plain:
          type: object
          properties:
            name: {type: string}
        Holder:
          type: object
          properties:
            credential:
              oneOf:
                - {$ref: '#/components/schemas/Plain'}
                - {type: object, nullable: true, enum: [null]}
        Api_LogType:
          type: object
          properties:
            key: {type: string}
        Keyed:
          type: object
          properties:
            key: {type: string}
        Base:
          type: object
          properties:
            type: {type: string}
            token: {type: string}
            name: {type: string}
          discriminator:
            propertyName: type
            mapping:
              derived: '#/components/schemas/Derived'
        Derived:
          allOf:
            - {$ref: '#/components/schemas/Base'}
            - type: object
              properties:
                secret: {type: string}
                label: {type: string}
        """;

    private static readonly GeneratorHarness Generated = GeneratorHarness.Run(Schemas);

    [Fact]
    public void ASecretIsLeftOutOfTheTextAndEveryOtherPropertyStays()
    {
        string source = Generated.Source("AzuraCastThing");

        Assert.Contains("    private bool PrintMembers(StringBuilder builder)\r\n    {\r\n        builder.Append(CultureInfo.CurrentCulture, $\"Author = {Author}\");\r\n        builder.Append(CultureInfo.CurrentCulture, $\", Name = {Name}\");\r\n        return true;\r\n    }", source, StringComparison.Ordinal);
        Assert.Contains("using System.Globalization;\r\nusing System.Text;", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ARecordOfNothingButSecretsWritesNoMember()
    {
        string source = Generated.Source("AzuraCastLogin");

        Assert.Contains("    private bool PrintMembers(StringBuilder builder)\r\n        => false;\r\n", source, StringComparison.Ordinal);
    }

    [Fact]
    public void ARecordWithoutASecretKeepsTheTextOfTheCompiler()
        => Assert.DoesNotContain("PrintMembers", Generated.Source("AzuraCastPlain"), StringComparison.Ordinal);

    [Fact]
    public void APropertyThatHoldsARecordStaysBecauseTheRecordWritesItsOwnText()
        => Assert.DoesNotContain("PrintMembers", Generated.Source("AzuraCastHolder"), StringComparison.Ordinal);

    [Fact]
    public void AnEntryOfASchemaWinsOverTheEntryOfTheName()
    {
        Assert.DoesNotContain("PrintMembers", Generated.Source("AzuraCastLogType"), StringComparison.Ordinal);
        Assert.Contains("PrintMembers", Generated.Source("AzuraCastKeyed"), StringComparison.Ordinal);
    }

    [Fact]
    public void ABaseRecordLetsItsDerivedRecordsAddTheirMembers()
    {
        string baseSource = Generated.Source("AzuraCastBase");
        string derivedSource = Generated.Source("AzuraCastDerived");

        Assert.Contains("protected virtual bool PrintMembers(StringBuilder builder)", baseSource, StringComparison.Ordinal);
        Assert.Contains("protected override bool PrintMembers(StringBuilder builder)\r\n    {\r\n        ArgumentNullException.ThrowIfNull(builder);\r\n\r\n        if (base.PrintMembers(builder))\r\n            builder.Append(\", \");\r\n\r\n        builder.Append(CultureInfo.CurrentCulture, $\"Label = {Label}\");\r\n        return true;\r\n    }", derivedSource, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("refresh_token: {type: string}", "Account.refresh_token")]
    [InlineData("pin: {type: integer}", "Account.pin")]
    public void AnUndecidedPropertyStopsTheGeneratorAndNamesItsSchema(string property, string named)
    {
        string schemas = "Account:\n  type: object\n  properties:\n    " + property;

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => GeneratorHarness.Run(schemas));

        Assert.Contains(named, exception.Message, StringComparison.Ordinal);
        Assert.Contains("SecretProperties", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnUndecidedPropertyThatIsOnlyWrittenStopsTheGenerator()
    {
        const string Paths = """
            /accounts:
              post:
                operationId: postAccount
                tags: ['Stations: General']
                requestBody:
                  content:
                    application/json:
                      schema: {$ref: '#/components/schemas/Account'}
                responses:
                  '200': {description: ok}
            """;
        const string Written = """
            Account:
              type: object
              properties:
                value: {type: string, writeOnly: true}
                name: {type: string}
            """;

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(static () => GeneratorHarness.Run(Written, Paths));

        Assert.Contains("Account.value", exception.Message, StringComparison.Ordinal);
    }
}
