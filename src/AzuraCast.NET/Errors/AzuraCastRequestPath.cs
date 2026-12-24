using System;
using System.Net.Http;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Describes a request by its method and path, never by its host or query.
/// </summary>
internal static class AzuraCastRequestPath
{
    /// <summary>
    /// Gets the path of a request URI without host and query.
    /// </summary>
    /// <param name="requestUri">The URI of the request, absolute or relative.</param>
    /// <returns>The path, such as <c language="text">/api/station/1</c>.</returns>
    public static string Get(Uri requestUri)
    {
        ArgumentNullException.ThrowIfNull(requestUri);

        if (requestUri.IsAbsoluteUri)
            return requestUri.AbsolutePath;

        string text = requestUri.OriginalString;
        int end = text.AsSpan().IndexOfAny('?', '#');
        return (end is < 0) ? text : text[..end];
    }

    /// <summary>
    /// Gets the method and the path of a request as one phrase, such as <c language="text">GET /api/station/1</c>.
    /// </summary>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestUri">The URI of the request.</param>
    /// <returns>The phrase.</returns>
    public static string Describe(HttpMethod method, Uri requestUri)
        => Describe(method, Get(requestUri));

    /// <summary>
    /// Gets the method and an already extracted path of a request as one phrase, such as <c language="text">GET /api/station/1</c>.
    /// </summary>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestPath">The path of the request, as <see cref="Get(Uri)"/> returns it.</param>
    /// <returns>The phrase.</returns>
    public static string Describe(HttpMethod method, string requestPath)
    {
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(requestPath);

        return $"{method.Method} {requestPath}";
    }
}
