using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Telemetry;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api;

/// <summary>
/// What every area class of a client holds: the source of its connections, the sender of its requests and the telemetry that measures both.
/// </summary>
/// <remarks>
/// A method of an area class checks its arguments, fills an <see cref="AzuraCastRequestBuilder{TBody, TResponse}"/> and hands it to the send method of the answer kind of its description.
/// That method resolves the connection only then, with the scope of the description, so an argument that the method or the builder refuses throws before the resolver runs.
/// The whole call, retries included, uses that one connection.
/// A send method measures the call from before the resolver runs until the caller gets the answer or the exception.
/// </remarks>
internal sealed class AzuraCastClientContext
{
    private readonly IAzuraCastConnectionResolver _resolver;
    private readonly ILogger<AzuraCastClientContext> _logger;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastClientContext"/> class.
    /// </summary>
    /// <param name="sender">The sender of the requests, which uses the named client of the library.</param>
    /// <param name="resolver">The source of the connection of each call.</param>
    /// <param name="telemetry">The spans and the duration metric of the calls.</param>
    public AzuraCastClientContext(AzuraCastHttpSender sender, IAzuraCastConnectionResolver resolver, AzuraCastTelemetry telemetry)
    {
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(resolver);
        ArgumentNullException.ThrowIfNull(telemetry);

        Sender = sender;
        Telemetry = telemetry;
        _resolver = resolver;
        _logger = sender.LoggerFactory.CreateLogger<AzuraCastClientContext>();
    }

    /// <summary>
    /// Gets the sender of the requests.
    /// </summary>
    public AzuraCastHttpSender Sender { get; }

    /// <summary>
    /// Gets the spans and the duration metric of the calls.
    /// </summary>
    public AzuraCastTelemetry Telemetry { get; }

#pragma warning disable RUL0012 // Without a listener the send methods pass on the task of the core method itself, so the telemetry allocates nothing (2026-12-25).
    /// <summary>
    /// Resolves the connection of a request whose answer is JSON data and sends it with <see cref="AzuraCastHttpSender.SendAsync{TBody, TResponse}"/>.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <typeparam name="TResponse">The type of the answer.</typeparam>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="request">The request to send, which holds every value of the call.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The answer.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with JSON.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task<TResponse> SendAsync<TBody, TResponse>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, TResponse> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (Telemetry.IsEnabled)
            ? Telemetry.MeasureAsync(request.Description, (Context: this, Station: station, Request: request), static (state, token) => state.Context.SendCoreAsync(state.Station, state.Request, token), cancellationToken)
            : SendCoreAsync(station, request, cancellationToken);
    }

    /// <summary>
    /// Resolves the connection of a request whose answer is JSON data that reports its own success, sends it with <see cref="AzuraCastHttpSender.SendAsync{TBody, TResponse}"/> and throws when the answer reports a failure.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <typeparam name="TResponse">The type of the answer.</typeparam>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="request">The request to send, which holds every value of the call.</param>
    /// <param name="failureReasons">Reads the answer: <see langword="null"/> for a success, otherwise the reasons that the answer lists, or an empty list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The answer, which reports a success.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="failureReasons"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with JSON.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="AzuraCastApiException">The answer reports a failure.</exception>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task<TResponse> SendCheckedAsync<TBody, TResponse>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, TResponse> request, Func<TResponse, IReadOnlyList<string>?> failureReasons, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(failureReasons);

        return (Telemetry.IsEnabled)
            ? Telemetry.MeasureAsync(request.Description, (Context: this, Station: station, Request: request, FailureReasons: failureReasons), static (state, token) => state.Context.SendCheckedCoreAsync(state.Station, state.Request, state.FailureReasons, token), cancellationToken)
            : SendCheckedCoreAsync(station, request, failureReasons, cancellationToken);
    }

    /// <summary>
    /// Resolves the connection of a request whose answer is the status object of the API and sends it with <see cref="AzuraCastHttpSender.SendStatusAsync{TBody}"/>.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="request">The request to send, which holds every value of the call.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The status.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with a status.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or with <c language="text">success</c> set to <see langword="false"/>, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task<AzuraCastStatus> SendStatusAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, AzuraCastStatus> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (Telemetry.IsEnabled)
            ? Telemetry.MeasureAsync(request.Description, (Context: this, Station: station, Request: request), static (state, token) => state.Context.SendStatusCoreAsync(state.Station, state.Request, token), cancellationToken)
            : SendStatusCoreAsync(station, request, cancellationToken);
    }

    /// <summary>
    /// Resolves the connection of a request whose answer is text and sends it with <see cref="AzuraCastHttpSender.SendTextAsync{TBody}"/>.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="request">The request to send, which holds every value of the call.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with text.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task<string> SendTextAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, string> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (Telemetry.IsEnabled)
            ? Telemetry.MeasureAsync(request.Description, (Context: this, Station: station, Request: request), static (state, token) => state.Context.SendTextCoreAsync(state.Station, state.Request, token), cancellationToken)
            : SendTextCoreAsync(station, request, cancellationToken);
    }

    /// <summary>
    /// Resolves the connection of a request whose answer carries nothing the library reads and sends it with <see cref="AzuraCastHttpSender.SendNoContentAsync{TBody}"/>.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="request">The request to send, which holds every value of the call.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has answered.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with nothing.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task SendNoContentAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, AzuraCastNoContent> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return (Telemetry.IsEnabled)
            ? Telemetry.MeasureAsync(request.Description, (Context: this, Station: station, Request: request), static (state, token) => state.Context.SendNoContentCoreAsync(state.Station, state.Request, token), cancellationToken)
            : SendNoContentCoreAsync(station, request, cancellationToken);
    }

    /// <summary>
    /// Resolves the connection of a request whose answer is a download or an image and sends it with <see cref="AzuraCastHttpSender.SendDownloadAsync{TBody}"/>.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="request">The request to send, which holds every value of the call.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException">The description of the request does not answer with a download.</exception>
    /// <exception cref="AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public Task<AzuraCastDownload> SendDownloadAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, AzuraCastBinaryContent> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

#pragma warning disable CA2000 // The caller disposes the download (2026-12-23).
        return (Telemetry.IsEnabled)
            ? Telemetry.MeasureAsync(request.Description, (Context: this, Station: station, Request: request), static (state, token) => state.Context.SendDownloadCoreAsync(state.Station, state.Request, token), cancellationToken)
            : SendDownloadCoreAsync(station, request, cancellationToken);
#pragma warning restore CA2000
    }
#pragma warning restore RUL0012

    /// <summary>
    /// Resolves the connection of a request and builds its absolute address without sending it, for an address that a caller opens or hands on.
    /// </summary>
    /// <typeparam name="TBody">The body type of the description.</typeparam>
    /// <typeparam name="TResponse">The answer type of the description.</typeparam>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="request">The request whose address to build, which holds every value of the call.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The address, which holds no key.</returns>
    /// <exception cref="System.InvalidOperationException">A required parameter is not set.</exception>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public async ValueTask<Uri> BuildUriAsync<TBody, TResponse>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, TResponse> request, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await ResolveAsync(station, request, cancellationToken).ConfigureAwait(false);
        return request.BuildUri(connection);
    }

    /// <summary>
    /// Asks the resolver for the connection of a call that no request builder describes, such as the live feed.
    /// </summary>
    /// <param name="scope">The area of the API that the call belongs to.</param>
    /// <param name="station">The station of the call, or <see langword="null"/> when it belongs to no station.</param>
    /// <param name="cancellationToken">The token of the caller.</param>
    /// <returns>The connection, which the whole call uses.</returns>
    /// <exception cref="AzuraCastConnectionException">The resolver threw or supplied no connection.</exception>
    /// <exception cref="System.OperationCanceledException">The caller cancelled.</exception>
    public async ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastOperationScope scope, AzuraCastStationRef? station, CancellationToken cancellationToken)
    {
        AzuraCastCallContext context = new() { Scope = scope, Station = station };
        AzuraCastConnection? connection;
        try
        {
            connection = await _resolver.ResolveAsync(context, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsResolverFailure(exception, in cancellationToken))
        {
            throw AzuraCastExceptionWrapper.CreateConnection(exception);
        }

        if (connection is null)
            throw AzuraCastExceptionWrapper.CreateConnection(new InvalidOperationException("The connection resolver supplied no connection."));

        _logger.ConnectionResolved(scope, station);
        return connection;
    }

    private async Task<TResponse> SendCoreAsync<TBody, TResponse>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, TResponse> request, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await ResolveAsync(station, request, cancellationToken).ConfigureAwait(false);
        return await Sender.SendAsync(connection, request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TResponse> SendCheckedCoreAsync<TBody, TResponse>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, TResponse> request, Func<TResponse, IReadOnlyList<string>?> failureReasons, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await ResolveAsync(station, request, cancellationToken).ConfigureAwait(false);
        TResponse result = await Sender.SendAsync(connection, request, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<string>? reasons = failureReasons(result);
        return (reasons is null) ? result : throw AzuraCastResultFailure.Create(request, connection, reasons);
    }

    private async Task<AzuraCastStatus> SendStatusCoreAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, AzuraCastStatus> request, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await ResolveAsync(station, request, cancellationToken).ConfigureAwait(false);
        return await Sender.SendStatusAsync(connection, request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> SendTextCoreAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, string> request, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await ResolveAsync(station, request, cancellationToken).ConfigureAwait(false);
        return await Sender.SendTextAsync(connection, request, cancellationToken).ConfigureAwait(false);
    }

    private async Task SendNoContentCoreAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, AzuraCastNoContent> request, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await ResolveAsync(station, request, cancellationToken).ConfigureAwait(false);
        await Sender.SendNoContentAsync(connection, request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<AzuraCastDownload> SendDownloadCoreAsync<TBody>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, AzuraCastBinaryContent> request, CancellationToken cancellationToken)
    {
        AzuraCastConnection connection = await ResolveAsync(station, request, cancellationToken).ConfigureAwait(false);
        return await Sender.SendDownloadAsync(connection, request, cancellationToken).ConfigureAwait(false);
    }

    private ValueTask<AzuraCastConnection> ResolveAsync<TBody, TResponse>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, TResponse> request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ResolveCoreAsync(station, request, cancellationToken);
    }

    private async ValueTask<AzuraCastConnection> ResolveCoreAsync<TBody, TResponse>(AzuraCastStationRef? station, AzuraCastRequestBuilder<TBody, TResponse> request, CancellationToken cancellationToken)
        => await ResolveAsync(request.Description.Scope, station, cancellationToken).ConfigureAwait(false);
}
