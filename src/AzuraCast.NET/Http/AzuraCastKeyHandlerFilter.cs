using System;

using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.Http;

/// <summary>
/// Appends the key handler, the cookie handler and the trace handler to the clients of the library, after every handler that a consumer added, so no consumer handler sees the request header of the key or of the cookie or can send it to another origin.
/// </summary>
/// <remarks>
/// The three handlers are the innermost ones, so the resilience pipeline runs them again for each attempt, and the trace handler sees the headers that the two others added and hides them while the switch is off.
/// </remarks>
internal sealed class AzuraCastKeyHandlerFilter : IHttpMessageHandlerBuilderFilter
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly TimeProvider _timeProvider;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastKeyHandlerFilter"/> class.
    /// </summary>
    /// <param name="loggerFactory">The factory of the logger of the library's category.</param>
    /// <param name="timeProvider">The clock of the trace handler, or <see langword="null"/> for the system clock when the host registers none.</param>
    public AzuraCastKeyHandlerFilter(ILoggerFactory loggerFactory, TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(loggerFactory);

        _loggerFactory = loggerFactory;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <inheritdoc/>
    public Action<HttpMessageHandlerBuilder> Configure(Action<HttpMessageHandlerBuilder> next)
    {
        ArgumentNullException.ThrowIfNull(next);

        return builder =>
        {
            next(builder);
            if (builder.Name is null || !AzuraCastHttpClientNames.IsLibraryClient(builder.Name))
                return;

            builder.AdditionalHandlers.Add(new AzuraCastApiKeyHandler(_loggerFactory));
            builder.AdditionalHandlers.Add(new AzuraCastCookieHandler());
            builder.AdditionalHandlers.Add(new AzuraCastTraceHandler(_loggerFactory, _timeProvider));
        };
    }
}
