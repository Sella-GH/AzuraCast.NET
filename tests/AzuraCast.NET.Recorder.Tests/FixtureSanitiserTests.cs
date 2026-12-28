using System;
using System.Collections.Generic;
using System.Net.Mime;

using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The name of a fixture and the last look at a fixture before it is written.
/// </summary>
public sealed class FixtureSanitiserTests
{
    private const string Key = RecorderKeys.ApiKey;
    private const string LimitedKey = RecorderKeys.LimitedApiKey;
    private static readonly Uri BaseUrl = new("https://radio.moonlight.test/");

    [Theory]
    [InlineData("station-1-profile")]
    [InlineData("a_b-C9")]
    public void ANameOfLettersDigitsDashesAndUnderscoresIsValid(string name)
        => Assert.True(FixtureSanitiser.IsValidName(name));

    [Theory]
    [InlineData("")]
    [InlineData("a b")]
    [InlineData("../escape")]
    [InlineData("a/b")]
    [InlineData("name.json")]
    [InlineData("n\u00e4me")]
    public void AnEmptyNameOrOneWithAnotherCharacterIsInvalid(string name)
        => Assert.False(FixtureSanitiser.IsValidName(name));

    [Fact]
    public void AFixtureWithTheLimitedKeyInItsBodyIsUnsafe()
        => Assert.True(FixtureSanitiser.IsUnsafe(Fixture($$"""{"key":"{{LimitedKey}}"}"""), new AnonymisationContext(BaseUrl, Key), LimitedKey));

    [Fact]
    public void AFixtureWithTheKeyInItsBodyIsUnsafe()
        => Assert.True(FixtureSanitiser.IsUnsafe(Fixture($$"""{"key":"{{Key.ToUpperInvariant()}}"}"""), new AnonymisationContext(BaseUrl, Key)));

    [Fact]
    public void AFixtureWithTheKeyInAHeaderIsUnsafe()
    {
        RecordedFixture fixture = new() { Method = "GET", Path = "/api/a", Status = 302, Headers = new Dictionary<string, string>(StringComparer.Ordinal) { ["Location"] = "/login?key=" + Key } };

        Assert.True(FixtureSanitiser.IsUnsafe(fixture, new AnonymisationContext(BaseUrl, Key)));
    }

    [Fact]
    public void AFixtureWithTheKeyInItsPathIsUnsafe()
    {
        RecordedFixture fixture = RecordedFixture.Create("GET", "/api/a?key=" + Key, 200);

        Assert.True(FixtureSanitiser.IsUnsafe(fixture, new AnonymisationContext(BaseUrl, Key)));
    }

    [Fact]
    public void AFixtureWithTheHostOfTheServerIsUnsafe()
        => Assert.True(FixtureSanitiser.IsUnsafe(Fixture("see RADIO.moonlight.test"), new AnonymisationContext(BaseUrl, Key)));

    [Fact]
    public void AFixtureWithTheHostOfACollectedOriginIsUnsafe()
    {
        AnonymisationContext context = new(BaseUrl, Key, additionalOrigins: [new Uri("https://stream.moonlight.test/")]);

        Assert.True(FixtureSanitiser.IsUnsafe(Fixture("listen at stream.moonlight.test"), context));
    }

    [Fact]
    public void AFixtureWithAPasswordOfTheRunInItsBodyIsUnsafe()
        => Assert.True(FixtureSanitiser.IsUnsafe(Fixture("""{"echo":"Secret1234"}"""), new AnonymisationContext(BaseUrl, Key), secrets: ["Secret1234"]));

    [Fact]
    public void AFixtureWithAPasswordOfTheRunInItsPathIsUnsafe()
    {
        RecordedFixture fixture = RecordedFixture.Create("GET", "/api/a/Secret1234", 200, MediaTypeNames.Application.Json, "{}");

        Assert.True(FixtureSanitiser.IsUnsafe(fixture, new AnonymisationContext(BaseUrl, Key), secrets: ["Secret1234"]));
    }

    [Fact]
    public void AnEmptyPasswordIsNeverFoundInAFixture()
        => Assert.False(FixtureSanitiser.IsUnsafe(Fixture("anything"), new AnonymisationContext(BaseUrl, Key), secrets: [string.Empty]));

    [Fact]
    public void AnAnonymisedFixtureIsSafe()
        => Assert.False(FixtureSanitiser.IsUnsafe(Fixture("""{"url":"https://azuracast.example/api"}"""), new AnonymisationContext(BaseUrl, Key, additionalOrigins: [new Uri("https://stream.moonlight.test/")])));

    [Fact]
    public void AnEmptyKeyIsNeverFoundInAFixture()
        => Assert.False(FixtureSanitiser.IsUnsafe(Fixture("anything"), new AnonymisationContext(BaseUrl, apiKey: string.Empty)));

    private static RecordedFixture Fixture(string body)
        => RecordedFixture.Create("GET", "/api/a", 200, MediaTypeNames.Application.Json, body);
}
