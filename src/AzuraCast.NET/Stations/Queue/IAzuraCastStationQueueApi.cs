using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Stations.Queue;

/// <summary>
/// The queue of the songs that one station plays next.
/// </summary>
public interface IAzuraCastStationQueueApi
{
    /// <summary>
    /// Lists the items of the queue of the station.
    /// </summary>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The queue items in the order they play.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationQueueItem>> ListAsync(AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the items of the queue of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationQueueItem>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationQueueListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes one item from the queue of the station.
    /// </summary>
    /// <param name="queueItemId">The ID of the queue item.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the queue item.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="queueItemId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such queue item.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// AzuraCast sends no ID of a queue item, so the ID is the last segment of the link <c language="text">self</c> in <see cref="AzuraCastStationQueueItem.Links"/>.
    /// </remarks>
    public Task DeleteAsync(long queueItemId, CancellationToken cancellationToken = default);
}
