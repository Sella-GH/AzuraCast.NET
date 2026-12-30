using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.Http;

/// <summary>
/// Adds the API key to a request, only when the request goes to the origin of its own connection and the operation sends a key.
/// </summary>
/// <remarks>
/// The handler reads the connection from the options of the request and from nowhere else, so one pipeline serves any number of servers and keys.
/// It takes the key off the request again when the send ends, so a handler in front of it that sends the same request again (a retry) never sees the key.
/// </remarks>
internal sealed class AzuraCastApiKeyHandler : DelegatingHandler
{
    internal const string HeaderName = "X-API-Key";
    private const string WithKey = "with the API key";
    private const string WithoutKeyOfRequest = "without the API key, because the request sends none";
    private const string WithoutKeyOfConnection = "without the API key, because the connection has none";

    private readonly ILogger<AzuraCastApiKeyHandler> _logger;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastApiKeyHandler"/> class.
    /// </summary>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    public AzuraCastApiKeyHandler(ILoggerFactory loggerFactory)
    {
        ArgumentNullException.ThrowIfNull(loggerFactory);

        _logger = loggerFactory.CreateLogger<AzuraCastApiKeyHandler>();
    }

    /// <inheritdoc/>
    /// <exception cref="System.InvalidOperationException">The request carries no connection.</exception>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return SendCoreAsync(request, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendCoreAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!request.Options.TryGetValue(AzuraCastRequestOptions.Connection, out AzuraCastConnection? connection))
            throw new InvalidOperationException("The request carries no AzuraCast connection.");

        request.Headers.Remove(HeaderName);
        bool added = false;
        bool sendsApiKey = request.Options.TryGetValue(AzuraCastRequestOptions.SendsApiKey, out bool sends) && sends;
        if (connection.ApiKey is not null && sendsApiKey)
        {
            if (AzuraCastOrigin.IsSame(connection.BaseAddress, request.RequestUri))
            {
                LogDecision(request, WithKey);
                added = request.Headers.TryAddWithoutValidation(HeaderName, connection.ApiKey);
            }
            else
            {
                _logger.KeyWithheldFromAnotherOrigin(request.Method, GetRequestPath(request));
            }
        }
        else
        {
            string decision = (sendsApiKey) ? WithoutKeyOfConnection : WithoutKeyOfRequest;

            LogDecision(request, decision);
        }

        try
        {
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            if (added)
                request.Headers.Remove(HeaderName);
        }
    }

    private static string GetRequestPath(HttpRequestMessage request)
        => (request.RequestUri is null) ? string.Empty : AzuraCastRequestPath.Get(request.RequestUri);

    private void LogDecision(HttpRequestMessage request, string decision)
    {
        if (_logger.IsEnabled(LogLevel.Debug))
            _logger.ApiKeyDecision(request.Method, GetRequestPath(request), decision);
    }
}
