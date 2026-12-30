using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.PublicApi.NowPlaying;

namespace AzuraCast.Api.Account;

/// <summary>
/// The account of the user that the API key belongs to: the profile, the password, the API keys, the passkeys and the second factor, and the dashboard of that user.
/// </summary>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/create-and-store-an-api-key.html">Create and store an API key</seealso>
public interface IAzuraCastAccountApi
{
    /// <summary>
    /// Gets the account of the user that the key belongs to.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The account.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastAccountMe> GetMeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves changes to the account of the user that the key belongs to.
    /// </summary>
    /// <param name="request">The properties to change. A property that is not set is not sent.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has saved the changes.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task UpdateMeAsync(AzuraCastAccountMeUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the password of the account.
    /// </summary>
    /// <param name="request">The current and the new password.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has changed the password.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The current password is wrong or the server rejected the new one.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task ChangePasswordAsync(AzuraCastChangePasswordRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets whether two-factor authentication is enabled for the account.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The two-factor status.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastAccountTwoFactorStatus> GetTwoFactorAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Registers two-factor authentication in two steps: a request without a one-time code makes the server answer with a secret to scan, and a request with the secret and a code made from it stores the secret.
    /// </summary>
    /// <param name="request">The secret and the one-time code, both optional.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The secret and its provisioning address while no code was sent, otherwise the confirmation of the server.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server could not verify the one-time code or rejected the secret.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastAccountTwoFactorRegistrationResult> RegisterTwoFactorAsync(AzuraCastAccountTwoFactorUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes two-factor authentication from the account.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has removed it.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task DeleteTwoFactorAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the API keys of the account.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The keys, each with its ID and comment but never the secret part.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastApiKey>> ListApiKeysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the API keys of the account.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastApiKey>> ListApiKeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one API key of the account.
    /// </summary>
    /// <param name="apiKeyId">The ID of the key.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The key, without its secret part.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="apiKeyId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The account has no such API key.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastApiKey> GetApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new API key for the account.
    /// </summary>
    /// <param name="request">The API key to create.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The new key, whose <see cref="AzuraCastAccountNewApiKey.Key"/> is the only time that the server shows the whole key.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastValidationException">The server rejected a property.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastAccountNewApiKey> CreateApiKeyAsync(AzuraCastAccountApiKeyCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one API key of the account.
    /// </summary>
    /// <param name="apiKeyId">The ID of the key.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the key.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="apiKeyId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The account has no such API key.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task DeleteApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the passkeys that are registered for the account.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The passkeys.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastAccountPasskey>> ListPasskeysAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the passkeys that are registered for the account.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastAccountPasskey>> ListPasskeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets one passkey of the account.
    /// </summary>
    /// <param name="passkeyId">The ID of the passkey.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The passkey.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="passkeyId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The account has no such passkey.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastAccountPasskey> GetPasskeyAsync(string passkeyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes one passkey of the account.
    /// </summary>
    /// <param name="passkeyId">The ID of the passkey.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has deleted the passkey.</returns>
    /// <exception cref="System.ArgumentException"><paramref name="passkeyId"/> is <see langword="null"/>, empty or a dot segment.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastNotFoundException">The account has no such passkey.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task DeletePasskeyAsync(string passkeyId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts the registration of a new passkey for the account with the options for the authenticator and the session that holds their challenge.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The options and the session.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastResponseFormatException">The server answered without the cookie of its session.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// Give <see cref="AzuraCastPasskeyRegistration.Options"/> to the authenticator, then hand its answer and <see cref="AzuraCastPasskeyRegistration.Session"/> to <see cref="RegisterPasskeyAsync"/>.
    /// The session is a secret, and AzuraCast 0.24.4 keeps it for 12 hours by default.
    /// A passkey is bound to the host name of the AzuraCast server, so only a page on that host or a subdomain of it, or a native app that is linked to it, can create one.
    /// </remarks>
    public Task<AzuraCastPasskeyRegistration> GetPasskeyRegistrationAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Registers a new passkey for the account with the answer of the authenticator.
    /// </summary>
    /// <param name="session">The session that holds the challenge, as <see cref="AzuraCastPasskeyRegistration.Session"/> gives it.</param>
    /// <param name="request">The name of the passkey and the answer of the authenticator.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>A task that completes when the server has registered the passkey.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="session"/> is <see langword="null"/>, empty or holds a character that a cookie value cannot hold.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastServerException">The server holds no challenge for the session, or it rejected the answer of the authenticator, which AzuraCast answers with status 500.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// The session and the answer of the authenticator belong to one result of <see cref="GetPasskeyRegistrationAsync"/>.
    /// AzuraCast finds the challenge of that result through the session, which the call sends as its cookie with this one request.
    /// The session is a secret, and AzuraCast 0.24.4 keeps it for 12 hours by default.
    /// A passkey is bound to the host name of the AzuraCast server, so only a page on that host or a subdomain of it, or a native app that is linked to it, can create one.
    /// </remarks>
    public Task RegisterPasskeyAsync(string session, AzuraCastAccountWebAuthnRegistrationUpdateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the measurements for the charts of the dashboard.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The charts.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="Errors.AzuraCastPermissionDeniedException">The analytics of the server are switched off.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// The charts cover the stations that the user may see.
    /// </remarks>
    public Task<AzuraCastDashboardCharts> GetDashboardChartsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the stations that the user may manage on the dashboard.
    /// </summary>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The stations, each with its now-playing data and the links of its pages.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastNowPlayingWithLinks>> ListDashboardStationsAsync(AzuraCastAccountListDashboardStationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists one page of the stations that the user may manage on the dashboard.
    /// </summary>
    /// <param name="page">The page to read.</param>
    /// <param name="query">How to search and sort the list, or <see langword="null"/> for the whole list in the order of the server.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The page.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="page"/> is <see langword="null"/>.</exception>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<AzuraCastPage<AzuraCastNowPlayingWithLinks>> ListDashboardStationsPageAsync(AzuraCastPageRequest page, AzuraCastAccountListDashboardStationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists the notifications that the dashboard shows to the user.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The notifications.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs the key of a user and no permission beyond that.
    /// </remarks>
    public Task<IReadOnlyList<AzuraCastNotification>> ListNotificationsAsync(CancellationToken cancellationToken = default);
}
