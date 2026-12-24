using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Public.NowPlaying;

namespace AzuraCast.Api.Account;

/// <inheritdoc cref="IAzuraCastAccountApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAccountApi(AzuraCastClientContext context) : IAzuraCastAccountApi
{
    /// <summary>
    /// The name of the cookie of AzuraCast's session, which holds the challenge of a passkey registration.
    /// </summary>
    private const string SessionCookie = "app_session";

    /// <inheritdoc/>
    [AzuraCastOperation("getMe")]
    public async Task<AzuraCastAccountMe> GetMeAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAccountMe> builder = new(AccountOperations.GetMe);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putMe")]
    public async Task UpdateMeAsync(AzuraCastAccountMeUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastAccountMeUpdateRequest, AzuraCastStatus> builder = new(AccountOperations.PutMe);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("changeMyPassword")]
    public async Task ChangePasswordAsync(AzuraCastChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastChangePasswordRequest, AzuraCastStatus> builder = new(AccountOperations.ChangeMyPassword);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getMyTwoFactor")]
    public async Task<AzuraCastAccountTwoFactorStatus> GetTwoFactorAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAccountTwoFactorStatus> builder = new(AccountOperations.GetMyTwoFactor);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putAccountTwoFactor")]
    public async Task<AzuraCastAccountTwoFactorRegistrationResult> RegisterTwoFactorAsync(AzuraCastAccountTwoFactorUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastAccountTwoFactorUpdateRequest, AzuraCastAccountTwoFactorRegistrationResult> builder = new(AccountOperations.PutAccountTwoFactor);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteMyTwoFactor")]
    public async Task DeleteTwoFactorAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AccountOperations.DeleteMyTwoFactor);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getMyApiKeys")]
    public async Task<IReadOnlyList<AzuraCastApiKey>> ListApiKeysAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastApiKey>> builder = new(AccountOperations.GetMyApiKeys);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getMyApiKeys", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastApiKey>> ListApiKeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastApiKey>> builder = new(AccountOperations.GetMyApiKeysPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getMyApiKey")]
    public async Task<AzuraCastApiKey> GetApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(apiKeyId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastApiKey> builder = new(AccountOperations.GetMyApiKey);
        builder.With(AzuraCastParameterNames.Id, apiKeyId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addMyApiKey")]
    public async Task<AzuraCastAccountNewApiKey> CreateApiKeyAsync(AzuraCastAccountApiKeyCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastAccountApiKeyCreateRequest, AzuraCastAccountNewApiKey> builder = new(AccountOperations.AddMyApiKey);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteMyApiKey")]
    public async Task DeleteApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(apiKeyId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AccountOperations.DeleteMyApiKey);
        builder.With(AzuraCastParameterNames.Id, apiKeyId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAccountListPasskeys")]
    public async Task<IReadOnlyList<AzuraCastAccountPasskey>> ListPasskeysAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAccountPasskey>> builder = new(AccountOperations.GetAccountListPasskeys);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAccountListPasskeys", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastAccountPasskey>> ListPasskeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastAccountPasskey>> builder = new(AccountOperations.GetAccountListPasskeysPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAccountGetPasskey")]
    public async Task<AzuraCastAccountPasskey> GetPasskeyAsync(string passkeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(passkeyId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAccountPasskey> builder = new(AccountOperations.GetAccountGetPasskey);
        builder.With(AzuraCastParameterNames.Id, passkeyId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteAccountPasskey")]
    public async Task DeletePasskeyAsync(string passkeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(passkeyId);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AccountOperations.DeleteAccountPasskey);
        builder.With(AzuraCastParameterNames.Id, passkeyId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAccountWebAuthnRegister")]
    public async Task<AzuraCastPasskeyRegistration> GetPasskeyRegistrationAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAccountWebAuthnRegistration> builder = new(AccountOperations.GetAccountWebAuthnRegister);
        AzuraCastAnswerCookie session = new(SessionCookie);
        builder.WithAnswerCookie(session);
        AzuraCastAccountWebAuthnRegistration options = await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
        return new AzuraCastPasskeyRegistration() { Options = options, Session = session.Value };
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putAccountWebAuthnRegister")]
    public async Task RegisterPasskeyAsync(string session, AzuraCastAccountWebAuthnRegistrationUpdateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastCookieArgument.ThrowIfInvalid(session);
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastAccountWebAuthnRegistrationUpdateRequest, AzuraCastStatus> builder = new(AccountOperations.PutAccountWebAuthnRegister);
        builder.WithBody(request);
        builder.WithCookie(SessionCookie, session);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getDashboardCharts")]
    public async Task<AzuraCastDashboardCharts> GetDashboardChartsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastDashboardCharts> builder = new(RootOperations.GetDashboardCharts);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getDashboardStations")]
    public async Task<IReadOnlyList<AzuraCastNowPlayingWithLinks>> ListDashboardStationsAsync(AzuraCastAccountListDashboardStationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastNowPlayingWithLinks>> builder = new(RootOperations.GetDashboardStations);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getDashboardStations", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastNowPlayingWithLinks>> ListDashboardStationsPageAsync(AzuraCastPageRequest page, AzuraCastAccountListDashboardStationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastNowPlayingWithLinks>> builder = new(RootOperations.GetDashboardStationsPage);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.With(AzuraCastParameterNames.Sort, query?.SortBy);
        builder.With(AzuraCastParameterNames.SortOrder, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getNotifications")]
    public async Task<IReadOnlyList<AzuraCastNotification>> ListNotificationsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastNotification>> builder = new(RootOperations.GetNotifications);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
