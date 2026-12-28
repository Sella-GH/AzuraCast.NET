using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A handler that a consumer adds to the clients of the library: it runs before the key handler, so it never sees the key and cannot send it elsewhere.
/// </summary>
public sealed class HttpConsumerHandlerTests
{
    [Fact]
    public async Task AHandlerThatMovesTheRequestToAnotherOriginDoesNotGetTheKeySentThereAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        using FakeHttpTargetChangingHandler mockMoving = new(new Uri("https://elsewhere.example/api/station/1/files/directories"));
        using HttpTestHost host = new(mockServer, configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => mockMoving));

        await host.SendDirectoriesAsync(HttpTestHost.CreateConnection(), 1);

        Assert.Equal([false], mockMoving.SawKey);
        HttpSeenRequest request = Assert.Single(mockServer.Seen);
        Assert.Equal("elsewhere.example", request.Uri.Host);
        Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Contains(host.Logs.GetSnapshot(), static record => record.Id.Id is 1003);
    }

    [Fact]
    public async Task AHandlerOnTheTransferClientDoesNotSeeTheKeyEitherAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Respond(HttpStatusCode.OK, RecordedKit.AudioType, "x"));
        using FakeHttpTargetChangingHandler mockMoving = new(new Uri($"https://elsewhere.example{HttpTestHost.DownloadPath}"));
        using HttpTestHost host = new(mockServer, configureBuilders: builders => builders.Transfer.AddHttpMessageHandler(() => mockMoving));

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Equal([false], mockMoving.SawKey);
        Assert.Null(Assert.Single(mockServer.Seen).Header(RecordedAzuraCastClient.KeyHeader));
    }

    [Fact]
    public async Task AnErrorThatAHandlerAnswersByItselfIsAnApiExceptionAsync()
    {
        using FakeHttpHandler mockServer = RootTestKit.CreateDirectoriesServer();
        using FakeHttpAnsweringHandler stubAnswering = new(HttpStatusCode.NotFound);
        using HttpTestHost host = new(mockServer, configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => stubAnswering));

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await host.SendDirectoriesAsync(HttpTestHost.CreateConnection(), 1));

        Assert.Equal("/api/station/1/files/directories", exception.RequestPath);
        Assert.Empty(mockServer.Seen);
    }

    [Fact]
    public async Task TheKeyHandlerRunsAgainForEveryAttemptOfTheResilienceRetryAsync()
    {
        int calls = 0;
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(_ => (Interlocked.Increment(ref calls) is < 3)
            ? FakeHttpHandler.CreateUnavailable()
            : FakeHttpHandler.Json(RootTestKit.Directories));

        using FakeHttpTargetChangingHandler mockObserver = new(target: null);
        using HttpTestHost host = new(mockServer, configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => mockObserver));

        await host.SendDirectoriesAsync(HttpTestHost.CreateConnection(), 1);

        Assert.Equal(3, mockServer.Seen.Count);
        Assert.All(mockServer.Seen, static request => Assert.Equal(HttpTestHost.Key, request.Header(RecordedAzuraCastClient.KeyHeader)));
        Assert.Equal([false, false, false], mockObserver.SawKey);
    }
}
