using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A handler of a consumer that notes whether it saw the API key, and that sends each request to another address when it is given one.
/// </summary>
internal sealed class FakeHttpTargetChangingHandler(Uri? target) : DelegatingHandler
{
    public List<bool> SawKey { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        lock (SawKey)
        {
            SawKey.Add(request.Headers.Contains(RecordedAzuraCastClient.KeyHeader));
        }

        if (target is not null)
            request.RequestUri = target;

        return await base.SendAsync(request, cancellationToken);
    }
}
