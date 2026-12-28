using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// The media library of one station: its files and directories, uploads and downloads, album art, waveforms, batch actions and the CSV of all metadata.
/// </summary>
public interface IAzuraCastStationMediaApi
{
    /// <summary>
    /// Lists the media files of the station.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The media files.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastStationMedia>> ListAsync(AzuraCastStationMediaListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the media files of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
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
    public Task<AzuraCastPage<AzuraCastStationMedia>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationMediaListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one media file.
    /// </summary>
    /// <param name="mediaId">The numeric ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The media file.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mediaId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastStationMedia> GetAsync(long mediaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a media file from a body that holds the file as base64 text.
    /// </summary>
    /// <param name="request">The path of the new file and its content as base64 text.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created media file, or for an image a record with the ID 0 and no path, because the server makes no media file of it.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The storage of the station is full, or the server stores the file but cannot process it, for example because it is no audio and no image file, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// The base64 text of the file stays in memory, so <see cref="UploadAsync"/> is the way to send anything but a small file.
    /// </remarks>
    public Task<AzuraCastStationMedia> CreateAsync(AzuraCastStationMediaCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the metadata of one media file.
    /// </summary>
    /// <param name="mediaId">The numeric ID of the media file.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mediaId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The new path belongs to another media file, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// The server moves the file to a new path before it checks the properties, so an update that it rejects can leave the file moved.
    /// It does not check whether the new path is taken, so on local storage the call replaces the file that is there, also when it fails because that file is another media file.
    /// The custom fields and the playlists of the request replace the current ones, except a playlist that holds the file through its directory.
    /// </remarks>
    public Task UpdateAsync(long mediaId, AzuraCastStationMediaUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one media file.
    /// </summary>
    /// <param name="mediaId">The numeric ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the file.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mediaId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permissions <c language="text">manage station media</c> and <c language="text">delete station media</c>.
    /// </remarks>
    public Task DeleteAsync(long mediaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads one media file by its ID.
    /// </summary>
    /// <param name="mediaId">The numeric ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="mediaId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadAsync(long mediaId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads one media file by its unique ID, which is the <see cref="AzuraCastStationMedia.UniqueId"/> of the file and not its song ID.
    /// </summary>
    /// <param name="mediaUniqueId">The unique ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="mediaUniqueId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// AzuraCast reads a value that is the unique ID of no file as a numeric ID, so one that starts with digits, such as that of a deleted file, can reach the file with that number.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadByUniqueIdAsync(string mediaUniqueId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads one file by its path below the media root.
    /// </summary>
    /// <param name="path">The path of the file below the media root, such as <c language="text">rock/song.mp3</c>.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The download, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="path"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadByPathAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the files and directories of one directory of the media library.
    /// </summary>
    /// <param name="query">The directory to list and how to search and sort it.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The entries of the directory.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="query"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastFileList>> ListEntriesAsync(AzuraCastStationMediaListEntriesQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the files and directories of one directory of the media library.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">The directory to list and how to search and sort it.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> or <paramref name="query"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastFileList>> ListEntriesPageAsync(AzuraCastPageRequest page, AzuraCastStationMediaListEntriesQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the directories directly below one directory of the media library, as the choices of a move or a rename.
    /// </summary>
    /// <param name="currentDirectory">The directory below the media root whose directories are listed, or <see langword="null"/> for the media root.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The directories.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastStationFileDirectories> ListDirectoriesAsync(string? currentDirectory = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a directory in the media library.
    /// </summary>
    /// <param name="request">The name of the new directory and the directory that holds it.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has created the directory.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task CreateDirectoryAsync(AzuraCastStationFileDirectoryCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Renames or moves one file or directory of the media library.
    /// </summary>
    /// <param name="request">The current path and the new path.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has renamed the entry.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The station has no such file or directory, or the new path belongs to another media file, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// The server moves the file before it finds that the new path belongs to another media file, so on local storage the call replaces the content of that file although it fails.
    /// </remarks>
    public Task RenameAsync(AzuraCastStationFileUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs one batch action on files and directories: delete, move, reprocess, add to playlists, queue and more.
    /// </summary>
    /// <param name="request">The action and the files, directories and playlists that it applies to.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The result, whose <see cref="AzuraCastMediaBatchResult.Success"/> is <see langword="true"/> and whose files and directories echo the request.
    /// The actions delete, queue, immediate, reprocess and clear-extra also list the files inside the directories.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with another error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server answered 200 with <c language="text">success</c> set to <see langword="false"/>, because a batch reports its failures in the body.</exception>
    /// <exception cref="Errors.AzuraCastServerException">A path of the request is the base directory of the media, or the action move meets the path of another media file, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// The action delete also needs the station permission <c language="text">delete station media</c>.
    /// The action move does not check whether a new path is taken, so on local storage it replaces the file that is there, also when the call fails because that file is another media file.
    /// </remarks>
    public Task<AzuraCastMediaBatchResult> RunBatchAsync(AzuraCastStationFileBatchUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Uploads a media file, which the library streams to the server without keeping it in memory.
    /// </summary>
    /// <param name="content">The stream that holds the media file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the media file to send.</param>
    /// <param name="currentDirectory">The directory below the media root that receives the file, or <see langword="null"/> for the media root.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has processed the file.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with another error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server answered 200 with <c language="text">success</c> set to <see langword="false"/>, because it stored the file but cannot process it, such as a file that is no audio.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The storage of the station is full, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadAsync(Stream content, string fileName, string? currentDirectory = null, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the album art of a media file.
    /// </summary>
    /// <param name="mediaUniqueId">The unique ID of the media file.</param>
    /// <param name="content">The stream that holds the image file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the image file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the image.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaUniqueId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server cannot read the file as an image, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// AzuraCast reads a value that is the unique ID of no file as a numeric ID, so one that starts with digits, such as that of a deleted file, can reach the file with that number.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadArtAsync(string mediaUniqueId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the album art of a media file.
    /// </summary>
    /// <param name="mediaUniqueId">The unique ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the image.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="mediaUniqueId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// AzuraCast reads a value that is the unique ID of no file as a numeric ID, so one that starts with digits, such as that of a deleted file, can reach the file with that number.
    /// </remarks>
    public Task DeleteArtAsync(string mediaUniqueId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the waveform of a media file, which the visual cue editor draws.
    /// </summary>
    /// <param name="mediaUniqueId">The unique ID of the media file.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The waveform.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="mediaUniqueId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<AzuraCastStationWaveform> GetWaveformAsync(string mediaUniqueId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the waveform of a media file, so the server does not have to compute it.
    /// </summary>
    /// <param name="mediaUniqueId">The unique ID of the media file.</param>
    /// <param name="request">The waveform data.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the waveform.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaUniqueId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The request holds no waveform data, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such media file.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task CreateWaveformAsync(string mediaUniqueId, AzuraCastStationWaveformCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exports the metadata of all media files as CSV text.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The CSV text.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    public Task<string> ExportBulkAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Shows the changes that importing a CSV of media metadata would make, without making them.
    /// </summary>
    /// <param name="content">The stream that holds the CSV file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the CSV file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The preview.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task<AzuraCastStationBulkMediaPreview> PreviewBulkImportAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Imports a CSV of media metadata and changes the media files that it lists.
    /// </summary>
    /// <param name="content">The stream that holds the CSV file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the CSV file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The result of the import.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="Errors.AzuraCastStationUnsupportedException">The backend of the station is turned off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station media</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task<AzuraCastStationBulkMediaImport> ImportBulkAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);
}
