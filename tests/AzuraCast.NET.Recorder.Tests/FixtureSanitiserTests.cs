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

    [Fact]
    public void ANameOfLettersDigitsDashesAndUnderscoresIsValid()
        => Assert.True(FixtureSanitiser.IsValidName("a_b-C9"));

    [Theory]
    [InlineData("")]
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
    public void AFixtureWithTheHostOfTheServerIsUnsafe()
        => Assert.True(FixtureSanitiser.IsUnsafe(Fixture("see RADIO.moonlight.test"), new AnonymisationContext(BaseUrl, Key)));

    [Fact]
    public void AFixtureWithTheHostOfACollectedOriginIsUnsafe()
    {
        AnonymisationContext context = new(BaseUrl, Key, additionalOrigins: [new Uri("https://stream.moonlight.test/")]);

        Assert.True(FixtureSanitiser.IsUnsafe(Fixture("listen at stream.moonlight.test"), context));
    }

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
    public void AnEmptyKeyIsNeverFoundInAFixture()
        => Assert.False(FixtureSanitiser.IsUnsafe(Fixture("anything"), new AnonymisationContext(BaseUrl, apiKey: string.Empty)));

    private static RecordedFixture Fixture(string body)
        => RecordedFixture.Create("GET", "/api/a", 200, MediaTypeNames.Application.Json, body);
}
