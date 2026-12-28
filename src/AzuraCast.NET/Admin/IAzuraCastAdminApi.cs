using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Admin.Backups;
using AzuraCast.Api.Admin.CustomFields;
using AzuraCast.Api.Admin.Debugging;
using AzuraCast.Api.Admin.Roles;
using AzuraCast.Api.Admin.Settings;
using AzuraCast.Api.Admin.Stations;
using AzuraCast.Api.Admin.StorageLocations;
using AzuraCast.Api.Admin.Users;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The administration of the installation, which needs a key with the matching permission.
/// </summary>
/// <remarks>
/// The operations of the general administration are members of this interface, and the other areas are its properties.
/// </remarks>
public interface IAzuraCastAdminApi
{
    /// <summary>
    /// Gets the system settings.
    /// </summary>
    public IAzuraCastAdminSettingsApi Settings { get; }

    /// <summary>
    /// Gets the debugging tools of the installation.
    /// </summary>
    public IAzuraCastAdminDebuggingApi Debugging { get; }

    /// <summary>
    /// Gets the users and their login tokens.
    /// </summary>
    public IAzuraCastAdminUsersApi Users { get; }

    /// <summary>
    /// Gets the roles and the permissions that they grant.
    /// </summary>
    public IAzuraCastAdminRolesApi Roles { get; }

    /// <summary>
    /// Gets the stations of the installation, which the administration creates, changes, clones and deletes.
    /// </summary>
    public IAzuraCastAdminStationsApi Stations { get; }

    /// <summary>
    /// Gets the storage locations.
    /// </summary>
    public IAzuraCastAdminStorageLocationsApi StorageLocations { get; }

    /// <summary>
    /// Gets the custom fields of the media.
    /// </summary>
    public IAzuraCastAdminCustomFieldsApi CustomFields { get; }

    /// <summary>
    /// Gets the backups.
    /// </summary>
    public IAzuraCastAdminBackupsApi Backups { get; }

    /// <summary>
    /// Lists the API keys of all users.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The keys, each with its user and its comment.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer api keys</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastApiKey>> ListApiKeysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the API keys of all users.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer api keys</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastApiKey>> ListApiKeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an API key for a user.
    /// </summary>
    /// <param name="request">The API key to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The new key, whose secret the server shows only in this answer.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such user, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permissions <c language="text">administer api keys</c> and <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAccountNewApiKey> CreateApiKeyAsync(AzuraCastAdminApiKeyCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an API key.
    /// </summary>
    /// <param name="apiKeyId">The ID of the key, as <see cref="ListApiKeysAsync"/> reports it.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the API key.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="apiKeyId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such API key.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer api keys</c>.
    /// </remarks>
    public Task DeleteApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the logs that the installation and its stations offer for viewing.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The global logs and the logs of each station.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">view system logs</c>.
    /// The logs of a station appear only with the station permission <c language="text">view station logs</c>.
    /// </remarks>
    public Task<AzuraCastAdminLogList> ListLogsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the contents of one global log.
    /// </summary>
    /// <param name="logKey">The key of the log, as <see cref="ListLogsAsync"/> reports it.</param>
    /// <param name="position">The <see cref="AzuraCastLogContents.Position"/> of an earlier answer, to read only what the log gained since then, or <see langword="null"/> to read from the start of the log.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text of the log. A log that grows comes from the position on, at most its last mebibyte, with the position that it ends at, and a Liquidsoap script comes whole and without a position.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="logKey"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such log, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has not written the log yet.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">view system logs</c>.
    /// The logs <c language="text">azuracast_log</c>, <c language="text">azuracast_nowplaying_log</c>, <c language="text">azuracast_sync_log</c> and <c language="text">azuracast_worker_log</c> start in a new file each day (UTC), and a position belongs to the file of its day.
    /// When the day has changed since the earlier answer, read such a log without a position.
    /// </remarks>
    public Task<AzuraCastLogContents> GetLogAsync(string logKey, long? position = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the actions that the audit log recorded on the installation.
    /// </summary>
    /// <param name="query">The range of dates and how to search the actions, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The actions, newest first, each with the fields that it changed.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">view system logs</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAuditLog>> ListAuditLogAsync(AzuraCastAdminListAuditLogQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the actions that the audit log recorded on the installation.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">The range of dates and how to search the actions, or <see langword="null"/> for the last two weeks.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="query"/> has an end but no start.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">view system logs</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastAuditLog>> ListAuditLogPageAsync(AzuraCastPageRequest page, AzuraCastAdminListAuditLogQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the essential services of the installation and whether each runs.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The services.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">view administration</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminServiceData>> ListServicesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Restarts one service of the installation.
    /// </summary>
    /// <param name="service">The name of the service, as <see cref="ListServicesAsync"/> reports it.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has restarted the service.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="service"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such service, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task RestartServiceAsync(string service, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the load of the CPU, the memory, the network and the storage of the server.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The usage of each resource.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">view administration</c>.
    /// </remarks>
    public Task<AzuraCastAdminServerStats> GetServerStatsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the version of the installation and whether an update is available.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The current and the latest release and what an update needs.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminUpdateDetails> GetUpdateStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Asks the installation to update itself through the web updater.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has started the update.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The installation does not support web updates, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// The server restarts its services while it updates.
    /// </remarks>
    public Task StartWebUpdateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the AzuraRelay instances that report to the installation.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The relays.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastRelay>> ListRelaysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the AzuraRelay instances that report to the installation.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer stations</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastRelay>> ListRelaysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the stations with the passwords and the mount points that a relay needs to connect to them.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The stations.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// The list holds only the enabled stations with a frontend of their own and a mount point, where the key has the station permission <c language="text">manage station broadcasting</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminRelay>> ListRelayStationsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a test e-mail to check the mail delivery settings.
    /// </summary>
    /// <param name="request">The address to send the message to.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has queued the e-mail.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The settings of the server name no sender address, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// The server reports no delivery that fails, and it discards the message while the mail delivery is off or lacks the host or the port of the mail server.
    /// </remarks>
    public Task SendTestEmailAsync(AzuraCastAdminTestMessageCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts the generation or the renewal of the ACME certificate, which runs in the background.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The task, with the address of its log.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// The last segment of the log address is the file name that <see cref="GetAcmeLogAsync"/> takes.
    /// </remarks>
    public Task<AzuraCastTaskWithLog> GenerateAcmeCertificateAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the log of a run of the ACME certificate generation.
    /// </summary>
    /// <param name="logFile">The file name of the log, which is the last segment of the log address that <see cref="GenerateAcmeCertificateAsync"/> returned.</param>
    /// <param name="position">The <see cref="AzuraCastLogContents.Position"/> of an earlier answer, to read only what the log gained since then, or <see langword="null"/> to read from the start of the log.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The text of the log after the position, at most its last mebibyte, and the position that it ends at.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="logFile"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such log.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task<AzuraCastLogContents> GetAcmeLogAsync(string logFile, long? position = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the status of the GeoLite database, which maps listeners to countries.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The version of the database and the licence key.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task<AzuraCastAdminGeoLiteStatus> GetGeoLiteAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the MaxMind licence key of the GeoLite database, which downloads the database, and removes the database when the key is empty.
    /// </summary>
    /// <param name="request">The licence key.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The version of the database and the licence key.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server could not download the database, for example because the licence key is wrong, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// The server saves the key before the download, so the key stays saved when the download fails.
    /// </remarks>
    public Task<AzuraCastAdminGeoLiteStatus> UpdateGeoLiteAsync(AzuraCastGeoLiteUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the version of the installed Shoutcast binary.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The version, which is empty when none is installed.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task<AzuraCastAdminShoutcastStatus> GetShoutcastAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Installs Shoutcast from an uploaded archive.
    /// </summary>
    /// <param name="content">The stream that holds the <c language="text">.tar.gz</c> archive of the Shoutcast binary, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the archive to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has installed Shoutcast.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server runs on another processor than x86-64, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadShoutcastAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the installed Shoutcast binary.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed Shoutcast.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task DeleteShoutcastAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the version and the licence state of the Rocket Streaming Audio Server (RSAS).
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The version, which is empty when none is installed, and whether a licence is set.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task<AzuraCastAdminRsasStatus> GetRsasAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Installs the Rocket Streaming Audio Server (RSAS) from an uploaded archive.
    /// </summary>
    /// <param name="content">The stream that holds the <c language="text">.tar.gz</c> archive of the RSAS binary, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the archive to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has installed the Rocket Streaming Audio Server.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadRsasAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the Rocket Streaming Audio Server (RSAS) installation.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the Rocket Streaming Audio Server.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// The server removes the licence too.
    /// </remarks>
    public Task DeleteRsasAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads the licence file of the Rocket Streaming Audio Server (RSAS).
    /// </summary>
    /// <param name="content">The stream that holds the licence file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the licence file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the licence.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadRsasLicenseAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the licence of the Rocket Streaming Audio Server (RSAS).
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the licence.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task DeleteRsasLicenseAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads the version of the installed Stereo Tool.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The version, which is empty when none is installed.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task<AzuraCastAdminStereoToolStatus> GetStereoToolAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Installs Stereo Tool from an uploaded file.
    /// </summary>
    /// <param name="content">The stream that holds the Stereo Tool binary, its <c language="text">.so</c> library or its <c language="text">.zip</c> archive, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the Stereo Tool file to send, whose extension tells the server which of the three it received.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has installed Stereo Tool.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadStereoToolAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the installed Stereo Tool.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed Stereo Tool.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task DeleteStereoToolAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Reads whether a custom asset of one type is set and where it is served from.
    /// </summary>
    /// <param name="assetType">The type of the asset: <c language="text">album_art</c>, <c language="text">background</c> or <c language="text">browser_icon</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>Whether a custom asset exists and its address, which is the default asset when none does.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="assetType"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The asset type is unknown, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task<AzuraCastUploadedRecordStatus> GetCustomAssetAsync(string assetType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the custom asset of one type from an uploaded image.
    /// </summary>
    /// <param name="assetType">The type of the asset: <c language="text">album_art</c>, <c language="text">background</c> or <c language="text">browser_icon</c>.</param>
    /// <param name="content">The stream that holds the image file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the image file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the asset.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="assetType"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The asset type is unknown or the server cannot read the file as an image, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadCustomAssetAsync(string assetType, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the custom asset of one type, which restores the default asset.
    /// </summary>
    /// <param name="assetType">The type of the asset: <c language="text">album_art</c>, <c language="text">background</c> or <c language="text">browser_icon</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the asset.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="assetType"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The asset type is unknown, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task DeleteCustomAssetAsync(string assetType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the measurements of the installation in the text format of Prometheus.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The measurements as text.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">view administration</c>.
    /// </remarks>
    public Task<string> GetPrometheusMetricsAsync(CancellationToken cancellationToken = default);
}
