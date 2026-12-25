using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A handler of a consumer that sends a request again when the first attempt fails, and that notes before, between and after the attempts whether the request holds a cookie.
/// </summary>
internal sealed class FakeHttpRepeatingHandler : DelegatingHandler
{
    public List<bool> SawCookie { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        NoteCookie(request);
        try
        {
            return await base.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException)
        {
            NoteCookie(request);
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
            NoteCookie(request);
            return response;
        }
    }

    private void NoteCookie(HttpRequestMessage request)
        => SawCookie.Add(request.Headers.Contains("Cookie"));
}
