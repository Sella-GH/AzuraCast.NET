using System;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Serialization;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A send method refuses a request whose description answers with another kind than the method reads, before anything is sent.
/// </summary>
public sealed class HttpExpectedAnswerTests
{
    private const string OperationId = "testOperation";

    private static readonly AzuraCastConnection Connection = HttpTestHost.CreateConnection();

    [Fact]
    public async Task AJsonSendRefusesADescriptionThatAnswersWithTextAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("{}"));
        using HttpTestHost host = new(mockServer);
        AzuraCastRequestBuilder<AzuraCastNoContent, string> request = new(HttpTestDescriptions.Describe<string>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Text));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, mockServer, "Text", "Json");
    }

    [Fact]
    public async Task AStatusSendRefusesADescriptionThatAnswersWithJsonAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("{}"));
        using HttpTestHost host = new(mockServer);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> request = new(HttpTestDescriptions.Describe(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Json, AzuraCastJsonContext.Default.AzuraCastStatus));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendStatusAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, mockServer, "Json", "Status");
    }

    [Fact]
    public async Task ATextSendRefusesADescriptionThatAnswersWithADownloadAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("{}"));
        using HttpTestHost host = new(mockServer);
        AzuraCastRequestBuilder<AzuraCastNoContent, string> request = new(HttpTestDescriptions.Describe<string>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Binary));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendTextAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, mockServer, "Binary", "Text");
    }

    [Fact]
    public async Task ANoContentSendRefusesADescriptionThatAnswersWithTextAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("{}"));
        using HttpTestHost host = new(mockServer);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNoContent> request = new(HttpTestDescriptions.Describe<AzuraCastNoContent>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Text));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendNoContentAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, mockServer, "Text", "None");
    }

    [Fact]
    public async Task ADownloadSendRefusesADescriptionThatAnswersWithNothingAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("{}"));
        using HttpTestHost host = new(mockServer);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> request = new(HttpTestDescriptions.Describe<AzuraCastBinaryContent>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.None));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendDownloadAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, mockServer, "None", "Binary");
    }

    private static void AssertRefused(ArgumentException exception, FakeHttpHandler server, string answered, string expected)
    {
        Assert.Equal("request", exception.ParamName);
        Assert.Contains($"{OperationId} answers {answered}, not {expected}.", exception.Message, StringComparison.Ordinal);
        Assert.Empty(server.Seen);
    }
}
