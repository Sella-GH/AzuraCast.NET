using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The streamers of one station, their art, their broadcasts and their schedule.
/// </summary>
public interface IAzuraCastStationStreamersApi
{
    /// <summary>
    /// Lists the streamers of the station.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The streamers.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationStreamer>> ListAsync(AzuraCastStationStreamersListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the streamers of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationStreamer>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationStreamersListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The streamer.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<AzuraCastStationStreamer> GetAsync(long streamerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a streamer.
    /// </summary>
    /// <param name="request">The streamer to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created streamer, with the ID that the server chose.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// The server saves the schedule items of the request, but its answer lists none, so read the streamer with <see cref="GetAsync"/> for their IDs.
    /// </remarks>
    public Task<AzuraCastStationStreamer> CreateAsync(AzuraCastStationStreamerCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of a streamer that the request sets.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task UpdateAsync(long streamerId, AzuraCastStationStreamerUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the streamer.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// The server deletes the broadcasts of the streamer too and keeps their recording files.
    /// </remarks>
    public Task DeleteAsync(long streamerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the default art of a streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="content">The stream that holds the image file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the image file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the art.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server cannot read the file as an image, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadArtAsync(long streamerId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the default art of a streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the art.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task DeleteArtAsync(long streamerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the broadcasts of every streamer of the station.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The broadcasts.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationStreamerBroadcast>> ListAllBroadcastsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the broadcasts of every streamer of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationStreamerBroadcast>> ListAllBroadcastsPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the broadcasts of one streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The broadcasts.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationStreamerBroadcast>> ListBroadcastsAsync(long streamerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the broadcasts of one streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationStreamerBroadcast>> ListBroadcastsPageAsync(long streamerId, AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one broadcast of a streamer with its recording.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="broadcastId">The ID of the broadcast.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the broadcast.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> or <paramref name="broadcastId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such broadcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// The server finds the broadcast by its ID and ignores the ID of the streamer.
    /// </remarks>
    public Task DeleteBroadcastAsync(long streamerId, long broadcastId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the recording of one broadcast of a streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="broadcastId">The ID of the broadcast.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The recording, which the caller reads and then disposes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> or <paramref name="broadcastId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such broadcast.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The broadcast has no recording.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// The server finds the broadcast by its ID and ignores the ID of the streamer.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadBroadcastAsync(long streamerId, long broadcastId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs a batch action on broadcasts of a streamer.
    /// </summary>
    /// <param name="streamerId">The ID of the streamer.</param>
    /// <param name="request">The action and the IDs of the broadcasts it applies to.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The result of the batch, whose <see cref="AzuraCastGenericBatchResult.Success"/> is <see langword="true"/>, with the broadcasts that it changed.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="streamerId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with another error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server answered 200 with <c language="text">success</c> set to <see langword="false"/>, because a batch reports its failures in the body.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such streamer.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The request leaves out the broadcasts or the action, or names an unknown action, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// </remarks>
    public Task<AzuraCastGenericBatchResult> RunBroadcastsBatchAsync(long streamerId, AzuraCastStreamerBroadcastBatchRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the calendar events of the streamer schedule of the station.
    /// </summary>
    /// <param name="query">The range of the events, or <see langword="null"/> for the server's default range.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The events.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has streamers disabled.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station streamers</c>.
    /// The default range goes from two weeks before today to the end of today, so it holds no session after today.
    /// A streamer who is not active has no sessions in the list.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationScheduleStreamerEvent>> ListScheduleAsync(AzuraCastStationStreamersListScheduleQuery? query = null, CancellationToken cancellationToken = default);
}
