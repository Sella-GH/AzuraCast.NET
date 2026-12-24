using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientEnumConverterTests
{
    [Fact]
    public void AKnownTextIsRead()
    {
        SingleFlavourHolder? holder = JsonSerializer.Deserialize("""{"flavour":"Sour"}""", ConverterSampleContext.Default.SingleFlavourHolder);

        Assert.Equal(Flavour.Sour, holder?.Flavour);
    }

    /// <summary>
    /// The framework reads each of these texts but the first two as a value, although the enum writes none of them.
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData("Bitter")]
    [InlineData("1")]
    [InlineData("sour")]
    [InlineData(" Sour")]
    [InlineData("Sweet, Sour")]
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

    [Fact]
    public void TheValueIsWrittenAsItsName()
    {
        SingleFlavourHolder holder = new() { Flavour = Flavour.Sour };

        Assert.Equal("""{"flavour":"Sour"}""", JsonSerializer.Serialize(holder, ConverterSampleContext.Default.SingleFlavourHolder));
    }
}
