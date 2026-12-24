using System;
using System.Collections.Generic;
using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class PhpEmptyArrayConverterTests
{
    [Fact]
    public void AnEmptyArrayIsAnEmptyDictionary()
    {
        DictionaryHolder? holder = JsonSerializer.Deserialize("""{"links":[]}""", ConverterSampleContext.Default.DictionaryHolder);

        Assert.NotNull(holder);
        Assert.NotNull(holder.Links);
        Assert.Empty(holder.Links);
    }

    [Fact]
    public void AnObjectIsReadAsTheDictionaryItIs()
    {
        DictionaryHolder? holder = JsonSerializer.Deserialize("""{"links":{"self":"a","art":"b"}}""", ConverterSampleContext.Default.DictionaryHolder);

        Assert.NotNull(holder);
        Assert.Equal(2, holder.Links?.Count);
        Assert.Equal("b", holder.Links?["art"]);
    }

    [Fact]
    public void NullStaysNull()
    {
        DictionaryHolder? holder = JsonSerializer.Deserialize("""{"links":null}""", ConverterSampleContext.Default.DictionaryHolder);

        Assert.NotNull(holder);
        Assert.Null(holder.Links);
    }

    [Fact]
    public void AnArrayWithItemsIsNotADictionary()
        => Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("""{"links":["a"]}""", ConverterSampleContext.Default.DictionaryHolder));

    [Fact]
    public void ADictionaryIsWrittenAsAnObject()
    {
        DictionaryHolder holder = new() { Links = new Dictionary<string, string>(StringComparer.Ordinal) { ["self"] = "a" } };

        Assert.Equal("""{"links":{"self":"a"}}""", JsonSerializer.Serialize(holder, ConverterSampleContext.Default.DictionaryHolder));
    }

    [Fact]
    public void AnEmptyArrayIsNoObject()
    {
        ObjectHolder? holder = JsonSerializer.Deserialize("""{"config":[]}""", ConverterSampleContext.Default.ObjectHolder);

        Assert.NotNull(holder);
        Assert.Null(holder.Config);
    }

    [Fact]
    public void AnObjectIsReadAsTheRecordItIs()
    {
        ObjectHolder? holder = JsonSerializer.Deserialize("""{"config":{"url":"u"}}""", ConverterSampleContext.Default.ObjectHolder);

        Assert.Equal("u", holder?.Config?.Url);
    }

    [Fact]
    public void AnArrayWithItemsIsNoObject()
        => Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("""{"config":[1]}""", ConverterSampleContext.Default.ObjectHolder));

    [Fact]
    public void ARecordIsWrittenAsAnObject()
    {
        ObjectHolder holder = new() { Config = new() { Url = "u" } };

        Assert.Equal("""{"config":{"url":"u"}}""", JsonSerializer.Serialize(holder, ConverterSampleContext.Default.ObjectHolder));
    }
}
