using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.NET.Testing;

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
        using HttpFakeHandler server = RootTestKit.CreateDirectoriesServer();
        using HttpTargetChangingHandler moving = new(new Uri("https://elsewhere.example/api/station/1/files/directories"));
        using HttpTestHost host = new(server, configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => moving));

        await host.SendDirectoriesAsync(HttpTestHost.CreateConnection(), 1);

        Assert.Equal([false], moving.SawKey);
        HttpSeenRequest request = Assert.Single(server.Seen);
        Assert.Equal("elsewhere.example", request.Uri.Host);
        Assert.Null(request.Header(RecordedAzuraCastClient.KeyHeader));
        Assert.Contains(host.Logs.GetSnapshot(), static record => record.Id.Id is 1003);
    }

    [Fact]
    public async Task AHandlerOnTheTransferClientDoesNotSeeTheKeyEitherAsync()
    {
        using HttpFakeHandler server = HttpFakeHandler.Answering(static _ => HttpFakeHandler.Respond(HttpStatusCode.OK, RecordedKit.AudioType, "x"));
        using HttpTargetChangingHandler moving = new(new Uri($"https://elsewhere.example{HttpTestHost.DownloadPath}"));
        using HttpTestHost host = new(server, configureBuilders: builders => builders.Transfer.AddHttpMessageHandler(() => moving));

        await using AzuraCastDownload download = await host.DownloadAsync();

        Assert.Equal([false], moving.SawKey);
        Assert.Null(Assert.Single(server.Seen).Header(RecordedAzuraCastClient.KeyHeader));
    }

    [Fact]
    public async Task AnErrorThatAHandlerAnswersByItselfIsAnApiExceptionAsync()
    {
        using HttpFakeHandler server = RootTestKit.CreateDirectoriesServer();
        using HttpAnsweringHandler answering = new(HttpStatusCode.NotFound);
        using HttpTestHost host = new(server, configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => answering));

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await host.SendDirectoriesAsync(HttpTestHost.CreateConnection(), 1));

        Assert.Equal("/api/station/1/files/directories", exception.RequestPath);
        Assert.Empty(server.Seen);
    }

    [Fact]
    public async Task TheKeyHandlerRunsAgainForEveryAttemptOfTheResilienceRetryAsync()
    {
        int calls = 0;
        using HttpFakeHandler server = HttpFakeHandler.Answering(_ => (Interlocked.Increment(ref calls) is < 3)
            ? HttpFakeHandler.CreateUnavailable()
            : HttpFakeHandler.Json(RootTestKit.Directories));

        using HttpTargetChangingHandler observer = new(target: null);
        using HttpTestHost host = new(server, configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => observer));

        await host.SendDirectoriesAsync(HttpTestHost.CreateConnection(), 1);

        Assert.Equal(3, server.Seen.Count);
        Assert.All(server.Seen, static request => Assert.Equal(HttpTestHost.Key, request.Header(RecordedAzuraCastClient.KeyHeader)));
        Assert.Equal([false, false, false], observer.SawKey);
    }
}
