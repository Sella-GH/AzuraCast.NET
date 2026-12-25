using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A handler of a consumer that puts a cookie of its own on each request and notes the cookies that the request holds once it was sent.
/// </summary>
internal sealed class FakeHttpCookieAddingHandler(string cookie) : DelegatingHandler
{
    public List<string> CookiesAfterwards { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.TryAddWithoutValidation("Cookie", cookie);
        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
        CookiesAfterwards.AddRange(request.Headers.GetValues("Cookie"));
        return response;
    }
}
