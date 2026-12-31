using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientConverterTests
{
    private static StoredSettingsHolder? Read(string json)
        => JsonSerializer.Deserialize(json, ConverterSampleContext.Default.StoredSettingsHolder);

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("1", true)]
    [InlineData("0", false)]
    [InlineData("\"0\"", false)]
    [InlineData("\" TRUE \"", true)]
    [InlineData("\"Yes\"", true)]
    public void ReadsASwitchAsTheDiscordWebhookDoes(string value, bool? expected)
        => Assert.Equal(expected, Read($$"""{"send_cover_art":{{value}}}""")?.SendCoverArt);

    [Theory]
    [InlineData("""{"chat_id":true}""")]
    [InlineData("""{"labels":"Main"}""")]
    [InlineData("""{"send_cover_art":[]}""")]
    public void RejectsAValueOfAnotherShape(string json)
        => Assert.Throws<JsonException>(() => Read(json));

    [Fact]
    public void WritesATextAListAndASwitch()
    {
        StoredSettingsHolder holder = new() { ChatId = "-100", Labels = ["Main", "0"], SendCoverArt = true };

        Assert.Equal("""{"chat_id":"-100","labels":["Main","0"],"send_cover_art":true}""", JsonSerializer.Serialize(holder, ConverterSampleContext.Default.StoredSettingsHolder));
    }
}
