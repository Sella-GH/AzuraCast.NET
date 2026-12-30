using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Admin.Backups;

/// <summary>
/// The backups of the installation.
/// </summary>
public interface IAzuraCastAdminBackupsApi
{
    /// <summary>
    /// Lists all backups.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The backups of every backup storage location.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer backups</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminBackup>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the backups.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer backups</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastAdminBackup>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts a manual backup.
    /// </summary>
    /// <param name="request">The storage location, the file name and whether to leave out the media.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The task, whose log URL ends in the name that <see cref="GetLogAsync"/> takes.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer backups</c>.
    /// The server needs a storage location of the type backup, which <see cref="Admin.StorageLocations.IAzuraCastAdminStorageLocationsApi.ListAsync"/> lists.
    /// The server makes the backup in the background, so the backup appears in <see cref="ListAsync"/> only when the log says it is complete.
    /// </remarks>
    public Task<AzuraCastTaskWithLog> RunAsync(AzuraCastAdminBackupRunCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the log of a backup run.
    /// </summary>
    /// <param name="logFile">The file name of the log, which is the last part of the log URL that <see cref="RunAsync"/> returns.</param>
    /// <param name="position">The <see cref="AzuraCastLogContents.Position"/> of an earlier answer, to read only what the log gained since then, or <see langword="null"/> to read from the start of the log.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text of the log after the position, at most its last mebibyte, and the position that it ends at.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="logFile"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such log.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer backups</c>.
    /// </remarks>
    public Task<AzuraCastLogContents> GetLogAsync(string logFile, long? position = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads a backup.
    /// </summary>
    /// <param name="pathEncoded">The encoded path of the backup, which is <see cref="AzuraCastAdminBackup.PathEncoded"/> of the backup in <see cref="ListAsync"/>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The backup file, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="pathEncoded"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such backup.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer backups</c>.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadAsync(string pathEncoded, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a backup.
    /// </summary>
    /// <param name="pathEncoded">The encoded path of the backup, which is <see cref="AzuraCastAdminBackup.PathEncoded"/> of the backup in <see cref="ListAsync"/>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the backup.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="pathEncoded"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such backup.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer backups</c>.
    /// </remarks>
    public Task DeleteAsync(string pathEncoded, CancellationToken cancellationToken = default);
}
