using System;
using System.Buffers;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Maps an error answer to the <see cref="AzuraCastApiException"/> of its status, refined by AzuraCast's error type.
/// </summary>
/// <remarks>
/// The body is parsed only when its content type labels JSON, with a try-parse, so no body makes the mapper throw.
/// The message names the method, the path, the status, the error type and the message of a JSON error body, never the host, the query, the API key, the value of the cookie, the extra data or the text of a body that is not JSON.
/// The properties of the exception keep the server's text as it came, and <see cref="AzuraCastShownValues"/> holds that text without the secrets for <see cref="AzuraCastException.ToString"/>.
/// </remarks>
internal static class AzuraCastErrorMapper
{
    /// <summary>
    /// Reads the start of the answer's body and maps the answer to an exception.
    /// </summary>
    /// <param name="response">The error answer, whose request message names the method and the URI.</param>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    /// <param name="timeProvider">The clock that turns a <c language="text">Retry-After</c> date into a wait.</param>
    /// <param name="cancellationToken">The token that stops the read of the body, which carries the body timeout.</param>
    /// <returns>The exception to throw.</returns>
    /// <exception cref="System.ArgumentException">The answer has no request message or the request has no URI.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The connection failed while the body was read, and a read that fails after the headers throws an <see cref="System.IO.IOException"/> such as <see cref="System.Net.Http.HttpIOException"/>.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled while the body was read.</exception>
    public static Task<AzuraCastApiException> CreateAsync(HttpResponseMessage response, ILoggerFactory loggerFactory, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(loggerFactory);
        ArgumentNullException.ThrowIfNull(timeProvider);

        HttpRequestMessage request = response.RequestMessage ?? throw new ArgumentException("The response has no request message.", nameof(response));
        Uri requestUri = request.RequestUri ?? throw new ArgumentException("The request of the response has no URI.", nameof(response));

        return CreateCoreAsync(response, loggerFactory, timeProvider, request, requestUri, cancellationToken);
    }

    private static async Task<AzuraCastApiException> CreateCoreAsync(HttpResponseMessage response, ILoggerFactory loggerFactory, TimeProvider timeProvider, HttpRequestMessage request, Uri requestUri, CancellationToken cancellationToken)
    {
        byte[] buffer = ArrayPool<byte>.Shared.Rent(AzuraCastBodyReader.MaxBytes);
        try
        {
            int length = await AzuraCastBodyReader.ReadStartAsync(response.Content, buffer, cancellationToken).ConfigureAwait(false);
            TimeSpan? retryAfter = AzuraCastRetryAfter.Read(response.Headers.RetryAfter, timeProvider);
            return Create(loggerFactory, request.Method, requestUri, response.StatusCode, response.Content.Headers.ContentType?.MediaType, buffer.AsSpan(0, length), retryAfter, AzuraCastRequestOptions.GetApiKey(request), AzuraCastRequestOptions.GetCookieValue(request));
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    /// <summary>
    /// Maps an answer whose body is already read.
    /// </summary>
    /// <param name="loggerFactory">The factory of the logger of this class.</param>
    /// <param name="method">The HTTP method of the request.</param>
    /// <param name="requestUri">The URI of the request, of which only the path enters the exception.</param>
    /// <param name="statusCode">The HTTP status of the answer.</param>
    /// <param name="contentType">The media type of the answer, or <see langword="null"/> for none.</param>
    /// <param name="body">The start of the body.</param>
    /// <param name="retryAfter">The wait the server asked for, or <see langword="null"/> for none.</param>
    /// <param name="apiKey">The key of the connection of the request, which neither the message nor the excerpt carries, or <see langword="null"/> for none.</param>
    /// <param name="cookieValue">The value of the cookie of the request, which neither the message nor the excerpt carries, or <see langword="null"/> for none.</param>
    /// <returns>The exception to throw.</returns>
    public static AzuraCastApiException Create(ILoggerFactory loggerFactory, HttpMethod method, Uri requestUri, HttpStatusCode statusCode, string? contentType, ReadOnlySpan<byte> body, TimeSpan? retryAfter, string? apiKey = null, string? cookieValue = null)
    {
        ArgumentNullException.ThrowIfNull(loggerFactory);
        ArgumentNullException.ThrowIfNull(method);
        ArgumentNullException.ThrowIfNull(requestUri);

        ILogger logger = loggerFactory.CreateLogger(typeof(AzuraCastErrorMapper));
        string requestPath = AzuraCastRequestPath.Get(requestUri);
        int statusNumber = AzuraCastStatusCodes.ToNumber(statusCode);
        bool isJson = AzuraCastMediaType.IsJson(contentType);
        AzuraCastErrorBody? errorBody = (isJson) ? AzuraCastErrorBodyParser.Parse(body) : null;

        string Redact(string text)
            => AzuraCastRequestRedaction.Redact(text, requestUri, apiKey, cookieValue);

        string? excerpt = null;
        string? shownMessage = (errorBody is null) ? null : Redact(errorBody.Message);

        if (errorBody is null)
        {
            excerpt = AzuraCastResponseExcerpt.Create(body, requestUri, apiKey, cookieValue);
            if (!isJson && excerpt is not null)
                logger.ResponseNotJson(method, requestPath, statusNumber, contentType);
        }

        string? shownType = (errorBody?.Type is { } errorType)
            ? AzuraCastText.CollapseWhitespace(Redact(errorType), AzuraCastText.MaxMessageLength)
            : null;

        logger.ErrorResponseReceived(method, requestPath, statusNumber, shownType);

        string message = CreateMessage(method, requestPath, statusCode, shownType, shownMessage);
        AzuraCastErrorKind kind = Classify(statusCode, errorBody?.Type);
        AzuraCastShownValues shown = (errorBody is null)
            ? AzuraCastShownValues.ForContentType(contentType, requestUri, apiKey, cookieValue)
            : AzuraCastShownValues.ForErrorBody(errorBody, kind, shownType, shownMessage, Redact);

        AzuraCastErrorDetails details = new()
        {
            Kind = kind,
            Message = message,
            Method = method,
            RequestPath = requestPath,
            StatusCode = statusCode,
            ErrorType = errorBody?.Type,
            ErrorCode = errorBody?.Code,
            FormattedMessage = errorBody?.FormattedMessage,
            ExtraData = errorBody?.ExtraData ?? ReadOnlyDictionary<string, JsonElement>.Empty,
            ContentType = (errorBody is null) ? contentType : null,
            ResponseExcerpt = excerpt,
            ServerMessage = errorBody?.Message,
            RetryAfter = retryAfter,
            Shown = shown
        };

        return AzuraCastApiExceptionFactory.Create(details);
    }

    /// <summary>
    /// Chooses the subtype: AzuraCast's error type first where it is more precise than the status, then the status.
    /// </summary>
    /// <param name="statusCode">The HTTP status of the answer.</param>
    /// <param name="errorType">AzuraCast's error type, or <see langword="null"/> for none.</param>
    /// <returns>The kind of exception.</returns>
    internal static AzuraCastErrorKind Classify(HttpStatusCode statusCode, string? errorType)
        => errorType switch
        {
            "ValidationException" or "NotNormalizableValueException" => AzuraCastErrorKind.Validation,
            "StationUnsupportedException" => AzuraCastErrorKind.StationUnsupported,
            "NotLoggedInException" when statusCode is HttpStatusCode.Forbidden => AzuraCastErrorKind.Authentication,
            _ => ClassifyStatus(statusCode)
        };

    [SuppressMessage("Style", "IDE0072:Add missing cases", Justification = "HttpStatusCode is a long list of the framework, of which only these members choose a kind and no new one needs a decision here (2026-12-25).")]
    private static AzuraCastErrorKind ClassifyStatus(HttpStatusCode statusCode)
        => statusCode switch
        {
            HttpStatusCode.BadRequest => AzuraCastErrorKind.Validation,
            HttpStatusCode.Unauthorized => AzuraCastErrorKind.Authentication,
            HttpStatusCode.Forbidden => AzuraCastErrorKind.PermissionDenied,
            HttpStatusCode.NotFound => AzuraCastErrorKind.NotFound,
            HttpStatusCode.TooManyRequests => AzuraCastErrorKind.RateLimit,
            >= HttpStatusCode.InternalServerError => AzuraCastErrorKind.Server,
            _ => AzuraCastErrorKind.Api
        };

    private static string CreateMessage(HttpMethod method, string requestPath, HttpStatusCode statusCode, string? errorType, string? serverMessage)
    {
        string message = $"{AzuraCastRequestPath.Describe(method, requestPath)} answered {statusCode:D}";
        if (!string.IsNullOrEmpty(errorType))
            message = $"{message} ({errorType})";

        string shortened = (serverMessage is null)
            ? string.Empty
            : AzuraCastText.CollapseWhitespace(serverMessage, AzuraCastText.MaxMessageLength);

        string sentence = (shortened.Length is 0) ? message : $"{message}: {shortened}";

        return AzuraCastText.EndSentence(sentence);
    }
}
