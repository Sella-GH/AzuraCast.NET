using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Stations.HlsStreams;

/// <summary>
/// The HTTP Live Streaming (HLS) streams of one station, which the server offers next to its mount points.
/// </summary>
public interface IAzuraCastStationHlsStreamsApi
{
    /// <summary>
    /// Lists the HLS streams of the station.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The HLS streams.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or the station has HLS turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationHlsStream>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the HLS streams of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or the station has HLS turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationHlsStream>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one HLS stream of the station.
    /// </summary>
    /// <param name="hlsStreamId">The ID of the HLS stream.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The HLS stream.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="hlsStreamId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such HLS stream.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or the station has HLS turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// </remarks>
    public Task<AzuraCastStationHlsStream> GetAsync(long hlsStreamId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an HLS stream of the station.
    /// </summary>
    /// <param name="request">The HLS stream to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The HLS stream that the server created.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property, or the station has its maximum number of HLS streams.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or the station has HLS turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task<AzuraCastStationHlsStream> CreateAsync(AzuraCastStationHlsStreamCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of an HLS stream that the request sets.
    /// </summary>
    /// <param name="hlsStreamId">The ID of the HLS stream.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="hlsStreamId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such HLS stream.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or the station has HLS turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task UpdateAsync(long hlsStreamId, AzuraCastStationHlsStreamUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an HLS stream of the station.
    /// </summary>
    /// <param name="hlsStreamId">The ID of the HLS stream.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the HLS stream.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="hlsStreamId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such HLS stream.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off, or the station has HLS turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station mounts</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task DeleteAsync(long hlsStreamId, CancellationToken cancellationToken = default);
}
