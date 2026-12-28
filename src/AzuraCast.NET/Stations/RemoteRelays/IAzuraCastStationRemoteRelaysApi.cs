using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Stations.RemoteRelays;

/// <summary>
/// The remote relays of one station: the streams of another server that the station offers to its listeners.
/// </summary>
public interface IAzuraCastStationRemoteRelaysApi
{
    /// <summary>
    /// Lists the remote relays of the station.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The remote relays.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station remotes</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationRemote>> ListAsync(AzuraCastStationRemoteRelaysListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the remote relays of the station.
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
    /// Needs the station permission <c language="text">manage station remotes</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationRemote>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationRemoteRelaysListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one remote relay of the station.
    /// </summary>
    /// <param name="relayId">The ID of the remote relay.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The remote relay.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="relayId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such remote relay.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission, or AzuraRelay manages the remote relay.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station remotes</c>.
    /// </remarks>
    public Task<AzuraCastStationRemote> GetAsync(long relayId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a remote relay of the station.
    /// </summary>
    /// <param name="request">The remote relay to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The remote relay that the server created.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station remotes</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task<AzuraCastStationRemote> CreateAsync(AzuraCastStationRemoteCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of a remote relay that the request sets.
    /// </summary>
    /// <param name="relayId">The ID of the remote relay.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="relayId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such remote relay.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission, or AzuraRelay manages the remote relay.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station remotes</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task UpdateAsync(long relayId, AzuraCastStationRemoteUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a remote relay of the station.
    /// </summary>
    /// <param name="relayId">The ID of the remote relay.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the remote relay.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="relayId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such remote relay.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission, or AzuraRelay manages the remote relay.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station remotes</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task DeleteAsync(long relayId, CancellationToken cancellationToken = default);
}
