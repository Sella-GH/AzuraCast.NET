using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Public;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A consumer with a synchronisation context that blocks on a call must not deadlock, so no await of the library returns to the caller's context.
/// </summary>
public sealed class HttpSynchronisationContextTests
{
    [Fact]
    public async Task NoAwaitOfTheLibraryPostsToTheCallersContextAsync()
    {
        using HttpDelayedHandler server = new();
        using HttpTestHost host = new(server);
        HttpCountingSynchronisationContext context = new();

        await Task.Run
        (
            async () =>
            {
                SynchronizationContext.SetSynchronizationContext(context);
                try
                {
                    AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> request = new(PublicOperations.GetStatus);
                    Task<AzuraCastSystemStatus> call = host.Sender.SendAsync(connection: HttpTestHost.CreateConnection(), request: request, cancellationToken: TestContext.Current.CancellationToken);
                    Assert.False(call.IsCompleted);
                    server.Release();
                    AzuraCastSystemStatus status = await call.ConfigureAwait(false);
                    Assert.True(status.Online);
                }
                finally
                {
                    SynchronizationContext.SetSynchronizationContext(syncContext: null);
                }
            },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(0, context.Posts);
    }

    [Fact]
    public async Task AnAwaitWithoutConfigureAwaitDoesPostToTheContextAsync()
    {
        HttpCountingSynchronisationContext context = new();

        await Task.Run
        (
            async () =>
            {
                SynchronizationContext.SetSynchronizationContext(context);
                try
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(20), TimeProvider.System, TestContext.Current.CancellationToken);
                }
                finally
                {
                    SynchronizationContext.SetSynchronizationContext(syncContext: null);
                }
            },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.True(context.Posts is > 0);
    }
}
