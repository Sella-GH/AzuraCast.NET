using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientEnumListConverterTests
{
    [Theory]
    [InlineData("""{"flavours":[""]}""", 0)]
    [InlineData("""{"flavours":[]}""", 0)]
    [InlineData("""{"flavours":["Sweet","","Sour"]}""", 2)]
    public void AnEmptyTextThatPhpExplodesIsNoValue(string json, int count)
    {
        FlavourHolder? holder = JsonSerializer.Deserialize(json, ConverterSampleContext.Default.FlavourHolder);

        Assert.NotNull(holder);
        Assert.Equal(count, holder.Flavours.Count);
    }

    [Fact]
    public void TheValuesKeepTheirOrder()
    {
        FlavourHolder? holder = JsonSerializer.Deserialize("""{"flavours":["Sour","Sweet"]}""", ConverterSampleContext.Default.FlavourHolder);

        Assert.Equal([Flavour.Sour, Flavour.Sweet], holder?.Flavours);
    }

    [Theory]
    [InlineData("""{"flavours":"Sweet"}""")]
    [InlineData("""{"flavours":{"a":"Sweet"}}""")]
    [InlineData("""{"flavours":5}""")]
    public void ATokenThatIsNoArrayIsRejected(string json)
        => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, ConverterSampleContext.Default.FlavourHolder));

    /// <summary>
    /// The framework reads each of these texts but the first as a value, although the enum writes none of them.
    /// </summary>
    [Theory]
    [InlineData("Bitter")]
    [InlineData("1")]
    [InlineData("sour")]
    [InlineData(" Sour")]
    [InlineData("Sweet, Sour")]
    public void AnUnknownEntryIsSkipped(string entry)
    {
        string json = $$"""{"flavours":["Sweet","{{entry}}","Sour"]}""";

        FlavourHolder? holder = JsonSerializer.Deserialize(json, ConverterSampleContext.Default.FlavourHolder);

        Assert.Equal([Flavour.Sweet, Flavour.Sour], holder?.Flavours);
    }

    [Theory]
    [InlineData("5")]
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
    public void TheValuesAreWrittenAsAnArrayOfNames()
    {
        FlavourHolder holder = new() { Flavours = [Flavour.Sour, Flavour.Sweet] };

        Assert.Equal("""{"flavours":["Sour","Sweet"]}""", JsonSerializer.Serialize(holder, ConverterSampleContext.Default.FlavourHolder));
    }

    [Fact]
    public void AnEmptyListIsWrittenAsAnEmptyArray()
        => Assert.Equal("""{"flavours":[]}""", JsonSerializer.Serialize(new FlavourHolder(), ConverterSampleContext.Default.FlavourHolder));
}
