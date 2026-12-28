using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Admin.Stations;

/// <summary>
/// The stations of the installation, which the administration creates, changes, clones and deletes.
/// </summary>
public interface IAzuraCastAdminStationsApi
{
    /// <summary>
    /// Lists the stations.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The stations with their full configuration.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStation>> ListAsync(AzuraCastAdminStationsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the stations.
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
    /// Needs the permission <c language="text">administer stations</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStation>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminStationsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one station.
    /// </summary>
    /// <param name="stationId">The ID of the station.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The station with its full configuration.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="stationId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// </remarks>
    public Task<AzuraCastStation> GetAsync(long stationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a station.
    /// </summary>
    /// <param name="request">The station to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created station.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// </remarks>
    public Task<AzuraCastStation> CreateAsync(AzuraCastStationCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a station.
    /// </summary>
    /// <param name="stationId">The ID of the station.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has stored the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="stationId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// A change of the media storage location empties the playlists, the queue and the song requests of the station.
    /// A change of the frontend type replaces all mount points, and turning HLS on or off replaces all HLS streams.
    /// </remarks>
    public Task UpdateAsync(long stationId, AzuraCastStationUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a station.
    /// </summary>
    /// <param name="stationId">The ID of the station.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the station.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="stationId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such station.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// The server also removes the storage locations that no other station uses.
    /// </remarks>
    public Task DeleteAsync(long stationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the storage locations that a station can use for its media, recordings and podcasts.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The options of each kind of storage location, by the name of the station property that takes the choice.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, IReadOnlyList<AzuraCastFormOption>>> ListStorageLocationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Clones a station and keeps the parts that the request names.
    /// </summary>
    /// <param name="stationId">The ID of the station to clone.</param>
    /// <param name="request">The name of the clone and the parts to keep.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has made the clone.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="stationId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such station, or the request sets no <see cref="AzuraCastStationCloneRequest.Parts"/>, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// Set <see cref="AzuraCastStationCloneRequest.Parts"/> to an empty list to clone none of the parts.
    /// Set <see cref="AzuraCastStationCloneRequest.Name"/> too, because AzuraCast names a clone without one <c language="text">- Copy</c>.
    /// </remarks>
    public Task CloneAsync(long stationId, AzuraCastStationCloneRequest request, CancellationToken cancellationToken = default);
}
