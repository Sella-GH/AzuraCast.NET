using AzuraCast.NET.ModelGenerator.Model;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The conversion of texts of the document into XML documentation.
/// </summary>
public sealed class XmlDocTextTests
{
    [Theory]
    [InlineData("Plain text", "Plain text.")]
    [InlineData("Plain text.", "Plain text.")]
    public void ATextGetsAFullStopUnlessItHasOne(string text, string expected)
        => Assert.Equal(expected, XmlDocText.WithFullStop(text));

    [Fact]
    public void ATextOfSeveralSentencesIsSplitIntoTheSummaryAndTheRemarks()
    {
        SplitText split = XmlDocText.ToSentences("First one. Second one. Third one");

        Assert.Equal("First one.", split.Summary);
        Assert.Equal(["Second one.", "Third one."], split.Remarks);
    }

    [Fact]
    public void AFullStopThatADigitFollowsEndsASentence()
    {
        SplitText split = XmlDocText.ToSentences("Costs 1.5 kbps. 0 for none");

        Assert.Equal("Costs 1.5 kbps.", split.Summary);
        Assert.Equal(["0 for none."], split.Remarks);
    }

    [Theory]
    [InlineData("Costs less. then more", "Costs less. then more.")]
    [InlineData("The timecode (i.e. 400 for 4:00AM) or e.g. 500", "The timecode (i.e. 400 for 4:00AM) or e.g. 500.")]
    public void AFullStopThatNeitherACapitalNorADigitFollowsDoesNotEndASentence(string text, string summary)
    {
        SplitText split = XmlDocText.ToSentences(text);

        Assert.Equal(summary, split.Summary);
        Assert.Empty(split.Remarks);
    }

    [Fact]
    public void AMarkdownCodeSpanBecomesACodeElementAndWhitespaceCollapses()
        => Assert.Equal("""Use <c language="text">song_id</c> &amp; <see langword="null"/> for &lt;all&gt;""", XmlDocText.ToXmlText("  Use `song_id`  &\n `null` for <all>  "));
}
