using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Stations.Broadcasting;

/// <summary>
/// The broadcasting of one station: its services, its Liquidsoap configuration and its Stereo Tool configuration.
/// </summary>
public interface IAzuraCastStationBroadcastingApi
{
    /// <summary>
    /// Gets whether the backend and the frontend of the station run.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The status of the services.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station management</c>.
    /// </remarks>
    public Task<AzuraCastStationServiceStatus> GetServiceStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Restarts all services of the station, which interrupts the broadcast.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The station is disabled or has no local services, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task RestartServicesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts the backend of the station, which is Liquidsoap.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The backend already runs, or the station was not restarted after it was created or enabled, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task StartBackendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops the backend of the station, which is Liquidsoap, and so interrupts the broadcast.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The backend does not run, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task StopBackendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Restarts the backend of the station, which is Liquidsoap, and so interrupts the broadcast.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The station was not restarted after it was created or enabled, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task RestartBackendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reloads the configuration of the backend of the station, which is Liquidsoap.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The backend does not run, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// AzuraCast restarts Liquidsoap to reload it, which interrupts the broadcast.
    /// </remarks>
    public Task ReloadBackendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Skips the song that the station plays now.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The backend does not run, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task SkipSongAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnects the streamer who is connected to the station now.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The backend does not run, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// When the station sets a time for which a disconnected streamer stays deactivated, the server also deactivates the streamer for that time.
    /// </remarks>
    public Task DisconnectStreamerAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts the frontend of the station, such as Icecast or Shoutcast.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The frontend already runs, or the station was not restarted after it was created or enabled, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has no frontend of its own.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task StartFrontendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops the frontend of the station, such as Icecast or Shoutcast, and so interrupts the broadcast.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The frontend does not run, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has no frontend of its own.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task StopFrontendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Restarts the frontend of the station, such as Icecast or Shoutcast, and so interrupts the broadcast.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The station was not restarted after it was created or enabled, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has no frontend of its own.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task RestartFrontendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reloads the configuration of the frontend of the station, such as Icecast or Shoutcast.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has run the action.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The frontend does not run, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The station has no frontend of its own.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// A frontend other than Icecast is restarted to reload it, which interrupts the broadcast.
    /// </remarks>
    public Task ReloadFrontendAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the custom Liquidsoap configuration of the station.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The custom configuration.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<AzuraCastStationLiquidsoapConfig> GetLiquidsoapConfigAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the custom Liquidsoap configuration of the station.
    /// </summary>
    /// <param name="request">The new custom configuration.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the configuration.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">Liquidsoap rejected the configuration.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// The server saves the configuration before it checks it, so a configuration that Liquidsoap rejects stays saved.
    /// A section that is not set or is <see langword="null"/> keeps its text, and an empty text clears it.
    /// </remarks>
    public Task UpdateLiquidsoapConfigAsync(AzuraCastStationLiquidsoapConfigUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the whole Liquidsoap configuration of the station as a file, with <c language="text">(PASSWORD)</c> in place of each password.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The file, which the caller disposes.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<AzuraCastDownload> ExportLiquidsoapConfigAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a Liquidsoap configuration file, whose marked custom sections replace those of the station.
    /// </summary>
    /// <param name="content">The stream that holds the Liquidsoap configuration file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the Liquidsoap configuration file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the file.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The file marks a custom section that AzuraCast does not know, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// A file without such a section changes nothing and succeeds.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task ImportLiquidsoapConfigAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets whether the station has a Stereo Tool configuration file, and where it is.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>Whether the file exists, and its URL.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<AzuraCastUploadedRecordStatus> GetStereoToolConfigAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads the Stereo Tool configuration file, which replaces the one that exists.
    /// </summary>
    /// <param name="content">The stream that holds the Stereo Tool configuration file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the Stereo Tool configuration file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the file.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadStereoToolConfigAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the Stereo Tool configuration file.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the file.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task DeleteStereoToolConfigAsync(CancellationToken cancellationToken = default);
}
