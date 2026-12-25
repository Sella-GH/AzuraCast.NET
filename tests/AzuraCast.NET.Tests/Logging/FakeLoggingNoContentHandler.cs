using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// Answers every request with 204 and no body.
/// </summary>
internal sealed class FakeLoggingNoContentHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
}
