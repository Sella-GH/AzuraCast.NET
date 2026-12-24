using System;
using System.Linq;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.ModelGenerator.Tests;

/// <summary>
/// The rule that no generated comment names a real host: a host of a sample value becomes <c language="text">example.com</c>.
/// </summary>
public sealed class ExampleHostsTests
{
    [Theory]
    [InlineData("https://demo.azuracast.com/", "https://example.com/")]
    [InlineData("https://picsum.photos/1200/1200", "https://example.com/1200/1200")]
    [InlineData("demo@azuracast.com", "demo@example.com")]
    [InlineData("https://your-region.digitaloceanspaces.com", "https://example.com")]
    [InlineData("http://stream.real-radio.net:8000/radio.mp3?x=1", "http://example.com:8000/radio.mp3?x=1")]
    [InlineData("Visit https://www.azuracast.com/. Thanks", "Visit https://example.com/. Thanks")]
    [InlineData("https://radio.müller.de/a", "https://example.com/a")]
    [InlineData("https://my_host.real-radio.net", "https://example.com")]
    [InlineData("josé@real-radio.net", "josé@example.com")]
    [InlineData("https://a.test.org and mail@b.test.org", "https://example.com and mail@example.com")]
    public void ARealHostIsReplacedByTheReservedExampleHost(string text, string expected)
        => Assert.Equal(expected, ExampleHosts.Anonymise(text));

    [Theory]
    [InlineData("https://example.com/")]
    [InlineData("https://radio.example.com/stream.mp3")]
    [InlineData("https://example.org/a")]
    [InlineData("https://stream.example.net")]
    [InlineData("https://radio.example")]
    [InlineData("https://host.invalid/a")]
    [InlineData("https://host.test/a")]
    [InlineData("http://localhost:8000/radio.mp3")]
    [InlineData("http://127.0.0.1:8000/radio.mp3")]
    [InlineData("user@example.com")]
    [InlineData("Radio One")]
    [InlineData("")]
    public void AReservedHostALocalAddressAndATextWithoutAHostStayAsTheyAre(string text)
        => Assert.Equal(text, ExampleHosts.Anonymise(text));

    [Fact]
    public async Task NoCommentOfTheGeneratedCodeNamesAHostThatIsNotReservedForExamplesAsync()
    {
        (_, GenerationResult result) = await PatchedDocument.LoadAsync();

        string[] comments = [.. result.Files.SelectMany(static file => GeneratedComments.LinesOf(file.Content)).Where(static line => !string.Equals(ExampleHosts.Anonymise(line), line, StringComparison.Ordinal)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

        Assert.True(comments.Length is 0, "Comments with a host: " + string.Join(", ", comments));
    }
}
