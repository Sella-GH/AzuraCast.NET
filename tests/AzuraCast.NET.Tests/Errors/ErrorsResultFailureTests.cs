using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The exception for an answer that is a 200 and says in its body that the operation failed.
/// </summary>
public sealed class ErrorsResultFailureTests
{
    private static readonly AzuraCastConnection Connection = HttpTestHost.CreateConnection();

    [Fact]
    public void TheMessageNamesTheMethodThePathAndTheReasonsAndEndsWithAFullStop()
    {
        AzuraCastApiException exception = Create(["First reason", "Second reason"]);

        Assert.Equal("GET /api/status answered 200 with success set to false: First reason, Second reason.", exception.Message);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Equal(HttpMethod.Get, exception.Method);
        Assert.Equal("/api/status", exception.RequestPath);
    }

    [Fact]
    public void WithoutReasonsTheMessageStillEndsWithAFullStop()
    {
        AzuraCastApiException exception = Create([]);

        Assert.Equal("GET /api/status answered 200 with success set to false.", exception.Message);
    }

    [Fact]
    public void LongReasonsAreCutAtTheLimitOfAMessage()
    {
        AzuraCastApiException exception = Create([new string('x', 2000)]);

        Assert.EndsWith($": {new string('x', AzuraCastText.MaxMessageLength)}...", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AReasonThatEchoesTheKeyOfTheConnectionLosesIt()
    {
        AzuraCastApiException exception = Create([$"Refused {HttpTestHost.Key} now"]);

        Assert.Equal("GET /api/status answered 200 with success set to false: Refused now.", exception.Message);
    }

    [Fact]
    public void TheArgumentsAreChecked()
    {
        Assert.Throws<ArgumentNullException>(static () => Create(NullArgument.Of<AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus>>(), Connection, []));
        Assert.Throws<ArgumentNullException>(static () => Create(new(PublicApiOperations.GetStatus), NullArgument.Of<AzuraCastConnection>(), []));
        Assert.Throws<ArgumentNullException>(static () => Create(new(PublicApiOperations.GetStatus), Connection, NullArgument.Of<IReadOnlyList<string>>()));
    }

    private static AzuraCastApiException Create(IReadOnlyList<string> reasons)
        => Create(new(PublicApiOperations.GetStatus), Connection, reasons);

    private static AzuraCastApiException Create(AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> builder, AzuraCastConnection connection, IReadOnlyList<string> reasons)
        => AzuraCastResultFailure.Create(builder, connection, reasons);
}
