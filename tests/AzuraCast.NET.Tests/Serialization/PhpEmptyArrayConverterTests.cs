using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class PhpEmptyArrayConverterTests
{
    [Fact]
    public void AnArrayWithItemsIsNotADictionary()
        => Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("""{"links":["a"]}""", ConverterSampleContext.Default.DictionaryHolder));

    [Fact]
    public void AnArrayWithItemsIsNoObject()
        => Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("""{"config":[1]}""", ConverterSampleContext.Default.ObjectHolder));
}
