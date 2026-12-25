using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;

using Polly.CircuitBreaker;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The separation of servers at handler level: a failing server opens its own breaker and leaves another server alone.
/// </summary>
public sealed class HttpSeparationTests
{
    [Fact]
    public async Task AFailingServerOpensItsBreakerWithoutBlockingAnotherServerAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request => (request.IsAtHost("bad.example"))
            ? FakeHttpHandler.CreateUnavailable()
            : FakeHttpHandler.Json(RootTestKit.Directories));

        using HttpTestHost host = new(mockServer, HttpTestHost.BreakQuickly);
        AzuraCastConnection bad = HttpTestHost.CreateConnection("bad.example");
        AzuraCastConnection good = HttpTestHost.CreateConnection("good.example");

        List<Exception> failures = [];
        for (int attempt = 0; attempt is < 6; attempt++)
        {
            Exception? failure = await Record.ExceptionAsync(async () => await host.SendDirectoriesAsync(bad, attempt + 1));
            failures.Add(failure ?? new InvalidOperationException("The failing server answered."));
        }

        await host.SendDirectoriesAsync(good, 1);

        Assert.IsType<AzuraCastServerException>(failures[0]);
        AzuraCastTransportException open = Assert.IsType<AzuraCastTransportException>(failures[^1]);
        Assert.IsType<BrokenCircuitException>(open.InnerException);
        Assert.Contains("circuit breaker", open.Message, StringComparison.Ordinal);
        Assert.InRange(mockServer.Seen.Count(static request => request.IsAtHost("bad.example")), 2, 3);
        Assert.Single(mockServer.Seen, static request => request.IsAtHost("good.example"));
    }
}
