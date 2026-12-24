using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net;
using System.Text.Json;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Creates the exception for an answer that is a 200 and says in its body that the operation failed, as a failed batch does.
/// </summary>
internal static class AzuraCastResultFailure
{
    /// <summary>
    /// Creates the exception for a result whose <c language="text">success</c> is <see langword="false"/>.
    /// </summary>
    /// <typeparam name="TBody">The body type of the request.</typeparam>
    /// <typeparam name="TResponse">The answer type of the request.</typeparam>
    /// <param name="builder">The builder of the request that was sent, which names the method and the path.</param>
    /// <param name="connection">The connection that the request was sent through.</param>
    /// <param name="reasons">The reasons that the result lists, or an empty list.</param>
    /// <returns>The exception to throw, whose message names the method, the path and the reasons, never the host or the API key.</returns>
    /// <exception cref="System.InvalidOperationException">The request lacks a parameter that the description needs.</exception>
    public static AzuraCastApiException Create<TBody, TResponse>(AzuraCastRequestBuilder<TBody, TResponse> builder, AzuraCastConnection connection, IReadOnlyList<string> reasons)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(reasons);

        Uri requestUri = builder.BuildUri(connection);
        string requestPath = AzuraCastRequestPath.Get(requestUri);
        string reason = AzuraCastText.CollapseWhitespace(AzuraCastRequestRedaction.Redact(string.Join(", ", reasons), requestUri, connection.ApiKey), AzuraCastText.MaxMessageLength);
        string summary = $"{AzuraCastRequestPath.Describe(builder.Description.Method, requestPath)} answered {HttpStatusCode.OK:D} with success set to false";
        string message = (reason.Length is 0) ? summary : $"{summary}: {reason}";

        AzuraCastErrorDetails details = new()
        {
            Kind = AzuraCastErrorKind.Api,
            Message = AzuraCastText.EndSentence(message),
            Method = builder.Description.Method,
            RequestPath = requestPath,
            StatusCode = HttpStatusCode.OK,
            ExtraData = ReadOnlyDictionary<string, JsonElement>.Empty
        };

        return AzuraCastApiExceptionFactory.Create(details);
    }
}
