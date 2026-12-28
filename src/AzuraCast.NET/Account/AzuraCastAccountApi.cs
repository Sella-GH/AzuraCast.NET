using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi.NowPlaying;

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
    public Task UpdateMeAsync(AzuraCastAccountMeUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateMeCoreAsync(request, cancellationToken);
    }

    private async Task UpdateMeCoreAsync(AzuraCastAccountMeUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAccountMeUpdateRequest, AzuraCastStatus> builder = new(AccountOperations.PutMe);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("changeMyPassword")]
    public Task ChangePasswordAsync(AzuraCastChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return ChangePasswordCoreAsync(request, cancellationToken);
    }

    private async Task ChangePasswordCoreAsync(AzuraCastChangePasswordRequest request, CancellationToken cancellationToken)
    {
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
    public Task<AzuraCastAccountTwoFactorRegistrationResult> RegisterTwoFactorAsync(AzuraCastAccountTwoFactorUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return RegisterTwoFactorCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastAccountTwoFactorRegistrationResult> RegisterTwoFactorCoreAsync(AzuraCastAccountTwoFactorUpdateRequest request, CancellationToken cancellationToken)
    {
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
    public Task<AzuraCastPage<AzuraCastApiKey>> ListApiKeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListApiKeysPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastApiKey>> ListApiKeysPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastApiKey>> builder = new(AccountOperations.GetMyApiKeysPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getMyApiKey")]
    public Task<AzuraCastApiKey> GetApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(apiKeyId);

        return GetApiKeyCoreAsync(apiKeyId, cancellationToken);
    }

    private async Task<AzuraCastApiKey> GetApiKeyCoreAsync(string apiKeyId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastApiKey> builder = new(AccountOperations.GetMyApiKey);
        builder.With(AzuraCastParameterNames.Id, apiKeyId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addMyApiKey")]
    public Task<AzuraCastAccountNewApiKey> CreateApiKeyAsync(AzuraCastAccountApiKeyCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateApiKeyCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastAccountNewApiKey> CreateApiKeyCoreAsync(AzuraCastAccountApiKeyCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAccountApiKeyCreateRequest, AzuraCastAccountNewApiKey> builder = new(AccountOperations.AddMyApiKey);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteMyApiKey")]
    public Task DeleteApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(apiKeyId);

        return DeleteApiKeyCoreAsync(apiKeyId, cancellationToken);
    }

    private async Task DeleteApiKeyCoreAsync(string apiKeyId, CancellationToken cancellationToken)
    {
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
    public Task<AzuraCastPage<AzuraCastAccountPasskey>> ListPasskeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPasskeysPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastAccountPasskey>> ListPasskeysPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastAccountPasskey>> builder = new(AccountOperations.GetAccountListPasskeysPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAccountGetPasskey")]
    public Task<AzuraCastAccountPasskey> GetPasskeyAsync(string passkeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(passkeyId);

        return GetPasskeyCoreAsync(passkeyId, cancellationToken);
    }

    private async Task<AzuraCastAccountPasskey> GetPasskeyCoreAsync(string passkeyId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAccountPasskey> builder = new(AccountOperations.GetAccountGetPasskey);
        builder.With(AzuraCastParameterNames.Id, passkeyId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteAccountPasskey")]
    public Task DeletePasskeyAsync(string passkeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(passkeyId);

        return DeletePasskeyCoreAsync(passkeyId, cancellationToken);
    }

    private async Task DeletePasskeyCoreAsync(string passkeyId, CancellationToken cancellationToken)
    {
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
    public Task RegisterPasskeyAsync(string session, AzuraCastAccountWebAuthnRegistrationUpdateRequest request, CancellationToken cancellationToken = default)
    {
        AzuraCastCookieArgument.ThrowIfInvalid(session);
        ArgumentNullException.ThrowIfNull(request);

        return RegisterPasskeyCoreAsync(session, request, cancellationToken);
    }

    private async Task RegisterPasskeyCoreAsync(string session, AzuraCastAccountWebAuthnRegistrationUpdateRequest request, CancellationToken cancellationToken)
    {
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
    public Task<AzuraCastPage<AzuraCastNowPlayingWithLinks>> ListDashboardStationsPageAsync(AzuraCastPageRequest page, AzuraCastAccountListDashboardStationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListDashboardStationsPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastNowPlayingWithLinks>> ListDashboardStationsPageCoreAsync(AzuraCastPageRequest page, AzuraCastAccountListDashboardStationsQuery? query, CancellationToken cancellationToken)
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
