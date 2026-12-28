using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The debugging tools of the installation: the caches, the message queues, the synchronised tasks and the diagnostics of each station.
/// </summary>
public interface IAzuraCastAdminDebuggingApi
{
    /// <summary>
    /// Lists the message queues with the number of messages in each.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The queues.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminDebugQueue>> ListQueuesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears the application cache, which is held in Redis.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has cleared the cache.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task ClearCacheAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears one message queue and drops the messages that wait in it.
    /// </summary>
    /// <param name="queue">The name of the queue: <c language="text">high_priority</c>, <c language="text">normal_priority</c>, <c language="text">low_priority</c>, <c language="text">media</c> or <c language="text">backup</c>. <see cref="ListQueuesAsync"/> reports them.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has cleared the queue.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="queue"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The queue name is unknown, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task ClearQueueAsync(string queue, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the synchronised tasks with their schedule and their last and next run.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The tasks.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminDebugSyncTask>> ListSyncTasksAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs one synchronised task now.
    /// </summary>
    /// <param name="task">The name of the task, as <see cref="ListSyncTasksAsync"/> reports it.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The log of the run.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="task"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// The name <c language="text">all</c> runs every task.
    /// A name that matches no task makes the server answer with the error <c language="text">Task not found.</c>, which the call reports as an <see cref="Errors.AzuraCastException"/> and which runs nothing.
    /// </remarks>
    public Task<AzuraCastAdminDebugLogResult> RunSyncTaskAsync(string task, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the stations with the debugging links of each.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The stations.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminDebugStation>> ListStationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates the raw Now Playing data of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The log of the run.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such station, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminDebugLogResult> RunStationNowPlayingAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates the next song that the AutoDJ of a station plays.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The log of the run.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such station, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// The server answers with an error when the queue of the station has nothing to play.
    /// </remarks>
    public Task<AzuraCastAdminDebugLogResult> RunStationNextSongAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears the upcoming song queue of a station and builds a new one.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The log of the run.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such station, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminDebugLogResult> ClearStationQueueAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears the AutoCue values that Liquidsoap computed for the media of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has cleared the values.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such station, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task ClearStationComputedAutoCueAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs the media sync of a station without skipping the clean-up when its storage shows no files.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The log of the run.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such station, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// The clean-up deletes the media records whose files the storage no longer shows.
    /// </remarks>
    public Task<AzuraCastAdminDebugLogResult> RunStationMediaSyncAllowingEmptyStorageAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a Telnet command to the backend of a station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <param name="request">The command to send.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The log of the run, which holds the answer of the backend.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> or <paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such station, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminDebugLogResult> SendStationTelnetCommandAsync(AzuraCastStationRef station, AzuraCastAdminDebugTelnetUpdateRequest request, CancellationToken cancellationToken = default);
}
