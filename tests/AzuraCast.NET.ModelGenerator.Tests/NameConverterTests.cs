using System;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The conversion of names of the document into C# names.
/// </summary>
public sealed class NameConverterTests
{
    [Theory]
    [InlineData("backendRunning", "BackendRunning")]
    [InlineData("is_enabled", "IsEnabled")]
    [InlineData("a-b c", "ABC")]
    [InlineData("2fa", "Value2fa")]
    [InlineData("3_d_mode", "Value3DMode")]
    public void AWireNameBecomesPascalCaseAndADigitAtTheStartGetsTheValuePrefix(string wireName, string expected)
        => Assert.Equal(expected, NameConverter.ToPascalCase(wireName));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void AnEmptyWireNameIsRefused(string wireName)
        => Assert.Throws<ArgumentException>(() => NameConverter.ToPascalCase(wireName));

    [Theory]
    [InlineData("", "AzuraCast.Api")]
    [InlineData("Stations", "AzuraCast.Api.Stations")]
    [InlineData("Stations/Media", "AzuraCast.Api.Stations.Media")]
    public void AFolderBecomesItsNamespace(string folder, string expected)
        => Assert.Equal(expected, NameConverter.ToNamespace(folder));

    [Theory]
    [InlineData("Items", "Item")]
    [InlineData("Files", "File")]
    [InlineData("Responses", "Response")]
    [InlineData("Causes", "Cause")]
    [InlineData("Caches", "Cache")]
    [InlineData("Ties", "Tie")]
    [InlineData("Categories", "Category")]
    [InlineData("Classes", "Class")]
    [InlineData("Addresses", "Address")]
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
    [InlineData("Data", "Data")]
    public void TheSingularFollowsTheUsualEnglishEndings(string plural, string expected)
        => Assert.Equal(expected, NameConverter.ToSingular(plural));

    [Theory]
    [InlineData("Api_StreamStatus", "AzuraCastStreamStatus")]
    [InlineData("Categories", "AzuraCastCategory")]
    [InlineData("PlaylistOrders", "AzuraCastPlaylistOrder")]
    public void TheNameOfAnEnumIsTheSingularOfItsSchema(string schemaName, string expected)
        => Assert.Equal(expected, NameConverter.ToEnumTypeName(schemaName));
}
