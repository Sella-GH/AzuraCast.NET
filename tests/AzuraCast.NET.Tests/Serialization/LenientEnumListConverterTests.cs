using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientEnumListConverterTests
{
    [Theory]
    [InlineData("""{"flavours":"Sweet"}""")]
    [InlineData("""{"flavours":{"a":"Sweet"}}""")]
    [InlineData("""{"flavours":5}""")]
    public void ATokenThatIsNoArrayIsRejected(string json)
        => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, ConverterSampleContext.Default.FlavourHolder));

    [Theory]
    [InlineData("true")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("""["Sweet"]""")]
    public void AnEntryThatIsNoTextIsRejected(string entry)
    {
        string json = $$"""{"flavours":["Sweet",{{entry}}]}""";

        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, ConverterSampleContext.Default.FlavourHolder));
    }

    [Fact]
    public void AnEmptyListIsWrittenAsAnEmptyArray()
        => Assert.Equal("""{"flavours":[]}""", JsonSerializer.Serialize(new FlavourHolder(), ConverterSampleContext.Default.FlavourHolder));
}
