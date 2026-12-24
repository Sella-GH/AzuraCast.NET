using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The tolerant enum converters under the options of an application that writes enums as numbers, because it did not ask for a string converter.
/// </summary>
public sealed class NumberedEnumTests
{
    [Fact]
    public void ANumberComesBackAsTheValueThatWasWritten()
    {
        RipenessHolder holder = new() { One = Ripeness.Ripe, Many = [Ripeness.Ripe, Ripeness.Green] };

        string json = JsonSerializer.Serialize(holder, ConverterSampleContext.Default.RipenessHolder);
        RipenessHolder? read = JsonSerializer.Deserialize(json, ConverterSampleContext.Default.RipenessHolder);

        Assert.Equal("""{"one":1,"many":[1,0]}""", json);
        Assert.NotNull(read);
        Assert.Equal(Ripeness.Ripe, read.One);
        Assert.Equal([Ripeness.Ripe, Ripeness.Green], read.Many);
    }

    [Theory]
    [InlineData("""{"one":"Ripe"}""")]
    [InlineData("""{"many":["Ripe"]}""")]
    [InlineData("""{"one":"Rotten"}""")]
    public void ATextIsRefusedInsteadOfBeingDropped(string json)
        => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize(json, ConverterSampleContext.Default.RipenessHolder));
}
