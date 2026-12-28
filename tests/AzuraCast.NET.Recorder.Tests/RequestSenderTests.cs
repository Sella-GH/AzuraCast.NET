using System;

using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The key that the request of an operation sends.
/// </summary>
public sealed class RequestSenderTests
{
    private static readonly Uri BaseUrl = new("https://radio.moonlight.test/");

    [Fact]
    public void AContextWithoutAKeyGivesAnEmptyKey()
    {
        RecorderOperation operation = new() { Name = "a", Method = "GET", Path = "/api/a" };

        Assert.Equal(string.Empty, RequestSender.GetApiKey(operation, new AnonymisationContext(BaseUrl, apiKey: null)));
    }
}
