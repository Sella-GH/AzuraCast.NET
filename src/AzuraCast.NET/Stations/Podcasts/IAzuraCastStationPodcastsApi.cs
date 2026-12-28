using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The podcasts of one station, their episodes, and the art and media of both.
/// </summary>
/// <remarks>
/// A podcast and an episode are identified by a UUID, which the server chooses when it creates them.
/// </remarks>
public interface IAzuraCastStationPodcastsApi
{
    /// <summary>
    /// Lists the podcasts of the station.
    /// </summary>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The podcasts.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastPodcast>> ListAsync(AzuraCastStationPodcastsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the podcasts of the station.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search the list, or <see langword="null"/> for the whole list.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastPodcast>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationPodcastsListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The podcast.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<AzuraCastPodcast> GetAsync(string podcastId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a podcast.
    /// </summary>
    /// <param name="request">The podcast to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created podcast, with the UUID that the server chose.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist belongs to a station with another podcast storage, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<AzuraCastPodcast> CreateAsync(AzuraCastPodcastCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of a podcast that the request sets.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The playlist belongs to a station with another podcast storage, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task UpdateAsync(string podcastId, AzuraCastPodcastUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the podcast.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// The server deletes the episodes of the podcast with their art and media too.
    /// </remarks>
    public Task DeleteAsync(string podcastId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the playlists that a podcast can be associated with.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The playlists, as the options of a form.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastFormOption>> ListPlaylistsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the art of a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="content">The stream that holds the image file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the image file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the art.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The podcast storage is full or the server cannot read the file as an image, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadArtAsync(string podcastId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the art of a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the art.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task DeleteArtAsync(string podcastId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the episodes of a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The episodes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastPodcastEpisode>> ListEpisodesAsync(string podcastId, AzuraCastStationPodcastsListEpisodesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the episodes of a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastPodcastEpisode>> ListEpisodesPageAsync(string podcastId, AzuraCastPageRequest page, AzuraCastStationPodcastsListEpisodesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one episode of a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The episode.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<AzuraCastPodcastEpisode> GetEpisodeAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an episode of a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="request">The episode to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created episode, with the UUID that the server chose.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<AzuraCastPodcastEpisode> CreateEpisodeAsync(string podcastId, AzuraCastPodcastEpisodeCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the properties of an episode that the request sets.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task UpdateEpisodeAsync(string podcastId, string episodeId, AzuraCastPodcastEpisodeUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an episode.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the episode.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task DeleteEpisodeAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the art of an episode.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="content">The stream that holds the image file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the image file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the art.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The podcast storage is full or the server cannot read the file as an image, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadEpisodeArtAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the art of an episode.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the art.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task DeleteEpisodeArtAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the audio file of an episode.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="content">The stream that holds the audio file, which the call reads from its current position and leaves open.</param>
    /// <param name="fileName">The name of the audio file to send.</param>
    /// <param name="mediaType">The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.</param>
    /// <param name="progress">The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the media.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="content"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="content"/> cannot be read.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="fileName"/> is <see langword="null"/>, empty or white space.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="mediaType"/> is not a valid media type.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The podcast takes its episodes from a playlist, the file is no MP3 or M4A file, or the podcast storage is full, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    [SuppressMessage("Style", "RUL0011:Order of token and progress", Justification = "A new order of the parameters breaks callers, so it waits for the next AzuraCast version (2026-12-25).")]
    public Task UploadEpisodeMediaAsync(string podcastId, string episodeId, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the audio file of an episode.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed the media.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The podcast takes its episodes from a playlist, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task DeleteEpisodeMediaAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the art of a podcast, following the redirect of the server to the art or to the default art on the origin of the connection.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The image, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server redirected to another address than the connection's, which is not followed.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>, although the document lists the operation without a key.
    /// AzuraCast builds the address of a redirect from its site base URL, so a connection through another address, such as a Docker name, a LAN address, a port or plain HTTP behind a TLS proxy, gets the status 302 here.
    /// The address of the art that the podcast itself carries needs no key.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadArtAsync(string podcastId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the art of a podcast episode, following the redirect of the server to the art or to the default art on the origin of the connection.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The image, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server redirected to another address than the connection's, which is not followed.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>, although the document lists the operation without a key.
    /// AzuraCast builds the address of a redirect from its site base URL, so a connection through another address, such as a Docker name, a LAN address, a port or plain HTTP behind a TLS proxy, gets the status 302 here.
    /// The address of the art that the episode itself carries needs no key.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadEpisodeArtAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the audio file of a podcast episode.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="episodeId">The ID of the episode.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The audio file, which the caller disposes.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> or <paramref name="episodeId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server redirected to another address than the connection's, which is not followed.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast or episode.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>, although the document lists the operation without a key.
    /// AzuraCast builds the address of a redirect from its site base URL, so a connection through another address, such as a Docker name, a LAN address, a port or plain HTTP behind a TLS proxy, gets the status 302 here.
    /// </remarks>
    public Task<AzuraCastDownload> DownloadEpisodeMediaAsync(string podcastId, string episodeId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs a batch action on episodes of a podcast.
    /// </summary>
    /// <param name="podcastId">The ID of the podcast.</param>
    /// <param name="request">The action and the IDs of the episodes.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The result, whose <see cref="AzuraCastPodcastBatchResult.Success"/> is <see langword="true"/>.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with another error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastApiException">The server answered 200 with <c language="text">success</c> set to <see langword="false"/>, because a batch reports its failures in the body.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The request leaves out the episodes or the action, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the station permission <c language="text">manage station podcasts</c>.
    /// </remarks>
    public Task<AzuraCastPodcastBatchResult> RunBatchAsync(string podcastId, AzuraCastPodcastBatchRequest request, CancellationToken cancellationToken = default);
}
