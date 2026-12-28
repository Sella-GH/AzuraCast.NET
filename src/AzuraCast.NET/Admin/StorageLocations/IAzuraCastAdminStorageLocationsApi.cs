using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Admin.StorageLocations;

/// <summary>
/// The storage locations of the installation, where stations keep media and recordings and where backups go.
/// </summary>
public interface IAzuraCastAdminStorageLocationsApi
{
    /// <summary>
    /// Lists the storage locations.
    /// </summary>
    /// <param name="query">The filter, or <see langword="null"/> for every storage location.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The storage locations with their use.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer storage locations</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStorageLocation>> ListAsync(AzuraCastAdminStorageLocationsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the storage locations.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">The filter, or <see langword="null"/> for every storage location.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer storage locations</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStorageLocation>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminStorageLocationsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one storage location.
    /// </summary>
    /// <param name="storageLocationId">The ID of the storage location.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The storage location with its use.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="storageLocationId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such storage location.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer storage locations</c>.
    /// </remarks>
    public Task<AzuraCastStorageLocation> GetAsync(long storageLocationId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a storage location.
    /// </summary>
    /// <param name="request">The storage location to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created storage location.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer storage locations</c>.
    /// </remarks>
    public Task<AzuraCastStorageLocation> CreateAsync(AzuraCastStorageLocationCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a storage location.
    /// </summary>
    /// <param name="storageLocationId">The ID of the storage location.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has stored the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="storageLocationId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such storage location.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer storage locations</c>.
    /// </remarks>
    public Task UpdateAsync(long storageLocationId, AzuraCastStorageLocationUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a storage location.
    /// </summary>
    /// <param name="storageLocationId">The ID of the storage location.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the storage location.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="storageLocationId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">A station still uses the storage location, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such storage location.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer storage locations</c>.
    /// </remarks>
    public Task DeleteAsync(long storageLocationId, CancellationToken cancellationToken = default);
}
