using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A handler of a consumer that answers every request by itself and leaves the request out of its answer.
/// </summary>
/// <param name="status">The status of every answer.</param>
internal sealed class FakeHttpAnsweringHandler(HttpStatusCode status) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(new HttpResponseMessage(status));
}
