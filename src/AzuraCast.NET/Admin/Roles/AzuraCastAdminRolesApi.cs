using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.Roles;

/// <inheritdoc cref="IAzuraCastAdminRolesApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminRolesApi(AzuraCastClientContext context) : IAzuraCastAdminRolesApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getRoles")]
    public async Task<IReadOnlyList<AzuraCastAdminRole>> ListAsync(AzuraCastAdminRolesListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminRole>> builder = new(AdminRolesOperations.GetRoles);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getRoles", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastAdminRole>> ListPageAsync(AzuraCastPageRequest page, AzuraCastAdminRolesListQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastAdminRole>> ListPageCoreAsync(AzuraCastPageRequest page, AzuraCastAdminRolesListQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastAdminRole>> builder = new(AdminRolesOperations.GetRolesPage);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getRole")]
    public async Task<AzuraCastAdminRole> GetAsync(long roleId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminRole> builder = new(AdminRolesOperations.GetRole);
        builder.With(AzuraCastParameterNames.Id, roleId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addRole")]
    public Task<AzuraCastAdminRole> CreateAsync(AzuraCastAdminRoleCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastAdminRole> CreateCoreAsync(AzuraCastAdminRoleCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAdminRoleCreateRequest, AzuraCastAdminRole> builder = new(AdminRolesOperations.AddRole);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editRole")]
    public Task UpdateAsync(long roleId, AzuraCastAdminRoleUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(roleId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long roleId, AzuraCastAdminRoleUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAdminRoleUpdateRequest, AzuraCastStatus> builder = new(AdminRolesOperations.EditRole);
        builder.With(AzuraCastParameterNames.Id, roleId);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteRole")]
    public async Task DeleteAsync(long roleId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminRolesOperations.DeleteRole);
        builder.With(AzuraCastParameterNames.Id, roleId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPermissions")]
    public async Task<AzuraCastAdminPermissions> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminPermissions> builder = new(AdminRolesOperations.GetPermissions);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
