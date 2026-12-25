using System;
using System.Collections.Generic;
using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The places of an answer that a capture can name, such as an index, a link suffix or the element of an array with a property value.
/// </summary>
public sealed class CaptureLanguageTests
{
    private const string Answer = """[{"id":3,"name":"Morning show","links":{"self":"https://radio.example/api/station/1/playlist/3"}},{"id":7,"name":"Evening mix","ok":true},{"id":9,"name":"a.b"}]""";

    [Theory]
    [InlineData("0.id", "3")]
    [InlineData("1.name", "Evening mix")]
    [InlineData("-1.id", "9")]
    [InlineData("-3.id", "3")]
    [InlineData("0.links.self#last", "3")]
    [InlineData("""0.links.self~playlist/(\d+)""", "3")]
    [InlineData("[name=Morning show].id", "3")]
    [InlineData("[name=Evening mix].id", "7")]
    [InlineData("[id=9].name", "a.b")]
    [InlineData("[name=Morning show].links.self#last", "3")]
    [InlineData("[name=a.b].id", "9")]
    [InlineData("1.ok", "true")]
    public void AnAnswerGivesTheValueAtItsPlace(string place, string expected)
    {
        using JsonDocument document = JsonDocument.Parse(Answer);

        Assert.Equal(expected, CaptureLanguage.FindValue(document.RootElement, place));
    }

    [Theory]
    [InlineData("[name=Missing].id")]
    [InlineData("[name=Morning show].missing")]
    [InlineData("[ok=true].id")]
    [InlineData("3.id")]
    [InlineData("-4.id")]
    [InlineData("0.id.deeper")]
    public void APlaceThatTheAnswerDoesNotHoldGivesNothing(string place)
    {
        using JsonDocument document = JsonDocument.Parse(Answer);

        Assert.Null(CaptureLanguage.FindValue(document.RootElement, place));
    }

    [Fact]
    public void ASelectorNeedsAnArray()
    {
        using JsonDocument document = JsonDocument.Parse("""{"data":[{"name":"x","id":4}]}""");

        Assert.Equal("4", CaptureLanguage.FindValue(document.RootElement, "data.[name=x].id"));
        Assert.Null(CaptureLanguage.FindValue(document.RootElement, "[name=x].id"));
    }

    [Fact]
    public void ANameInBracesTakesTheCapturedValue()
    {
        Dictionary<string, string> captured = new(StringComparer.Ordinal) { ["playlist"] = "3" };

        Assert.Equal("/api/station/1/playlist/3", CaptureLanguage.ResolvePath("/api/station/1/playlist/{playlist}", captured));
    }
}
