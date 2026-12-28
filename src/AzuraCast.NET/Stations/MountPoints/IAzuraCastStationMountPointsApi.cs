using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Stations.MountPoints;

/// <summary>
/// The mount points of one station: the streams that listeners tune in to.
/// </summary>
public interface IAzuraCastStationMountPointsApi
{
    /// <summary>
    /// Lists the mount points of the station.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The mount points.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// Only a key with the station permission <c language="text">manage station broadcasting</c> reads or changes the custom listen URL and the frontend configuration.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationMount>> ListAsync(AzuraCastStationMountPointsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the mount points of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// Only a key with the station permission <c language="text">manage station broadcasting</c> reads or changes the custom listen URL and the frontend configuration.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationMount>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationMountPointsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one mount point of the station.
    /// </summary>
    /// <param name="mountId">The ID of the mount point.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The mount point.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mountId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such mount point.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// Only a key with the station permission <c language="text">manage station broadcasting</c> reads or changes the custom listen URL and the frontend configuration.
    /// </remarks>
    public Task<AzuraCastStationMount> GetAsync(long mountId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a mount point of the station.
    /// </summary>
    /// <param name="request">The mount point to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The mount point that the server created.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property, or the station has its maximum number of mount points.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart.
    /// Only a key with the station permission <c language="text">manage station broadcasting</c> reads or changes the custom listen URL and the frontend configuration.
    /// </remarks>
    public Task<AzuraCastStationMount> CreateAsync(AzuraCastStationMountCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of a mount point that the request sets.
    /// </summary>
    /// <param name="mountId">The ID of the mount point.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mountId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such mount point.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart.
    /// Only a key with the station permission <c language="text">manage station broadcasting</c> reads or changes the custom listen URL and the frontend configuration.
    /// </remarks>
    public Task UpdateAsync(long mountId, AzuraCastStationMountUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a mount point of the station.
    /// </summary>
    /// <param name="mountId">The ID of the mount point.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the mount point.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mountId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such mount point.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task DeleteAsync(long mountId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the intro track of a mount point, which the server plays to each listener who connects.
    /// </summary>
    /// <param name="mountId">The ID of the mount point.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The intro track, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mountId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such mount point, or the mount point has no intro.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadIntroAsync(long mountId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads the intro track of a mount point, which replaces the one that exists.
    /// </summary>
    /// <param name="mountId">The ID of the mount point.</param>
    /// <param name="content">The stream that holds the audio file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the audio file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the intro.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mountId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such mount point.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart, unless the file replaces an intro with the same file name extension.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadIntroAsync(long mountId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the intro track of a mount point.
    /// </summary>
    /// <param name="mountId">The ID of the mount point.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the intro.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mountId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such mount point.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The frontend of the station does not support mount points.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task DeleteIntroAsync(long mountId, CancellationToken cancellationToken = default);
}
