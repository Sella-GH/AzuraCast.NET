using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;

using Microsoft.Extensions.Logging.Testing;

using Polly.CircuitBreaker;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The keys of the resilience pipelines: one pipeline for each origin, and a key and a log that never reveal the origin.
/// </summary>
public sealed class HttpPipelineKeyTests
{
    [Fact]
    public void TheSameOriginAlwaysGetsTheSameKeyAndEveryOtherOriginGetsAnother()
    {
        string first = Select("https://keys-a.example/api/one");

        Assert.Equal(first, Select("https://KEYS-A.example:443/other"), StringComparer.Ordinal);
        Assert.NotEqual(first, Select("https://keys-b.example/api/one"), StringComparer.Ordinal);
        Assert.NotEqual(first, Select("https://keys-a.example:8443/api/one"), StringComparer.Ordinal);
        Assert.NotEqual(first, Select("http://keys-a.example/api/one"), StringComparer.Ordinal);
    }

    [Fact]
    public void ARequestWithoutAnAbsoluteAddressGetsTheUnknownKey()
    {
        using HttpRequestMessage relative = new(HttpMethod.Get, new Uri("/api/one", UriKind.Relative));
        using HttpRequestMessage none = new() { Method = HttpMethod.Get };

        Assert.Equal("origin-unknown", AzuraCastPipelineKeys.Select(relative), StringComparer.Ordinal);
        Assert.Equal("origin-unknown", AzuraCastPipelineKeys.Select(none), StringComparer.Ordinal);
        Assert.Throws<ArgumentNullException>(static () => AzuraCastPipelineKeys.Select(NullArgument.Of<HttpRequestMessage>()));
    }

    [Fact]
    public void AKeyNeverHoldsTheHostOrThePort()
    {
        string key = Select("https://keys-secret.example:8443/api/one");

        Assert.StartsWith("origin-", key, StringComparison.Ordinal);
        Assert.DoesNotContain("secret", key, StringComparison.Ordinal);
        Assert.DoesNotContain("8443", key, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnOpenCircuitStaysWithItsOriginAndOtherConnectionsToItShareItAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static request => (request.IsAtHost("bad.example"))
            ? FakeHttpHandler.CreateUnavailable()
            : FakeHttpHandler.Json(RootTestKit.Directories));

        using HttpTestHost host = new(mockServer, HttpTestHost.BreakQuickly);
        AzuraCastConnection bad = HttpTestHost.CreateConnection("bad.example");

        for (int attempt = 0; attempt is < 6; attempt++)
        {
            await Record.ExceptionAsync(async () => await host.SendDirectoriesAsync(bad, attempt + 1));
        }

        int reached = mockServer.Seen.Count(static request => request.IsAtHost("bad.example"));
        AzuraCastConnection again = HttpTestHost.CreateConnection("bad.example", "FAKE-KEY-0002");
        AzuraCastTransportException open = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await host.SendDirectoriesAsync(again, 7));
        await host.SendDirectoriesAsync(HttpTestHost.CreateConnection("good.example"), 8);

        Assert.IsType<BrokenCircuitException>(open.InnerException);
        Assert.Equal(reached, mockServer.Seen.Count(static request => request.IsAtHost("bad.example")));
        Assert.Single(mockServer.Seen, static request => request.IsAtHost("good.example"));
    }

    [Fact]
    public async Task NoLogRecordOfAnyCategoryHoldsTheHostAsync()
    {
        const string HostName = "log-secret-host.example";
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.CreateUnavailable());
        using HttpTestHost host = new(stubServer);
        AzuraCastConnection connection = HttpTestHost.CreateConnection(HostName);

        await Record.ExceptionAsync(async () => await host.SendDirectoriesAsync(connection, 1));
        await Record.ExceptionAsync(async () => await host.DownloadAsync(connection));

        IReadOnlyList<FakeLogRecord> records = host.Logs.GetSnapshot();
        Assert.Contains(records, static record => record.Category?.StartsWith("Polly", StringComparison.Ordinal) is true);
        foreach (FakeLogRecord record in records)
        {
            List<string> texts = [record.Category ?? string.Empty, record.Message, record.Exception?.ToString() ?? string.Empty];
            foreach (KeyValuePair<string, string?> pair in record.StructuredState ?? [])
            {
                texts.Add($"{pair.Key}={pair.Value}");
            }

            Assert.All(texts, static text => Assert.DoesNotContain("log-secret-host", text, StringComparison.OrdinalIgnoreCase));
        }
    }

    private static string Select(string address)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, new Uri(address));
        return AzuraCastPipelineKeys.Select(request);
    }
}
