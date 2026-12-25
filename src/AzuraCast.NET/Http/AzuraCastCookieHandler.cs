using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Http;

/// <summary>
/// Adds the cookie of a request to its header, only when the request goes to the origin of its own connection.
/// </summary>
/// <remarks>
/// The handler reads the cookie and the connection from the options of the request and from nowhere else, so one pipeline serves any number of servers and nothing is kept between calls.
/// It takes the cookie off the request again when the send ends and leaves the cookies of a handler in front of it as they were.
/// </remarks>
internal sealed class AzuraCastCookieHandler : DelegatingHandler
{
    internal const string HeaderName = "Cookie";

    /// <inheritdoc/>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return SendCoreAsync(request, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendCoreAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!request.Options.TryGetValue(AzuraCastRequestOptions.Cookie, out KeyValuePair<string, string> cookie) || !IsOnOriginOfConnection(request))
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

        string[] earlier = (request.Headers.NonValidated.TryGetValues(HeaderName, out HeaderStringValues values))
            ? [.. values]
            : [];

        request.Headers.TryAddWithoutValidation(HeaderName, $"{cookie.Key}={cookie.Value}");
        try
        {
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            request.Headers.Remove(HeaderName);
            if (earlier.Length is > 0)
                request.Headers.TryAddWithoutValidation(HeaderName, earlier);
        }
    }

    private static bool IsOnOriginOfConnection(HttpRequestMessage request)
        => request.Options.TryGetValue(AzuraCastRequestOptions.Connection, out AzuraCastConnection? connection) && AzuraCastOrigin.IsSame(connection.BaseAddress, request.RequestUri);
}
