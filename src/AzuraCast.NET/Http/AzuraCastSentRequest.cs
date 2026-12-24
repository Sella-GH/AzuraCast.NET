using System;
using System.Net.Http;

namespace AzuraCast.Api.Http;

/// <summary>
/// A request that was sent and its response, which are disposed together.
/// </summary>
internal sealed class AzuraCastSentRequest : IDisposable
{
    public required HttpRequestMessage Message { get; init; }
    public required HttpResponseMessage Response { get; init; }

    public void Dispose()
    {
        Response.Dispose();
        Message.Dispose();
    }
}
