using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.Http;

/// <summary>
/// Follows the redirects of a download on the origin of its connection.
/// </summary>
/// <remarks>
/// A redirect is followed only when it stays on the origin that <see cref="AzuraCastOrigin"/> decides, and its request carries no key.
/// The sender supplies the send of a redirect, so the clients, the timeouts and the error mapping stay with it.
/// </remarks>
internal static class AzuraCastRedirectFollower
{
    /// <summary>
    /// The number of redirects that a download follows.
    /// </summary>
    internal const int MaxRedirects = 5;

    /// <summary>
    /// Follows the redirects of an answer, up to <see cref="MaxRedirects"/>, and returns the last answer.
    /// </summary>
    /// <param name="response">The answer to the original request, which this method disposes when it follows a redirect or fails.</param>
    /// <param name="original">The request that the caller made.</param>
    /// <param name="originalUri">The address of <paramref name="original"/>.</param>
    /// <param name="connection">The connection whose origin a redirect must stay on.</param>
    /// <param name="loggerFactory">The factory of the logger of this class, which is created only for an answer that redirects.</param>
    /// <param name="sendNext">Sends the request of a redirect and returns its answer when the headers arrive.</param>
    /// <returns>The last answer, whose request message is <paramref name="original"/>.</returns>
    public static async Task<HttpResponseMessage> FollowAsync(HttpResponseMessage response, HttpRequestMessage original, Uri originalUri, AzuraCastConnection connection, ILoggerFactory loggerFactory, Func<HttpRequestMessage, Task<HttpResponseMessage>> sendNext)
    {
        HttpResponseMessage current = response;
        Uri currentUri = originalUri;
        ILogger? logger = null;
        try
        {
            for (int hop = 0; hop is < MaxRedirects; hop++)
            {
                if (GetRedirectTarget(current, currentUri) is not { } target)
                    break;

                logger ??= loggerFactory.CreateLogger(typeof(AzuraCastRedirectFollower));
                if (!AzuraCastOrigin.IsSame(connection.BaseAddress, target))
                {
                    logger.RedirectToAnotherOriginNotFollowed(original.Method, AzuraCastRequestPath.Get(originalUri));
                    break;
                }

                LogHop(logger, original, currentUri, current.StatusCode, target, hop + 1);
                current.Dispose();
                using HttpRequestMessage next = new(original.Method, target);
                next.Options.Set(AzuraCastRequestOptions.Connection, connection);
                next.Options.Set(AzuraCastRequestOptions.SendsApiKey, value: false);
                if (original.Options.TryGetValue(AzuraCastRequestOptions.TransferTimeout, out TimeSpan transferTimeout))
                    next.Options.Set(AzuraCastRequestOptions.TransferTimeout, transferTimeout);

                current = await sendNext(next).ConfigureAwait(false);
                currentUri = target;
            }

            current.RequestMessage = original;
            return current;
        }
        catch
        {
            current.Dispose();
            throw;
        }
    }

    private static void LogHop(ILogger logger, HttpRequestMessage original, Uri currentUri, HttpStatusCode statusCode, Uri target, int hop)
    {
        if (logger.IsEnabled(LogLevel.Debug))
            logger.RedirectFollowed(original.Method, AzuraCastRequestPath.Get(currentUri), AzuraCastStatusCodes.ToNumber(statusCode), hop, MaxRedirects);

        if (logger.IsEnabled(LogLevel.Trace))
            logger.RedirectTarget(hop, original.Method, AzuraCastRequestPath.Get(currentUri), AzuraCastTraceFormat.Url(target, AzuraCastRequestOptions.IsSensitiveDataLogged(original), AzuraCastRequestOptions.GetHiddenApiKey(original), AzuraCastRequestOptions.GetHiddenCookieValue(original)));
    }

    private static bool IsRedirect(HttpStatusCode statusCode)
        => statusCode is HttpStatusCode.MovedPermanently or HttpStatusCode.Found or HttpStatusCode.SeeOther or HttpStatusCode.TemporaryRedirect or HttpStatusCode.PermanentRedirect;

    private static Uri? GetRedirectTarget(HttpResponseMessage response, Uri requestUri)
    {
        Uri? location = (IsRedirect(response.StatusCode)) ? response.Headers.Location : null;

        return (location?.IsAbsoluteUri is false) ? new Uri(requestUri, location) : location;
    }
}
