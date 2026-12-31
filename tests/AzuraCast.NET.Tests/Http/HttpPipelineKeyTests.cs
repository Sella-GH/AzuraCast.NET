using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;

using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The keys of the resilience pipelines: one pipeline for each origin, and a key and a log that never reveal the origin.
/// </summary>
public sealed class HttpPipelineKeyTests
{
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
        Assert.All(records, static record => Assert.All(TextsOf(record), static text => Assert.DoesNotContain("log-secret-host", text, StringComparison.OrdinalIgnoreCase)));
    }

    private static List<string> TextsOf(FakeLogRecord record)
    {
        List<string> texts = [record.Category ?? string.Empty, record.Message, record.Exception?.ToString() ?? string.Empty];
        foreach (KeyValuePair<string, string?> pair in record.StructuredState ?? [])
        {
            texts.Add($"{pair.Key}={pair.Value}");
        }

        return texts;
    }
}
