using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Stations.Broadcasting;
using AzuraCast.Api.Stations.HlsStreams;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.MountPoints;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Podcasts;
using AzuraCast.Api.Stations.Queue;
using AzuraCast.Api.Stations.RemoteRelays;
using AzuraCast.Api.Stations.Reports;
using AzuraCast.Api.Stations.SftpUsers;
using AzuraCast.Api.Stations.Streamers;
using AzuraCast.Api.Stations.Webhooks;

namespace AzuraCast.Api.Stations;

/// <summary>
/// The API of one station, with one area for each part of it, so no method of an area takes the station again.
/// </summary>
/// <remarks>
/// The methods of this interface are the general ones: the profile, the quota, the custom assets, the fallback track, the logs and the now playing update.
/// </remarks>
public interface IAzuraCastStation
{
    /// <summary>
    /// Gets the station that this scope calls.
    /// </summary>
    public AzuraCastStationRef Station { get; }

    /// <summary>
    /// Gets the broadcasting of the station: its services, its Liquidsoap configuration and its Stereo Tool configuration.
    /// </summary>
    public IAzuraCastStationBroadcastingApi Broadcasting { get; }

    /// <summary>
    /// Gets the queue of the songs that the station plays next.
    /// </summary>
    public IAzuraCastStationQueueApi Queue { get; }

    /// <summary>
    /// Gets the reports of the station.
    /// </summary>
    public IAzuraCastStationReportsApi Reports { get; }

    /// <summary>
    /// Gets the media library of the station.
    /// </summary>
    public IAzuraCastStationMediaApi Media { get; }

    /// <summary>
    /// Gets the playlists of the station.
    /// </summary>
    public IAzuraCastStationPlaylistsApi Playlists { get; }

    /// <summary>
    /// Gets the podcasts of the station, with their episodes.
    /// </summary>
    public IAzuraCastStationPodcastsApi Podcasts { get; }

    /// <summary>
    /// Gets the streamers of the station, with their broadcasts and schedule.
    /// </summary>
    public IAzuraCastStationStreamersApi Streamers { get; }

    /// <summary>
    /// Gets the mount points of the station.
    /// </summary>
    public IAzuraCastStationMountPointsApi MountPoints { get; }

    /// <summary>
    /// Gets the HLS streams of the station.
    /// </summary>
    public IAzuraCastStationHlsStreamsApi HlsStreams { get; }

    /// <summary>
    /// Gets the remote relays of the station.
    /// </summary>
    public IAzuraCastStationRemoteRelaysApi RemoteRelays { get; }

    /// <summary>
    /// Gets the SFTP users of the station.
    /// </summary>
    public IAzuraCastStationSftpUsersApi SftpUsers { get; }

    /// <summary>
    /// Gets the webhooks of the station.
    /// </summary>
    public IAzuraCastStationWebhooksApi Webhooks { get; }

    /// <summary>
    /// Gets the profile of the station: its state, its services, its schedule and its links.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The profile.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station management</c>.
    /// </remarks>
    public Task<AzuraCastStationProfile> GetProfileAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the station as the form of its profile edits it.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The editable station.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permissions <c language="text">manage station profile</c> and <c language="text">manage station broadcasting</c>, because the server leaves the frontend and the backend out without the second one.
    /// For a key without the permission <c language="text">administer stations</c> the server also leaves out the base directory, the limits of bitrate, mount points and HLS streams, the three storage locations and whether the station is enabled, so these properties hold only the defaults of the record.
    /// </remarks>
    public Task<AzuraCastStation> GetEditableProfileAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the profile of the station.
    /// </summary>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the profile.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station profile</c>.
    /// A key without <c language="text">manage station broadcasting</c> changes no frontend, backend, streamer or HLS setting, and the call still succeeds.
    /// In the same way, a key without the permission <c language="text">administer stations</c> does not change whether the station is enabled, its base directory, its storage locations or its limits of bitrate, mount points and HLS streams.
    /// A change of the media storage location empties the playlists, the queue and the song requests of the station.
    /// A change of the frontend type replaces all mount points, and turning HLS on or off replaces all HLS streams.
    /// </remarks>
    public Task UpdateProfileAsync(AzuraCastStationUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the usage and the quota of the media storage of the station.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The usage and the quota.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station management</c>.
    /// </remarks>
    public Task<AzuraCastStationQuota> GetQuotaAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the usage and the quota of one storage location of the station.
    /// </summary>
    /// <param name="type">The storage location, <c language="text">station_media</c>, <c language="text">station_recordings</c> or <c language="text">station_podcasts</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The usage and the quota.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="type"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station management</c>.
    /// The server answers an unknown type with the quota of the media storage, and the type <c language="text">backup</c> with status 500.
    /// </remarks>
    public Task<AzuraCastStationQuota> GetQuotaOfTypeAsync(string type, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets whether the station has a custom asset of a type, and where it is.
    /// </summary>
    /// <param name="type">The type of the asset: <c language="text">album_art</c>, <c language="text">background</c> or <c language="text">browser_icon</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>Whether the asset exists, and its URL.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="type"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The type is unknown, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station profile</c>.
    /// </remarks>
    public Task<AzuraCastUploadedRecordStatus> GetCustomAssetAsync(string type, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads the custom asset of a type, which replaces the one that exists.
    /// </summary>
    /// <param name="type">The type of the asset: <c language="text">album_art</c>, <c language="text">background</c> or <c language="text">browser_icon</c>.</param>
    /// <param name="content">The stream that holds the image file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the image file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the asset.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="type"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The type is unknown or the server cannot read the file as an image, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station profile</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadCustomAssetAsync(string type, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the custom asset of a type.
    /// </summary>
    /// <param name="type">The type of the asset: <c language="text">album_art</c>, <c language="text">background</c> or <c language="text">browser_icon</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the asset.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="type"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The type is unknown, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station profile</c>.
    /// </remarks>
    public Task DeleteCustomAssetAsync(string type, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets whether the station has a custom fallback track, and where it is.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>Whether the track exists, and its URL.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<AzuraCastUploadedRecordStatus> GetFallbackAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads the custom fallback track, which replaces the one that exists.
    /// </summary>
    /// <param name="content">The stream that holds the audio file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the audio file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the track.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadFallbackAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the custom fallback track.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the track.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// The server then marks the station as one that needs a restart.
    /// </remarks>
    public Task DeleteFallbackAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the logs that the station keeps.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The logs.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station logs</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastLogType>> ListLogsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the contents of one log of the station.
    /// </summary>
    /// <param name="logKey">The key of the log, as <see cref="AzuraCastLogType.Key"/> has it.</param>
    /// <param name="position">The <see cref="AzuraCastLogContents.Position"/> of an earlier answer, to read only what the log gained since then, or <see langword="null"/> to read from the start of the log.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text of the log. A log that grows comes from the position on, at most its last mebibyte, with the position that it ends at, and a configuration file comes whole and without a position.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="logKey"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The station has no such log, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The log has no file yet.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">view station logs</c>.
    /// </remarks>
    public Task<AzuraCastLogContents> GetLogAsync(string logKey, long? position = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the now playing metadata of the station by hand.
    /// </summary>
    /// <param name="metadata">The annotations of the track, such as <c language="text">title</c> and <c language="text">artist</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the metadata.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="metadata"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The backend does not run, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task UpdateNowPlayingAsync(IReadOnlyDictionary<string, string> metadata, CancellationToken cancellationToken = default);
}
