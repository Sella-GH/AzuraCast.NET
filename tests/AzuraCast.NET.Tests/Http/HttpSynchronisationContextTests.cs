using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;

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
        using FakeHttpDelayedHandler stubServer = new();
        using HttpTestHost host = new(stubServer);
        FakeHttpCountingSynchronisationContext mockContext = new();

        await Task.Run
        (
            async () =>
            {
                SynchronizationContext.SetSynchronizationContext(mockContext);
                try
                {
                    AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> request = new(PublicApiOperations.GetStatus);
                    Task<AzuraCastSystemStatus> call = host.Sender.SendAsync(connection: HttpTestHost.CreateConnection(), request: request, cancellationToken: TestContext.Current.CancellationToken);
                    Assert.False(call.IsCompleted);
                    stubServer.Release();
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

        Assert.Equal(0, mockContext.Posts);
    }

    [Fact]
    public async Task AnAwaitWithoutConfigureAwaitDoesPostToTheContextAsync()
    {
        FakeHttpCountingSynchronisationContext mockContext = new();

        await Task.Run
        (
            async () =>
            {
                SynchronizationContext.SetSynchronizationContext(mockContext);
                try
                {
                    // Continuations run asynchronously, so the end of the signal cannot run the rest of the await in place.
                    TaskCompletionSource signal = new(TaskCreationOptions.RunContinuationsAsynchronously);
                    Task continued = AwaitWithoutConfigureAwaitAsync(signal.Task);
                    signal.SetResult();
                    await continued.ConfigureAwait(false);
                }
                finally
                {
                    SynchronizationContext.SetSynchronizationContext(syncContext: null);
                }
            },
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.True(mockContext.Posts is > 0);
    }

    private static async Task AwaitWithoutConfigureAwaitAsync(Task signal)
        => await signal;
}
