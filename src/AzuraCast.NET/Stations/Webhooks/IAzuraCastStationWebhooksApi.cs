using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// The webhooks of one station, which tell other services about what happens on the station.
/// </summary>
/// <remarks>
/// A webhook is read as the type that its <c language="text">type</c> names, such as <see cref="AzuraCastStationWebhookGeneric"/>, and one of a type that the library does not know is read as <see cref="AzuraCastStationWebhook"/>.
/// </remarks>
public interface IAzuraCastStationWebhooksApi
{
    /// <summary>
    /// Lists the webhooks of the station.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The webhooks.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationWebhook>> ListAsync(AzuraCastStationWebhooksListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the webhooks of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationWebhook>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationWebhooksListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one webhook of the station.
    /// </summary>
    /// <param name="webhookId">The ID of the webhook.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The webhook, as the type that it has.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="webhookId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such webhook.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// </remarks>
    public Task<AzuraCastStationWebhook> GetAsync(long webhookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a webhook of the station.
    /// </summary>
    /// <param name="request">The webhook to create. Use the request type of its webhook type.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The webhook that the server created.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// </remarks>
    public Task<AzuraCastStationWebhook> CreateAsync(AzuraCastStationWebhookCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of a webhook that the request sets.
    /// </summary>
    /// <param name="webhookId">The ID of the webhook.</param>
    /// <param name="request">The properties to change. Use the request type of the webhook type.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="webhookId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such webhook.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// A configuration in the request replaces the whole configuration of the webhook, so it needs every value that the webhook shall keep.
    /// </remarks>
    public Task UpdateAsync(long webhookId, AzuraCastStationWebhookUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a webhook of the station.
    /// </summary>
    /// <param name="webhookId">The ID of the webhook.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the webhook.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="webhookId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such webhook.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// </remarks>
    public Task DeleteAsync(long webhookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Duplicates a webhook of the station.
    /// </summary>
    /// <param name="webhookId">The ID of the webhook.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The copy of the webhook.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="webhookId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such webhook.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// The copy is disabled.
    /// </remarks>
    public Task<AzuraCastStationWebhook> CloneAsync(long webhookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Enables a webhook of the station that is disabled, or disables one that is enabled.
    /// </summary>
    /// <param name="webhookId">The ID of the webhook.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has switched the webhook.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="webhookId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such webhook.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// </remarks>
    public Task ToggleAsync(long webhookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a test dispatch of a webhook with the current now playing data of the station, which reaches the service that the webhook calls.
    /// </summary>
    /// <param name="webhookId">The ID of the webhook.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The location of the log of the dispatch, which <see cref="GetTestLogAsync"/> reads.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="webhookId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such webhook.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// The test stands for a changed song, so a webhook of the type mastodon or bluesky posts only when its triggers hold <see cref="AzuraCastWebhookTrigger.SongChanged"/> and that event has a message.
    /// The server does not test a retired type, and only the log says so.
    /// </remarks>
    public Task<AzuraCastTaskWithLog> TestAsync(long webhookId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the log of a test dispatch of a webhook.
    /// </summary>
    /// <param name="webhookId">The ID of the webhook.</param>
    /// <param name="logPath">The path of the log, as the <see cref="AzuraCastTaskWithLog.LogUrl"/> of the test ends.</param>
    /// <param name="position">The <see cref="AzuraCastLogContents.Position"/> of an earlier answer, to read only what the log gained since then, or <see langword="null"/> to read from the start of the log.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text of the log after the position, at most its last mebibyte, and the position that it ends at.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="logPath"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="webhookId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such webhook, or the server has no such log.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission, or the log belongs to another webhook.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station web hooks</c>.
    /// </remarks>
    public Task<AzuraCastLogContents> GetTestLogAsync(long webhookId, string logPath, long? position = null, CancellationToken cancellationToken = default);
}
