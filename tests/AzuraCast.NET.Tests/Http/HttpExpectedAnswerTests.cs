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
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Json("{}"));
        using HttpTestHost host = new(server);
        AzuraCastRequestBuilder<AzuraCastNoContent, string> request = new(HttpTestDescriptions.Describe<string>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Text));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, server, "Text", "Json");
    }

    [Fact]
    public async Task AStatusSendRefusesADescriptionThatAnswersWithJsonAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Json("{}"));
        using HttpTestHost host = new(server);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> request = new(HttpTestDescriptions.Describe(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Json, AzuraCastJsonContext.Default.AzuraCastStatus));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendStatusAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, server, "Json", "Status");
    }

    [Fact]
    public async Task ATextSendRefusesADescriptionThatAnswersWithADownloadAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Json("{}"));
        using HttpTestHost host = new(server);
        AzuraCastRequestBuilder<AzuraCastNoContent, string> request = new(HttpTestDescriptions.Describe<string>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Binary));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendTextAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, server, "Binary", "Text");
    }

    [Fact]
    public async Task ANoContentSendRefusesADescriptionThatAnswersWithTextAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Json("{}"));
        using HttpTestHost host = new(server);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNoContent> request = new(HttpTestDescriptions.Describe<AzuraCastNoContent>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.Text));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendNoContentAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, server, "Text", "None");
    }

    [Fact]
    public async Task ADownloadSendRefusesADescriptionThatAnswersWithNothingAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Json("{}"));
        using HttpTestHost host = new(server);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> request = new(HttpTestDescriptions.Describe<AzuraCastBinaryContent>(OperationId, HttpMethod.Get, "/status", AzuraCastResponseKind.None));

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await host.Sender.SendDownloadAsync(Connection, request, TestContext.Current.CancellationToken));

        AssertRefused(exception, server, "None", "Binary");
    }

    private static void AssertRefused(ArgumentException exception, HttpFakeHandler server, string answered, string expected)
    {
        Assert.Equal("request", exception.ParamName);
        Assert.Contains($"{OperationId} answers {answered}, not {expected}.", exception.Message, StringComparison.Ordinal);
        Assert.Empty(server.Seen);
    }
}
