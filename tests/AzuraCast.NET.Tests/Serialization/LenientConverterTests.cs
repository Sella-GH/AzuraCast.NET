using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientConverterTests
{
    private static StoredSettingsHolder? Read(string json)
        => JsonSerializer.Deserialize(json, ConverterSampleContext.Default.StoredSettingsHolder);

    [Theory]
    [InlineData("\"@channel\"", "@channel")]
    [InlineData("\"\"", "")]
    [InlineData("-1001234567890123456789", "-1001234567890123456789")]
    [InlineData("1.50", "1.50")]
    [InlineData("null", null)]
    public void ReadsATextAndTheDigitsOfANumber(string value, string? expected)
        => Assert.Equal(expected, Read($$"""{"chat_id":{{value}}}""")?.ChatId);

    [Fact]
    public void ReadsAListOfTextsAndNumbers()
        => Assert.Equal(["Main", "0", "1.50", string.Empty], Read("""{"labels":["Main",0,1.50,""]}""")?.Labels);

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("1", true)]
    [InlineData("0", false)]
    [InlineData("0.0", false)]
    [InlineData("-2", true)]
    [InlineData("\"1\"", true)]
    [InlineData("\"0\"", false)]
    [InlineData("\" TRUE \"", true)]
    [InlineData("\"false\"", false)]
    [InlineData("\"Yes\"", true)]
    [InlineData("\"\"", false)]
    [InlineData("null", null)]
    public void ReadsASwitchAsTheDiscordWebhookDoes(string value, bool? expected)
        => Assert.Equal(expected, Read($$"""{"send_cover_art":{{value}}}""")?.SendCoverArt);

    [Theory]
    [InlineData("""{"chat_id":true}""")]
    [InlineData("""{"chat_id":["a"]}""")]
    [InlineData("""{"chat_id":{"id":1}}""")]
    [InlineData("""{"labels":"Main"}""")]
    [InlineData("""{"labels":[null]}""")]
    [InlineData("""{"labels":[["Main"]]}""")]
    [InlineData("""{"send_cover_art":[]}""")]
    [InlineData("""{"send_cover_art":{}}""")]
    public void RejectsAValueOfAnotherShape(string json)
        => Assert.Throws<JsonException>(() => Read(json));

    [Fact]
    public void WritesATextAListAndASwitch()
    {
        StoredSettingsHolder holder = new() { ChatId = "-100", Labels = ["Main", "0"], SendCoverArt = true };

        Assert.Equal("""{"chat_id":"-100","labels":["Main","0"],"send_cover_art":true}""", JsonSerializer.Serialize(holder, ConverterSampleContext.Default.StoredSettingsHolder));
    }
}
