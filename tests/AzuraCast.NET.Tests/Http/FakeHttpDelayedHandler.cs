using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// Answers only when the test releases it, so the call does not complete synchronously.
/// </summary>
internal sealed class FakeHttpDelayedHandler : HttpMessageHandler
{
    private readonly TaskCompletionSource _released = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public void Release()
        => _released.TrySetResult();

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await _released.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
        return FakeHttpHandler.Json(HttpTestHost.StatusAnswer);
    }
}
