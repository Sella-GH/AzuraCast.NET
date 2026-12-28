using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Admin.Settings;

/// <summary>
/// The system settings of the installation.
/// </summary>
public interface IAzuraCastAdminSettingsApi
{
    /// <summary>
    /// Reads the system settings.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The current value of every setting.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task<AzuraCastSettings> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the system settings that the request sets and leaves the others as they are.
    /// </summary>
    /// <param name="request">The properties to change.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the settings.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the permission <c language="text">administer settings</c>.
    /// </remarks>
    public Task UpdateAsync(AzuraCastSettingsUpdateRequest request, CancellationToken cancellationToken = default);
}
