using System;
using System.Net.Http;

using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The path and the phrase that name a request in a message, never its host or its query.
/// </summary>
public sealed class ErrorsRequestPathTests
{
    [Theory]
    [InlineData("https://azuracast.example/api/station/1?api_key=KEY#part", "/api/station/1")]
    [InlineData("https://azuracast.example:8443", "/")]
    [InlineData("/api/station/1?a=1", "/api/station/1")]
    [InlineData("api/station/1#part", "api/station/1")]
    [InlineData("/api/station/1", "/api/station/1")]
    public void TheHostTheQueryAndTheFragmentAreLeftOut(string address, string expected)
        => Assert.Equal(expected, AzuraCastRequestPath.Get(new Uri(address, UriKind.RelativeOrAbsolute)));

    [Fact]
    public void ADescriptionIsTheMethodAndThePath()
    {
        Uri address = new("https://azuracast.example/api/station/1?a=1");

        Assert.Equal("POST /api/station/1", AzuraCastRequestPath.Describe(HttpMethod.Post, address));
        Assert.Equal("POST /api/station/1", AzuraCastRequestPath.Describe(HttpMethod.Post, "/api/station/1"));
    }

    [Fact]
    public void ANullArgumentIsRejected()
    {
        Assert.Throws<ArgumentNullException>(static () => AzuraCastRequestPath.Get(NullArgument.Of<Uri>()));
        Assert.Throws<ArgumentNullException>(static () => AzuraCastRequestPath.Describe(NullArgument.Of<HttpMethod>(), new Uri("/a", UriKind.Relative)));
        Assert.Throws<ArgumentNullException>(static () => AzuraCastRequestPath.Describe(HttpMethod.Get, NullArgument.Of<Uri>()));
        Assert.Throws<ArgumentNullException>(static () => AzuraCastRequestPath.Describe(NullArgument.Of<HttpMethod>(), "/a"));
        Assert.Throws<ArgumentNullException>(static () => AzuraCastRequestPath.Describe(HttpMethod.Get, NullArgument.Of<string>()));
    }
}
