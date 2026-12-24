using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The writer of the summary comments.
/// </summary>
public sealed class SourceWriterTests
{
    [Fact]
    public void ASummaryOfOneSentenceHasNoRemarks()
    {
        SourceWriter writer = new();

        writer.Summary("Gets the thing");

        Assert.Equal("/// <summary>\r\n/// Gets the thing.\r\n/// </summary>\r\n", writer.ToString());
    }

    [Fact]
    public void FurtherSentencesAndGivenLinesGoIntoTheRemarksAtTheCurrentIndentation()
    {
        SourceWriter writer = new();
        writer.Indent();

        writer.Summary("Gets the thing. It is cheap", ["It needs no key."]);

        Assert.Equal("    /// <summary>\r\n    /// Gets the thing.\r\n    /// </summary>\r\n    /// <remarks>\r\n    /// It is cheap.\r\n    /// It needs no key.\r\n    /// </remarks>\r\n", writer.ToString());
    }
}
