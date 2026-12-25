using System;
using System.Collections.Generic;
using System.Net.Http;

namespace AzuraCast.Api.Http;

/// <summary>
/// The keys under which a request carries its connection and its kind in <see cref="System.Net.Http.HttpRequestMessage.Options"/>.
/// </summary>
internal static class AzuraCastRequestOptions
{
    /// <summary>
    /// Gets the key of the connection the request belongs to, which the key handler and <see cref="GetApiKey"/> read.
    /// </summary>
    public static HttpRequestOptionsKey<AzuraCastConnection> Connection { get; } = new("AzuraCast.Connection");

    /// <summary>
    /// Gets the key of the flag that tells whether the operation sends the API key.
    /// </summary>
    public static HttpRequestOptionsKey<bool> SendsApiKey { get; } = new("AzuraCast.SendsApiKey");

    /// <summary>
    /// Gets the key of the one cookie, by its name and value, that the cookie handler puts on a request, because the library keeps no cookies.
    /// </summary>
    public static HttpRequestOptionsKey<KeyValuePair<string, string>> Cookie { get; } = new("AzuraCast.Cookie");

    /// <summary>
    /// Gets the key of the flag that marks a request for an event stream, which the pipeline of the transfer client leaves without a total timeout.
    /// </summary>
    public static HttpRequestOptionsKey<bool> IsEventStream { get; } = new("AzuraCast.IsEventStream");

    /// <summary>
    /// Gets the key of the flag that marks a request of an unsafe method that has the same effect when it is sent again, such as a chunk of an upload before the last, which the pipeline of the transfer client retries like a safe one.
    /// </summary>
    public static HttpRequestOptionsKey<bool> IsRepeatable { get; } = new("AzuraCast.IsRepeatable");

    /// <summary>
    /// Gets the key of the transfer timeout of the client that sends an upload or a download, which the pipeline of the transfer client takes instead of its own, because the clients of connections and resolvers share one pipeline.
    /// </summary>
    public static HttpRequestOptionsKey<TimeSpan> TransferTimeout { get; } = new("AzuraCast.TransferTimeout");

    /// <summary>
    /// Gets the key of the flag that the sender sets on every message it sends, which tells the trace handler whether the <c language="text">Trace</c> records carry the raw data.
    /// </summary>
    public static HttpRequestOptionsKey<bool> LogSensitiveData { get; } = new("AzuraCast.LogSensitiveData");

    /// <summary>
    /// Gets the key of the limit of the client that sends the request, which the sender applies to the bodies that it reads.
    /// </summary>
    public static HttpRequestOptionsKey<long> MaxResponseContentBufferSize { get; } = new("AzuraCast.MaxResponseContentBufferSize");

    /// <summary>
    /// Gets the limit for the body of the answer of a request.
    /// </summary>
    /// <param name="request">The request that the sender sent.</param>
    /// <returns><see cref="System.Net.Http.HttpClient.MaxResponseContentBufferSize"/> of the client that sent it, or the default of that property, <see cref="int.MaxValue"/>, when the request names none.</returns>
    public static long GetMaxResponseContentBufferSize(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (request.Options.TryGetValue(MaxResponseContentBufferSize, out long limit)) ? limit : int.MaxValue;
    }

    /// <summary>
    /// Tells whether the sender asked for the raw data in the <c language="text">Trace</c> records of a request.
    /// </summary>
    /// <param name="request">The request that the sender sent.</param>
    /// <returns><see langword="true"/> when <see cref="AzuraCastClientOptions.LogSensitiveData"/>, or <see cref="AzuraCastSharedClientOptions.LogSensitiveData"/> for a shared client, was on when the sender sent it.</returns>
    public static bool IsSensitiveDataLogged(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return request.Options.TryGetValue(LogSensitiveData, out bool logSensitiveData) && logSensitiveData;
    }

    /// <summary>
    /// Gets the API key of the connection of a request, which no exception of the library repeats.
    /// </summary>
    /// <param name="request">The request that the sender sent.</param>
    /// <returns>The key, or <see langword="null"/> when the request carries no connection or its connection has none.</returns>
    public static string? GetApiKey(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (request.Options.TryGetValue(Connection, out AzuraCastConnection? connection))
            ? connection.ApiKey
            : null;
    }

    /// <summary>
    /// Gets the value of the cookie of a request, which no exception of the library repeats.
    /// </summary>
    /// <param name="request">The request that the sender sent.</param>
    /// <returns>The value, or <see langword="null"/> when the request carries no cookie.</returns>
    public static string? GetCookieValue(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (request.Options.TryGetValue(Cookie, out KeyValuePair<string, string> cookie)) ? cookie.Value : null;
    }

    /// <summary>
    /// Gets the API key that the <c language="text">Trace</c> records of a request must not carry.
    /// </summary>
    /// <param name="request">The request that the sender sent.</param>
    /// <returns>The key of the connection of the request while <see cref="IsSensitiveDataLogged"/> is <see langword="false"/> for it, otherwise <see langword="null"/>.</returns>
    public static string? GetHiddenApiKey(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (IsSensitiveDataLogged(request)) ? null : GetApiKey(request);
    }

    /// <summary>
    /// Gets the value of the cookie that the <c language="text">Trace</c> records of a request must not carry.
    /// </summary>
    /// <param name="request">The request that the sender sent.</param>
    /// <returns>The value of the cookie of the request while <see cref="IsSensitiveDataLogged"/> is <see langword="false"/> for it, otherwise <see langword="null"/>.</returns>
    public static string? GetHiddenCookieValue(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (IsSensitiveDataLogged(request)) ? null : GetCookieValue(request);
    }
}
