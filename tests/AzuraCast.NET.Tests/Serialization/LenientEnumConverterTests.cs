using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientEnumConverterTests
{
    /// <summary>
    /// The framework reads each of these texts but the first two as a value, although the enum writes none of them.
    /// </summary>
    [Theory]
    [InlineData("1")]
    [InlineData("sour")]
    public void AnUnknownTextIsReadAsTheDefault(string text)
    {
        string json = $$"""{"flavour":"{{text}}"}""";

        SingleFlavourHolder? holder = JsonSerializer.Deserialize(json, ConverterSampleContext.Default.SingleFlavourHolder);

        Assert.Equal(Flavour.Sweet, holder?.Flavour);
    }

    [Fact]
    public void AValueThatIsNoTextIsRejected()
        => Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("""{"flavour":null}""", ConverterSampleContext.Default.SingleFlavourHolder));
}
