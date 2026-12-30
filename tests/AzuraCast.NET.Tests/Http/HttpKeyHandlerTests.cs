using System;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.Stations.Media;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The key handler on its own: when it adds the key, when it withholds it, and that it reads the connection from the request alone.
/// </summary>
public sealed class HttpKeyHandlerTests
{
    private static readonly AzuraCastConnection Connection = HttpTestHost.CreateConnection();

    [Fact]
    public async Task TheKeyIsAddedWhenTheOriginIsTheConnectionsAsync()
    {
        FakeLogCollector logs = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, "{}");
        using HttpRequestMessage request = CreateKeyedRequest(Connection);

        await SendAsync(request, mockServer, logs);

        Assert.Equal(HttpTestHost.Key, Assert.Single(mockServer.Seen).Header(RecordedAzuraCastClient.KeyHeader));
        AssertDecision(logs, "with the API key");
    }

    public static TheoryData<Uri> OtherOrigins { get; } =
    [
        new Uri("https://other.example/api/station/1/files/directories"),
        new Uri($"http://{ResponseAnonymiser.Host}/api/station/1/files/directories"),
        new Uri($"https://{ResponseAnonymiser.Host}:8443/api/station/1/files/directories")
    ];

    [Theory]
    [MemberData(nameof(OtherOrigins))]
    public async Task AnotherSchemeHostOrPortGetsNoKeyAndTheWithholdingIsLoggedAsync(Uri url)
    {
        FakeLogCollector logs = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, "{}");
        using HttpRequestMessage request = CreateKeyedRequest(Connection);
        request.RequestUri = url;

        await SendAsync(request, mockServer, logs);

        Assert.Null(Assert.Single(mockServer.Seen).Header(RecordedAzuraCastClient.KeyHeader));
        FakeLogRecord record = Assert.Single(logs.GetSnapshot());
        Assert.Equal(1003, record.Id.Id);
        Assert.Equal(LogLevel.Warning, record.Level);
        Assert.Equal("AzuraCast.Api.Http.AzuraCastApiKeyHandler", record.Category);
        Assert.Contains("/api/station/1/files/directories", record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(HttpTestHost.Key, record.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("example", record.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnInternationalHostAndItsPunycodeFormAreTheSameOriginAsync()
    {
        FakeLogCollector logs = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, "{}");
        using HttpRequestMessage request = CreateKeyedRequest(HttpTestHost.CreateConnection(host: "b\u00fccher.example", apiKey: HttpTestHost.Key));
        request.RequestUri = new Uri("https://xn--bcher-kva.example/api/station/1/files/directories");

        await SendAsync(request, mockServer, logs);

        Assert.Equal(HttpTestHost.Key, Assert.Single(mockServer.Seen).Header(RecordedAzuraCastClient.KeyHeader));
        AssertDecision(logs, "with the API key");
    }

    [Fact]
    public async Task AConnectionWithoutAKeySendsNoKeyHeaderAsync()
    {
        FakeLogCollector logs = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, "{}");
        using HttpRequestMessage request = CreateKeyedRequest(HttpTestHost.CreateConnection(apiKey: null));

        await SendAsync(request, mockServer, logs);

        Assert.Null(Assert.Single(mockServer.Seen).Header(RecordedAzuraCastClient.KeyHeader));
        AssertDecision(logs, "without the API key, because the connection has none");
    }

    [Fact]
    public async Task AnAnonymousOperationSendsNoKeyEvenWithAKeyAsync()
    {
        FakeLogCollector logs = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, "{}");
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> builder = new(PublicApiOperations.GetStatus);
        using HttpRequestMessage request = builder.Build(Connection);

        await SendAsync(request, mockServer, logs);

        Assert.Null(Assert.Single(mockServer.Seen).Header(RecordedAzuraCastClient.KeyHeader));
        AssertDecision(logs, "without the API key, because the request sends none");
    }

    [Fact]
    public async Task AKeyHeaderThatAnotherHandlerSetIsRemovedWhenTheKeyIsWithheldAsync()
    {
        FakeLogCollector logs = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, "{}");
        using HttpRequestMessage request = CreateKeyedRequest(Connection);
        request.RequestUri = new Uri("https://other.example/api/x");
        request.Headers.Add(RecordedAzuraCastClient.KeyHeader, "FAKE-KEY-SET-ELSEWHERE");

        await SendAsync(request, mockServer, logs);

        Assert.Null(Assert.Single(mockServer.Seen).Header(RecordedAzuraCastClient.KeyHeader));
    }

    [Fact]
    public async Task ARequestWithoutAConnectionFailsBeforeItIsSentAsync()
    {
        FakeLogCollector logs = new();
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.OK, MediaTypeNames.Application.Json, "{}");
        using HttpRequestMessage request = new(HttpMethod.Get, $"https://{ResponseAnonymiser.Host}/api/status");

        await Assert.ThrowsAsync<InvalidOperationException>(async () => await SendAsync(request, mockServer, logs));

        Assert.Empty(mockServer.Seen);
    }

    private static void AssertDecision(FakeLogCollector logs, string decision)
    {
        FakeLogRecord record = Assert.Single(logs.GetSnapshot());
        Assert.Equal(2300, record.Id.Id);
        Assert.Equal(LogLevel.Debug, record.Level);
        Assert.EndsWith($" goes {decision}", record.Message, StringComparison.Ordinal);
    }

    private static HttpRequestMessage CreateKeyedRequest(AzuraCastConnection connection)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationFileDirectories> builder = new(StationsMediaOperations.GetStationFileDirectories);
        return builder.With("station_id", 1).Build(connection);
    }

    private static async Task SendAsync(HttpRequestMessage request, FakeHttpHandler server, FakeLogCollector logs)
    {
        using FakeLoggerProvider provider = new(logs);
        using ILoggerFactory factory = new LoggerFactory([provider]);
        using AzuraCastApiKeyHandler handler = new(factory) { InnerHandler = server };
        using HttpMessageInvoker invoker = new(handler, disposeHandler: false);

        using HttpResponseMessage response = await invoker.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.True(response.IsSuccessStatusCode);
    }
}
