using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Every recorded JSON response is read into its model through the type information of the JSON context.
/// </summary>
public sealed class FixtureModelTests
{
    public static TheoryData<string> FixturesWithoutBody()
        => [.. FixtureModels.WithoutBody];

    public static TheoryData<string> TextFixtures()
        => [.. FixtureModels.Text];

    public static TheoryData<string> JsonFixtures()
        => [.. FixtureFiles.FileNames().Where(static file => !FixtureModels.WithoutBody.Contains(file) && !FixtureModels.Text.Contains(file))];

    [Theory]
    [MemberData(nameof(FixturesWithoutBody))]
    public void AFixtureOfAnAnswerWithoutBodyHoldsNone(string file)
    {
        RecordedFixture fixture = Read(file);

        Assert.Null(fixture.Body);
    }

    [Theory]
    [MemberData(nameof(TextFixtures))]
    public void AFixtureThatNoModelReadsHoldsAText(string file)
    {
        RecordedFixture fixture = Read(file);

        Assert.False(string.IsNullOrWhiteSpace(fixture.Body));
    }

    [Theory]
    [MemberData(nameof(JsonFixtures))]
    public void AFixtureReadsIntoItsModel(string file)
    {
        RecordedFixture fixture = Read(file);

        Assert.True(FixtureModels.Models.TryGetValue(file, out JsonTypeInfo? info), $"{file} has no entry in Models.");
        Assert.NotNull(fixture.Body);
        Assert.NotNull(JsonSerializer.Deserialize(fixture.Body, info));
    }

    [Fact]
    public void EveryEntryOfTheMapHasAFixture()
        => Assert.Empty(FixtureModels.Models.Keys.Concat(FixtureModels.WithoutBody).Concat(FixtureModels.Text).Except(FixtureFiles.FileNames(), StringComparer.Ordinal));

    private static RecordedFixture Read(string file)
        => FixtureFiles.Read(Path.GetFileNameWithoutExtension(file));
}
