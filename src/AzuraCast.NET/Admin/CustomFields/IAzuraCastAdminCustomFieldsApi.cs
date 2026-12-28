using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Admin.CustomFields;

/// <summary>
/// The custom fields that the media of the installation can carry.
/// </summary>
public interface IAzuraCastAdminCustomFieldsApi
{
    /// <summary>
    /// Lists all custom fields.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The custom fields.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer custom fields</c>.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastCustomField>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the custom fields.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer custom fields</c>.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastCustomField>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one custom field.
    /// </summary>
    /// <param name="customFieldId">The ID of the custom field.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The custom field.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="customFieldId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such custom field.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer custom fields</c>.
    /// </remarks>
    public Task<AzuraCastCustomField> GetAsync(long customFieldId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a custom field.
    /// </summary>
    /// <param name="request">The custom field to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The created custom field.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer custom fields</c>.
    /// </remarks>
    public Task<AzuraCastCustomField> CreateAsync(AzuraCastCustomFieldCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a custom field.
    /// </summary>
    /// <param name="customFieldId">The ID of the custom field.</param>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has stored the change.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="customFieldId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such custom field.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer custom fields</c>.
    /// </remarks>
    public Task UpdateAsync(long customFieldId, AzuraCastCustomFieldUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a custom field.
    /// </summary>
    /// <param name="customFieldId">The ID of the custom field.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the custom field.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="customFieldId"/> is zero or less.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The server has no such custom field.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer custom fields</c>.
    /// </remarks>
    public Task DeleteAsync(long customFieldId, CancellationToken cancellationToken = default);
}
