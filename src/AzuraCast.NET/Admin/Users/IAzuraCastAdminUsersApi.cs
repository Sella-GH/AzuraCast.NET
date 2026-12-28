using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Admin.Users;

/// <summary>
/// The users of the installation and their login tokens.
/// </summary>
public interface IAzuraCastAdminUsersApi
{
    /// <summary>
    /// Lists the users.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The users with their roles, API keys and login tokens.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminUserWithDetails>> ListAsync(AzuraCastAdminUsersListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the users.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastAdminUserWithDetails>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminUsersListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one user.
    /// </summary>
    /// <param name="userId">The ID of the user.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The user with its roles, API keys and login tokens.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="userId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such user.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminUserWithDetails> GetAsync(long userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a user.
    /// </summary>
    /// <param name="request">The user to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created user.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminUserWithDetails> CreateAsync(AzuraCastUserCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a user.
    /// </summary>
    /// <param name="userId">The ID of the user.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has stored the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="userId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such user.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission, or the user is the one that the key belongs to.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task UpdateAsync(long userId, AzuraCastUserUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a user.
    /// </summary>
    /// <param name="userId">The ID of the user.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the user.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="userId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such user.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission, or the user is the one that the key belongs to.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task DeleteAsync(long userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the login tokens.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The login tokens with the user of each.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// An expired token stays in the list until the hourly clean-up of the server removes it.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastUserLoginTokenWithLinks>> ListLoginTokensAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the login tokens.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// An expired token stays in the list until the hourly clean-up of the server removes it.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastUserLoginTokenWithLinks>> ListLoginTokensPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one login token.
    /// </summary>
    /// <param name="loginTokenId">The ID of the login token.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The login token with its user.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="loginTokenId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such login token.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastUserLoginTokenWithLinks> GetLoginTokenAsync(string loginTokenId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a login token for a user.
    /// </summary>
    /// <param name="request">The login token to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created token and the links that use it.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server has no such user, which AzuraCast answers with status 500.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// The login link in the answer holds the secret of the token, so the caller treats it as a password.
    /// </remarks>
    public Task<AzuraCastAdminNewLoginTokenResponse> CreateLoginTokenAsync(AzuraCastLoginTokenCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a login token.
    /// </summary>
    /// <param name="loginTokenId">The ID of the login token.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the token.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="loginTokenId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such login token.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task DeleteLoginTokenAsync(string loginTokenId, CancellationToken cancellationToken = default);
}
