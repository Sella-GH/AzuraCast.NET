using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Admin.Roles;

/// <summary>
/// The roles of the installation and the permissions that they grant.
/// </summary>
public interface IAzuraCastAdminRolesApi
{
    /// <summary>
    /// Lists the roles.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The roles with their global and station permissions.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAdminRole>> ListAsync(AzuraCastAdminRolesListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the roles.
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
    public Task<AzuraCastPage<AzuraCastAdminRole>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminRolesListQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one role.
    /// </summary>
    /// <param name="roleId">The ID of the role.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The role with its global and station permissions.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="roleId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such role.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminRole> GetAsync(long roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a role.
    /// </summary>
    /// <param name="request">The role to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created role.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// The server stores the permissions of the request, but the answer of AzuraCast 0.24.3 shows the role without them, so call <see cref="GetAsync"/> to read them.
    /// </remarks>
    public Task<AzuraCastAdminRole> CreateAsync(AzuraCastAdminRoleCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the name and the permissions of a role.
    /// </summary>
    /// <param name="roleId">The ID of the role.</param>
    /// <param name="request">The properties to change. The name and the permissions replace the current ones.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has stored the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="roleId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The role is the super administrator role, whose change AzuraCast refuses with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such role.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task UpdateAsync(long roleId, AzuraCastAdminRoleUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a role.
    /// </summary>
    /// <param name="roleId">The ID of the role.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the role.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="roleId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The role is the super administrator role, whose change AzuraCast refuses with status 500.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such role.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task DeleteAsync(long roleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the catalogue of the permissions that a role can hold.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The global permissions and the station permissions with their display names.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer all</c>.
    /// </remarks>
    public Task<AzuraCastAdminPermissions> GetPermissionsAsync(CancellationToken cancellationToken = default);
}
