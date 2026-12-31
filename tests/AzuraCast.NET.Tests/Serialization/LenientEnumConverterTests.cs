using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientEnumConverterTests
{
    /// <summary>
    /// The framework reads each of these texts but the empty one as a value, although the enum writes none of them.
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("sour")]
    public void AnUnknownTextIsReadAsTheDefault(string text)
    {
        string json = $$"""{"flavour":"{{text}}"}""";

        SingleFlavourHolder? holder = JsonSerializer.Deserialize(json, ConverterSampleContext.Default.SingleFlavourHolder);

        Assert.Equal(Flavour.Sweet, holder?.Flavour);
    }

    [Theory]
    [InlineData("5")]
    [InlineData("true")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("""["Sour"]""")]
    public void AValueThatIsNoTextIsRejected(string value)
    {
        string json = $$"""{"flavour":{{value}}}""";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, ConverterSampleContext.Default.SingleFlavourHolder));
    }
}
