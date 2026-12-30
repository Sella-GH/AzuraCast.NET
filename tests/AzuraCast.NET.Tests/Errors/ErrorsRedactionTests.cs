using System;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;

using AzuraCast.Api.Errors;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The removal of the request's query, host and API key from a text that the server wrote.
/// </summary>
public sealed class ErrorsRedactionTests
{
    [Theory]
    [InlineData("https://azuracast/api/x", "AzuraCast is updating", "AzuraCast is updating")]
    [InlineData("https://web/api/x", "The webhook failed", "The webhook failed")]
    [InlineData("https://web/api/x", "The web is down", "The web is down")]
    [InlineData("https://web/api/x", "Failed at https://web/api/x now", "Failed at https:///api/x now")]
    [InlineData("https://web/api/x", "Failed at https://webhook/api/x now", "Failed at https://webhook/api/x now")]
    [InlineData("https://web/api/x", "Mail admin@web failed", "Mail admin@ failed")]
    [InlineData("https://azuracast.example/api/x", "Contact azuracast.example now", "Contact  now")]
    [InlineData("https://azuracast.example/api/x", "Contact AZURACAST.EXAMPLE, now", "Contact , now")]
    [InlineData("https://azuracast.example/api/x", "Contact azuracast.example.", "Contact .")]
    [InlineData("https://azuracast.example/api/x", "Contact azuracast.example.com now", "Contact azuracast.example.com now")]
    [InlineData("https://azuracast.example/api/x", "Contact my-azuracast.example now", "Contact my-azuracast.example now")]
    [InlineData("https://azuracast.example/api/x", "Contact sub.azuracast.example now", "Contact sub.azuracast.example now")]
    [InlineData("https://azuracast.example:8443/api/x", "Contact azuracast.example:8443 now", "Contact  now")]
    [InlineData("https://192.0.2.7/api/x", "Contact 192.0.2.7 now", "Contact  now")]
    [InlineData("https://azuracast.example/api/x?api_key=KEY&a=1", "GET /api/x?api_key=KEY&a=1 failed", "GET /api/x failed")]
    [InlineData("https://azuracast.example/api/x?api_key=KEY&a=1", "GET /api/x?API_KEY=key&a=1 failed", "GET /api/x failed")]
    [InlineData("https://azuracast.example/api/x?api_key=KEY&a=1", "Error: No route for /api/x?api_key=KEY&amp;a=1", "Error: No route for /api/x")]
    [InlineData("https://azuracast.example/api/x?api_key=K%2BY&a=1", "GET /api/x?api_key=K+Y&a=1 failed", "GET /api/x failed")]
    [InlineData("https://azuracast.example/api/x?api_key=KEY&a=1", "The value api_key=KEY is wrong", "The value  is wrong")]
    [InlineData("https://azuracast.example/api/x?api_key=K%3CY&a=1", "The value api_key=K&lt;Y is wrong", "The value  is wrong")]
    public void TheQueryAndTheHostGoWhereTheyAreRecognised(string request, string text, string expected)
        => Assert.Equal(expected, AzuraCastRequestRedaction.Redact(text, new Uri(request)));

    [Theory]
    [InlineData("ab:cd", "ab:cd")]
    [InlineData("ab:cd", "AB:CD")]
    [InlineData("ab:cd", "ab%3Acd")]
    [InlineData("ab:cd", "ab%3acd")]
    [InlineData("a&b", "a%26b")]
    [InlineData("a&b", "a&amp;b")]
    public void TheKeyGoesAlsoEscaped(string key, string echo)
    {
        Uri relative = new("/api/x", UriKind.Relative);
        Uri absolute = new($"https://{ResponseAnonymiser.Host}/api/x");

        Assert.Equal("The key  is wrong", AzuraCastRequestRedaction.Redact($"The key {echo} is wrong", relative, key));
        Assert.Equal("The key  is wrong", AzuraCastRequestRedaction.Redact($"The key {echo} is wrong", absolute, key));
    }

    [Fact]
    public void AnEscapedEchoOfTheQueryLeavesNoKeyInTheException()
    {
        Uri request = new($"https://{ResponseAnonymiser.Host}/api/x?api_key={ErrorsTestSupport.Key}&other=1");
        byte[] body = Encoding.UTF8.GetBytes($"Error: No route for https://{ResponseAnonymiser.Host}/api/x?api_key={ErrorsTestSupport.Key}&amp;other=1");

        AzuraCastApiException exception = AzuraCastErrorMapper.Create(NullLoggerFactory.Instance, HttpMethod.Get, request, HttpStatusCode.NotFound, MediaTypeNames.Text.Html, body, retryAfter: null);

        Assert.DoesNotContain("No route for", exception.Message, StringComparison.Ordinal);
        Assert.Contains("No route for", exception.ResponseExcerpt, StringComparison.Ordinal);
        Assert.DoesNotContain(ErrorsTestSupport.Key, exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(ErrorsTestSupport.Key, exception.ResponseExcerpt, StringComparison.Ordinal);
        Assert.DoesNotContain(ErrorsTestSupport.Key, exception.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void ARelativeUriLeavesTheTextAlone()
        => Assert.Equal("Contact azuracast.example now", AzuraCastRequestRedaction.Redact("Contact azuracast.example now", new Uri("/api/x?a=1", UriKind.Relative)));
}
