using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The conversion of names of the document into C# names.
/// </summary>
public sealed class NameConverterTests
{
    [Fact]
    public void AWireNameBecomesPascalCaseAndADigitAtTheStartGetsTheValuePrefix()
        => Assert.Equal("Value3DMode", NameConverter.ToPascalCase("3_d_mode"));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void AnEmptyWireNameIsRefused(string wireName)
        => Assert.Throws<ArgumentException>(() => NameConverter.ToPascalCase(wireName));

    [Theory]
    [InlineData("", "AzuraCast.Api")]
    [InlineData("Stations/Media", "AzuraCast.Api.Stations.Media")]
    public void AFolderBecomesItsNamespace(string folder, string expected)
        => Assert.Equal(expected, NameConverter.ToNamespace(folder));

    [Theory]
    [InlineData("Causes", "Cause")]
    [InlineData("Caches", "Cache")]
    [InlineData("Ties", "Tie")]
    [InlineData("Categories", "Category")]
    [InlineData("Classes", "Class")]
    [InlineData("Boxes", "Box")]
    [InlineData("Matches", "Match")]
    [InlineData("Hashes", "Hash")]
    [InlineData("Statuses", "Status")]
    [InlineData("Bonuses", "Bonus")]
    [InlineData("Aliases", "Alias")]
    [InlineData("StreamStatus", "StreamStatus")]
    [InlineData("Access", "Access")]
    [InlineData("Analysis", "Analysis")]
    [InlineData("Series", "Series")]
    public void TheSingularFollowsTheUsualEnglishEndings(string plural, string expected)
        => Assert.Equal(expected, NameConverter.ToSingular(plural));
}
