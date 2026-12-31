using System;

using AzuraCast.Api.Errors;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The removal of the request's query, host and API key from a text that the server wrote.
/// </summary>
public sealed class ErrorsRedactionTests
{
    [Theory]
    [InlineData("https://azuracast/api/x", "AzuraCast is updating", "AzuraCast is updating")]
    [InlineData("https://web/api/x", "Failed at https://web/api/x now", "Failed at https:///api/x now")]
    [InlineData("https://web/api/x", "Failed at https://webhook/api/x now", "Failed at https://webhook/api/x now")]
    [InlineData("https://web/api/x", "Mail admin@web failed", "Mail admin@ failed")]
    [InlineData("https://azuracast.example/api/x", "Contact AZURACAST.EXAMPLE, now", "Contact , now")]
    [InlineData("https://azuracast.example/api/x", "Contact azuracast.example.", "Contact .")]
    [InlineData("https://azuracast.example/api/x", "Contact azuracast.example.com now", "Contact azuracast.example.com now")]
    [InlineData("https://azuracast.example/api/x", "Contact my-azuracast.example now", "Contact my-azuracast.example now")]
    [InlineData("https://azuracast.example/api/x", "Contact sub.azuracast.example now", "Contact sub.azuracast.example now")]
    [InlineData("https://rädio.example/api/x", "Contact xn--rdio-loa.example, now", "Contact , now")]
    [InlineData("https://azuracast.example/api/x?api_key=KEY&a=1", "GET /api/x?API_KEY=key&a=1 failed", "GET /api/x failed")]
    [InlineData("https://azuracast.example/api/x?api_key=K%2BY&a=1", "GET /api/x?api_key=K+Y&a=1 failed", "GET /api/x failed")]
    [InlineData("https://azuracast.example/api/x?api_key=K%2BY&a=1", "GET /api/x?api_key=K%2BY&a=1 failed", "GET /api/x failed")]
    [InlineData("https://azuracast.example/api/x?api_key=K%2BY&a=1", "GET /api/x?api_key=K%2BY&amp;a=1 failed", "GET /api/x failed")]
    [InlineData("https://azuracast.example/api/x?api_key=KEY&a=1", "The value api_key=KEY is wrong", "The value  is wrong")]
    [InlineData("https://azuracast.example/api/x?api_key=K%2BY&a=1", "The value api_key=K%2BY is wrong", "The value  is wrong")]
    [InlineData("https://azuracast.example/api/x?api_key=K%3CY&a=1", "The value api_key=K&lt;Y is wrong", "The value  is wrong")]
    public void TheQueryAndTheHostGoWhereTheyAreRecognised(string request, string text, string expected)
        => Assert.Equal(expected, AzuraCastRequestRedaction.Redact(text, new Uri(request)));

    [Theory]
    [InlineData("ab:cd", "ab%3Acd")]
    [InlineData("a&b", "a&amp;b")]
    public void TheKeyGoesAlsoEscaped(string key, string echo)
    {
        Uri relative = new("/api/x", UriKind.Relative);
        Uri absolute = new($"https://{ResponseAnonymiser.Host}/api/x");

        Assert.Equal("The key  is wrong", AzuraCastRequestRedaction.Redact($"The key {echo} is wrong", relative, key));
        Assert.Equal("The key  is wrong", AzuraCastRequestRedaction.Redact($"The key {echo} is wrong", absolute, key));
    }
}
