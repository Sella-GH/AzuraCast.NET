using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.Users;

/// <inheritdoc cref="IAzuraCastAdminUsersApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminUsersApi(AzuraCastClientContext context) : IAzuraCastAdminUsersApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getUsers")]
    public async Task<IReadOnlyList<AzuraCastAdminUserWithDetails>> ListAsync(AzuraCastAdminUsersListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminUserWithDetails>> builder = new(AdminUsersOperations.GetUsers);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getUsers", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastAdminUserWithDetails>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminUsersListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastAdminUserWithDetails>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastAdminUsersListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastAdminUserWithDetails>> builder = new(AdminUsersOperations.GetUsersPage);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getUser")]
    public async Task<AzuraCastAdminUserWithDetails> GetAsync(long userId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminUserWithDetails> builder = new(AdminUsersOperations.GetUser);
        builder.With(AzuraCastParameterNames.Id, userId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addUser")]
    public Task<AzuraCastAdminUserWithDetails> CreateAsync(AzuraCastUserCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastAdminUserWithDetails> CreateCoreAsync(AzuraCastUserCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastUserCreateRequest, AzuraCastAdminUserWithDetails> builder = new(AdminUsersOperations.AddUser);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editUser")]
    public Task UpdateAsync(long userId, AzuraCastUserUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(userId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long userId, AzuraCastUserUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastUserUpdateRequest, AzuraCastStatus> builder = new(AdminUsersOperations.EditUser);
        builder.With(AzuraCastParameterNames.Id, userId);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteUser")]
    public async Task DeleteAsync(long userId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminUsersOperations.DeleteUser);
        builder.With(AzuraCastParameterNames.Id, userId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getLoginTokens")]
    public async Task<IReadOnlyList<AzuraCastUserLoginTokenWithLinks>> ListLoginTokensAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastUserLoginTokenWithLinks>> builder = new(AdminUsersOperations.GetLoginTokens);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getLoginTokens", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastUserLoginTokenWithLinks>> ListLoginTokensPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListLoginTokensPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastUserLoginTokenWithLinks>> ListLoginTokensPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastUserLoginTokenWithLinks>> builder = new(AdminUsersOperations.GetLoginTokensPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getLoginToken")]
    public Task<AzuraCastUserLoginTokenWithLinks> GetLoginTokenAsync(string loginTokenId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(loginTokenId);

        return GetLoginTokenCoreAsync(loginTokenId, cancellationToken);
    }

    private async Task<AzuraCastUserLoginTokenWithLinks> GetLoginTokenCoreAsync(string loginTokenId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastUserLoginTokenWithLinks> builder = new(AdminUsersOperations.GetLoginToken);
        builder.With(AzuraCastParameterNames.Id, loginTokenId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addLoginToken")]
    public Task<AzuraCastAdminNewLoginTokenResponse> CreateLoginTokenAsync(AzuraCastLoginTokenCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateLoginTokenCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastAdminNewLoginTokenResponse> CreateLoginTokenCoreAsync(AzuraCastLoginTokenCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastLoginTokenCreateRequest, AzuraCastAdminNewLoginTokenResponse> builder = new(AdminUsersOperations.AddLoginToken);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteLoginToken")]
    public Task DeleteLoginTokenAsync(string loginTokenId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(loginTokenId);

        return DeleteLoginTokenCoreAsync(loginTokenId, cancellationToken);
    }

    private async Task DeleteLoginTokenCoreAsync(string loginTokenId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminUsersOperations.DeleteLoginToken);
        builder.With(AzuraCastParameterNames.Id, loginTokenId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
