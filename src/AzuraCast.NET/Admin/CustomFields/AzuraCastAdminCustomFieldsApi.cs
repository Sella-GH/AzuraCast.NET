using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.CustomFields;

/// <inheritdoc cref="IAzuraCastAdminCustomFieldsApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminCustomFieldsApi(AzuraCastClientContext context) : IAzuraCastAdminCustomFieldsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getCustomFields")]
    public async Task<IReadOnlyList<AzuraCastCustomField>> ListAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastCustomField>> builder = new(AdminCustomFieldsOperations.GetCustomFields);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getCustomFields", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastCustomField>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastCustomField>> ListPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastCustomField>> builder = new(AdminCustomFieldsOperations.GetCustomFieldsPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getCustomField")]
    public async Task<AzuraCastCustomField> GetAsync(long customFieldId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastCustomField> builder = new(AdminCustomFieldsOperations.GetCustomField);
        builder.With(AzuraCastParameterNames.Id, customFieldId);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addCustomField")]
    public Task<AzuraCastCustomField> CreateAsync(AzuraCastCustomFieldCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastCustomField> CreateCoreAsync(AzuraCastCustomFieldCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastCustomFieldCreateRequest, AzuraCastCustomField> builder = new(AdminCustomFieldsOperations.AddCustomField);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editCustomField")]
    public Task UpdateAsync(long customFieldId, AzuraCastCustomFieldUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(customFieldId, request, cancellationToken);
    }

    private async Task UpdateCoreAsync(long customFieldId, AzuraCastCustomFieldUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastCustomFieldUpdateRequest, AzuraCastStatus> builder = new(AdminCustomFieldsOperations.EditCustomField);
        builder.With(AzuraCastParameterNames.Id, customFieldId);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteCustomField")]
    public async Task DeleteAsync(long customFieldId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminCustomFieldsOperations.DeleteCustomField);
        builder.With(AzuraCastParameterNames.Id, customFieldId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
