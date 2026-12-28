using System;

using Microsoft.Extensions.DependencyInjection;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// Plugs a <see cref="RecordedResponseHandler"/> into an <see cref="IHttpClientBuilder"/>.
/// </summary>
public static class RecordedResponseHandlerExtensions
{
    /// <param name="builder">The builder of the client.</param>
    extension(IHttpClientBuilder builder)
    {
        /// <summary>
        /// Makes the handler the primary handler of the client, so every handler above it in the pipeline stays in play.
        /// </summary>
        /// <param name="handler">The handler that answers every request of the client.</param>
        /// <returns>The same builder.</returns>
        public IHttpClientBuilder AddRecordedResponses(RecordedResponseHandler handler)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(handler);

            return builder.ConfigurePrimaryHttpMessageHandler(() => handler);
        }
    }
}
