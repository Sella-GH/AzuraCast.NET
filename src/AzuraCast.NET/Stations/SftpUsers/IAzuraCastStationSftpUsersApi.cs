using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Stations.SftpUsers;

/// <summary>
/// The SFTP users of one station, who upload media to the station by SFTP.
/// </summary>
public interface IAzuraCastStationSftpUsersApi
{
    /// <summary>
    /// Lists the SFTP users of the station.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The SFTP users.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or its media storage is not local.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station sftp users</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastSftpUser>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the SFTP users of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or its media storage is not local.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station sftp users</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastSftpUser>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one SFTP user of the station.
    /// </summary>
    /// <param name="sftpUserId">The ID of the SFTP user.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The SFTP user.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="sftpUserId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such SFTP user.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or its media storage is not local.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station sftp users</c>.
    /// </remarks>
    public Task<AzuraCastSftpUser> GetAsync(long sftpUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an SFTP user of the station.
    /// </summary>
    /// <param name="request">The SFTP user to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The SFTP user that the server created.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or its media storage is not local.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station sftp users</c>.
    /// </remarks>
    public Task<AzuraCastSftpUser> CreateAsync(AzuraCastSftpUserCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of an SFTP user that the request sets.
    /// </summary>
    /// <param name="sftpUserId">The ID of the SFTP user.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="sftpUserId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such SFTP user.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or its media storage is not local.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station sftp users</c>.
    /// </remarks>
    public Task UpdateAsync(long sftpUserId, AzuraCastSftpUserUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an SFTP user of the station.
    /// </summary>
    /// <param name="sftpUserId">The ID of the SFTP user.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the SFTP user.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="sftpUserId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such SFTP user.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or its media storage is not local.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station sftp users</c>.
    /// </remarks>
    public Task DeleteAsync(long sftpUserId, CancellationToken cancellationToken = default);
}
