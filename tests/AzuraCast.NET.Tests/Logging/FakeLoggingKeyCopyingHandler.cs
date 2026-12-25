using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// A handler of a consumer that copies the API key into a header of its own.
/// </summary>
internal sealed class FakeLoggingKeyCopyingHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.TryAddWithoutValidation("X-Copy", HttpTestHost.Key);
        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
