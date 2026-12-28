using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The playlists of one station: their settings, order, queue and schedule and their import and export.
/// </summary>
public interface IAzuraCastStationPlaylistsApi
{
    /// <summary>
    /// Lists the playlists of the station.
    /// </summary>
    /// <param name="query">The filters and how to search and sort the list, or <see langword="null"/> for every playlist in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The playlists.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationPlaylist>> ListAsync(AzuraCastStationPlaylistsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the playlists of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">The filters and how to search and sort the list, or <see langword="null"/> for every playlist in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationPlaylist>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationPlaylistsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one playlist.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The playlist.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastStationPlaylist> GetAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a playlist.
    /// </summary>
    /// <param name="request">The playlist to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created playlist.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// The server saves the schedule items of the request, but its answer lists none, so read the playlist with <see cref="GetAsync"/> for their IDs.
    /// </remarks>
    public Task<AzuraCastStationPlaylist> CreateAsync(AzuraCastStationPlaylistCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the settings of a playlist.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task UpdateAsync(long playlistId, AzuraCastStationPlaylistUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a playlist, which leaves its media files in the library.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the playlist.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task DeleteAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes every media file from a playlist, which leaves the playlist and the files.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has emptied the playlist.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist does not hold songs, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task ClearAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reshuffles a playlist, which resets its queue.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has reshuffled the playlist.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist holds neither songs nor playlists, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task ReshuffleAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Switches a playlist on when it is off and off when it is on.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has switched the playlist.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task ToggleAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clones a playlist with the parts that the body names.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist to clone.</param>
    /// <param name="request">The name of the clone and the parts to copy.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has made the clone.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task CloneAsync(long playlistId, AzuraCastPlaylistCloneRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the directories of the media library that a playlist can be applied to.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The playlist and the directories.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastStationPlaylistApplyTo> GetApplyToAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Applies a playlist to directories of the media library, so the media files in them play in the playlist.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="request">The directories and whether each gets a copy of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has applied the playlist.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist does not hold songs, and a directory of the request holds media files, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task UpdateApplyToAsync(long playlistId, AzuraCastStationPlaylistApplyToUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the media files of a sequential playlist in their order.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The items in their order.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist is no sequential playlist of songs, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationPlaylistOrderItem>> ListOrderAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the order of the media files of a sequential playlist.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="request">The new position of each item, by the ID of the item.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The positions of the request, which the server echoes, by the ID of the item.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist is no sequential playlist of songs, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, long>> UpdateOrderAsync(long playlistId, AzuraCastStationPlaylistOrderUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the member playlists of a group playlist.
    /// </summary>
    /// <param name="playlistId">The ID of the group playlist.</param>
    /// <param name="request">The playlists that become the members of the group.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the members.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist is no group, or a member is the group itself, belongs to another station or contains the group, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task UpdateMembersAsync(long playlistId, AzuraCastStationPlaylistMembersUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the media files that a playlist has queued to play next.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The queued items.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist does not hold songs, or it plays them in random order, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationPlaylistQueue>> ListQueueAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the media files that a playlist has queued to play next.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist does not hold songs, or it plays them in random order, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastStationPlaylistQueue>> ListQueuePageAsync(long playlistId, AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Empties the queue of a playlist, so the playlist starts a new cycle.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has emptied the queue.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist does not hold songs, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task ClearQueueAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the scheduled runs of the playlists of the station.
    /// </summary>
    /// <param name="query">The range of the events, or <see langword="null"/> for the server's default range.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The schedule entries.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// The list leaves out disabled playlists, jingle playlists and items that play only through a group.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationSchedulePlaylistEvent>> ListScheduleAsync(AzuraCastStationPlaylistsListScheduleQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exports a playlist as a PLS or M3U file.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="format">The format of the file, <c language="text">pls</c> or <c language="text">m3u</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="format"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The format is neither <c language="text">pls</c> nor <c language="text">m3u</c>, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastDownload> ExportAsync(long playlistId, string format, CancellationToken cancellationToken = default);

    /// <summary>
    /// Imports the entries of a PLS or M3U file into a playlist, which adds the media files that match them.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="content">The stream that holds the playlist file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the playlist file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The result, with the file that each entry matched.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist does not hold songs, and an entry of the file matches a media file, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastStationPlaylistImportResult> ImportAsync(long playlistId, Stream content, string fileName, string? mediaType = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exports the settings of one playlist, with its media references and schedule, as a JSON file.
    /// </summary>
    /// <param name="playlistId">The ID of the playlist.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="playlistId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such playlist.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastDownload> ExportConfigurationAsync(long playlistId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exports the settings of every playlist of the station as a JSON file.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastDownload> ExportAllConfigurationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Imports playlists from a JSON file that an export made.
    /// </summary>
    /// <param name="content">The stream that holds the JSON file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the JSON file to send.</param>
    /// <param name="namePrefix">The text that the server trims and puts, without a space after it, in front of the name of every imported playlist, or <see langword="null"/> for none.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The result, with the number of playlists, members and media links that the server created and its warnings.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected the file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastPlaylistConfigurationImportResult> ImportConfigurationAsync(Stream content, string fileName, string? namePrefix = null, string? mediaType = null, CancellationToken cancellationToken = default);
}
