using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// Where the recorder replaces a real ID by its fixed value, and where it must not.
/// </summary>
public sealed class CanonicalIdsTests
{
    [Fact]
    public void ANumberIsReplacedInAPathSegmentAPropertyAKeyAnAttributeAndACsvLine()
    {
        IdRewrite media = Create("7", "18", "id", "media_id", "file", CanonicalIds.KeyContext, CanonicalIds.LineContext);
        const string Text = "{\"id\":7,\"link\":\"/api/file/7/play\",\"7\":{},\"annotation\":\"media_id=\\\"7\\\"\"}\n7,title";

        string result = CanonicalIds.Rewrite(Text, [media]);

        Assert.Equal("{\"id\":18,\"link\":\"/api/file/18/play\",\"18\":{},\"annotation\":\"media_id=\\\"18\\\"\"}\n18,title", result);
    }

    [Fact]
    public void ANumberOutsideItsContextsIsLeftAlone()
    {
        IdRewrite media = Create("7", "18", "id");
        const string Text = "{\"weight\":7,\"id\":71,\"length\":7.5,\"text\":\"7\",\"station_id\":7,\"link\":\"/api/station/7\"}";

        string result = CanonicalIds.Rewrite(Text, [media]);

        Assert.Equal(Text, result);
    }

    [Fact]
    public void AContextThatStartsWithATildeIsARegularExpressionForTheTextBeforeTheNumber()
    {
        IdRewrite streamer = Create("2", "5", "~\\],\"id\":", "streamer");
        const string Text = "[{\"broadcasts\":[{\"id\":2}],\"id\":2,\"link\":\"/api/streamer/2/art\"},{\"id\":2}]";

        string result = CanonicalIds.Rewrite(Text, [streamer]);

        Assert.Equal("[{\"broadcasts\":[{\"id\":2}],\"id\":5,\"link\":\"/api/streamer/5/art\"},{\"id\":2}]", result);
    }

    [Fact]
    public void ATextThatIsNotANumberIsReplacedOnlyAsAWholeToken()
    {
        IdRewrite key = Create("e010078f28a7bb42", "aaaaaaaaaaaaaaaa");

        string result = CanonicalIds.Rewrite("a e010078f28a7bb42 b/e010078f28a7bb42/c xe010078f28a7bb42 e010078f28a7bb420", [key]);

        Assert.Equal("a aaaaaaaaaaaaaaaa b/aaaaaaaaaaaaaaaa/c xe010078f28a7bb42 e010078f28a7bb420", result);
    }

    [Fact]
    public void AFixedValueThatIsAnotherRealIdIsNotReplacedAgain()
    {
        IdRewrite station = Create("2", "9", "station");
        IdRewrite media = Create("9", "18", "station");

        string result = CanonicalIds.Rewrite("/api/station/2 and /api/station/9", [station, media]);

        Assert.Equal("/api/station/9 and /api/station/18", result);
    }

    [Fact]
    public void AnIdWithoutContextsReplacesNoNumber()
    {
        IdRewrite media = Create("7", "18");

        Assert.Equal("{\"id\":7}", CanonicalIds.Rewrite("{\"id\":7}", [media]));
    }

    [Fact]
    public void AnIdThatEqualsItsFixedValueLeavesItsPlaceToALaterId()
    {
        IdRewrite same = Create("7", "7", "id");
        IdRewrite later = Create("7", "18", "id");

        Assert.Equal("{\"id\":18}", CanonicalIds.Rewrite("{\"id\":7}", [same, later]));
    }

    [Fact]
    public void ADollarInAFixedValueIsKeptAsText()
        => Assert.Equal("{\"id\":$1}", CanonicalIds.Rewrite("{\"id\":7}", [Create("7", "$1", "id")]));

    [Fact]
    public void NoIdsLeaveTheTextAsItIs()
        => Assert.Equal("{\"id\":7}", CanonicalIds.Rewrite("{\"id\":7}", []));

    private static IdRewrite Create(string real, string fixedValue, params string[] contexts)
        => new() { Real = real, Fixed = fixedValue, Contexts = contexts };
}
